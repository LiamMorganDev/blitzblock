param([Parameter(Mandatory)][string]$Setup)

$ErrorActionPreference = 'Stop'
$type = [Reflection.Assembly]::LoadFrom((Resolve-Path -LiteralPath $Setup).Path).GetType('BlitzLauncher')
$flags = [Reflection.BindingFlags]'NonPublic,Static'

# Only main Blitz processes that BlitzBlock did not start count as plain.
$plain = $type.GetMethod('IsPlainBlitz', $flags)
$blitz = 'C:\Users\Test\AppData\Local\Programs\Blitz\Blitz.exe'
$cases = [ordered]@{
    "`"$blitz`"" = $true
    "`"$blitz`" --updated" = $true
    "`"$blitz`" --autostart" = $true
    "`"$blitz`" --type=renderer --user-data-dir=x" = $false
    "$blitz `"--host-resolver-rules=MAP a ~NOTFOUND`" --remote-debugging-pipe" = $false
    '' = $false
}
foreach ($case in $cases.GetEnumerator()) {
    if ($plain.Invoke($null, @([string]$case.Key)) -ne $case.Value) { throw "IsPlainBlitz misjudged: $($case.Key)" }
}

# Only sign-in entries for the configured Blitz.exe are removed.
$remove = $type.GetMethod('RemoveBlitzAutostart', $flags, $null, [type[]]@([Microsoft.Win32.RegistryKey], [string]), $null)
$keyPath = 'Software\BlitzBlockTest-' + [Guid]::NewGuid().ToString('N')
$key = [Microsoft.Win32.Registry]::CurrentUser.CreateSubKey($keyPath)
try {
    $key.SetValue('com.blitz.app', "`"$blitz`" --autostart")
    $key.SetValue('Unquoted', $blitz.ToUpperInvariant() + ' --autostart')
    $key.SetValue('BlitzBlock', '"C:\Users\Test\AppData\Local\BlitzBlock\BlitzBlock.exe"')
    $key.SetValue('OtherInstall', '"D:\Games\Blitz\Blitz.exe" --autostart')
    $key.SetValue('Broken', '"' + $blitz)
    $key.SetValue('Number', 1, 'DWord')
    $remove.Invoke($null, @($key, $blitz)) | Out-Null
    $left = ($key.GetValueNames() | Sort-Object) -join ','
    if ($left -ne 'BlitzBlock,Broken,Number,OtherInstall') { throw "Unexpected sign-in entries left: $left" }
} finally {
    $key.Dispose()
    [Microsoft.Win32.Registry]::CurrentUser.DeleteSubKeyTree($keyPath)
}

# A fake Blitz.exe: the plain process stops and the helper process keeps running.
$root = Join-Path ([IO.Path]::GetTempPath()) ([Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $root | Out-Null
$fake = Join-Path $root 'Blitz.exe'
Copy-Item -LiteralPath (Join-Path $env:WINDIR 'System32\cmd.exe') -Destination $fake
$regular = Start-Process -FilePath $fake -ArgumentList '/k rem --updated' -WindowStyle Hidden -PassThru
$helper = Start-Process -FilePath $fake -ArgumentList '/k rem --type=renderer' -WindowStyle Hidden -PassThru
try {
    Start-Sleep -Milliseconds 500
    $type.GetMethod('StopPlainBlitz', $flags).Invoke($null, @([string]$fake)) | Out-Null
    if (!$regular.WaitForExit(5000)) { throw 'The plain Blitz process kept running.' }
    if ($helper.HasExited) { throw 'A BlitzBlock helper process was stopped.' }
} finally {
    foreach ($process in @($regular, $helper)) {
        if (!$process.HasExited) { $process.Kill(); $process.WaitForExit() }
        $process.Dispose()
    }
    Remove-Item -LiteralPath $root -Recurse -Force
}
# Legacy Node.js runtime folders are removed; unrelated files and in-use folders stay.
$root = Join-Path ([IO.Path]::GetTempPath()) ([Guid]::NewGuid().ToString('N'))
$payload = 'node.exe', 'Node.js LICENSE.txt', 'blitz.cjs', 'open.ps1'
function New-Payload([string]$Name, [string[]]$Files) {
    $folder = New-Item -ItemType Directory -Path (Join-Path $root $Name)
    foreach ($file in $Files) { Set-Content -LiteralPath (Join-Path $folder $file) -Value 'x' }
    $folder.FullName
}
$old = New-Payload ('a' * 64) $payload
$shared = New-Payload ('b' * 64) ($payload + 'notes.txt')
$locked = New-Payload ('c' * 64) $payload
$foreign = New-Payload 'not-a-payload' $payload
$handle = [IO.File]::Open((Join-Path $locked 'node.exe'), 'Open', 'Read', 'None')
try {
    $type.GetMethod('RemoveOldPayloads', $flags).Invoke($null, @([string]$root)) | Out-Null
    if (Test-Path -LiteralPath $old) { throw 'A legacy runtime folder was left behind.' }
    if ((Get-ChildItem -LiteralPath $shared).Name -ne 'notes.txt') { throw 'An unrelated file was removed or payload files stayed.' }
    if (!(Test-Path -LiteralPath (Join-Path $locked 'node.exe'))) { throw 'An in-use runtime was removed.' }
    if ((Get-ChildItem -LiteralPath $foreign).Count -ne 4) { throw 'A folder that is not a runtime was changed.' }
} finally {
    $handle.Dispose()
    Remove-Item -LiteralPath $root -Recurse -Force
}

# Native CDP pipe fd buffer encodes 5 slots with fd 3 (read) and fd 4 (write) marked FOPEN|FPIPE.
$cdpType = $type.Assembly.GetType('BlitzBlockCdp')
$fdBuf = $cdpType.GetMethod('BuildCrtFdBuffer', $flags).Invoke($null, @([IntPtr]0x1234, [IntPtr]0x5678))
$expectedLen = 4 + 5 + 5 * [IntPtr]::Size
if ($fdBuf.Length -ne $expectedLen) { throw "Unexpected CRT fd buffer length: $($fdBuf.Length)" }
if ([BitConverter]::ToInt32($fdBuf, 0) -ne 5) { throw 'CRT fd count must be 5.' }
if ($fdBuf[4] -ne 0 -or $fdBuf[5] -ne 0 -or $fdBuf[6] -ne 0 -or $fdBuf[7] -ne 9 -or $fdBuf[8] -ne 9) {
    throw 'Unexpected CRT fd flags.'
}
$handleOffset = 9
if ([BitConverter]::ToInt64($fdBuf, $handleOffset + 3 * [IntPtr]::Size) -ne 0x1234) { throw 'fd 3 handle mismatch.' }
if ([BitConverter]::ToInt64($fdBuf, $handleOffset + 4 * [IntPtr]::Size) -ne 0x5678) { throw 'fd 4 handle mismatch.' }

$cmd = $cdpType.GetMethod('BuildCommandLine', $flags).Invoke($null, @($blitz, [string[]]@('example.com'), $true))
if ($cmd -notlike "*--host-resolver-rules=MAP example.com ~NOTFOUND, MAP *.example.com ~NOTFOUND*--remote-debugging-pipe --autostart") {
    throw "Unexpected CDP command line: $cmd"
}
if ($plain.Invoke($null, @([string]$cmd))) { throw 'Native CDP launch command line should not look like plain Blitz.' }

# Embedded filters.json loads, expands URL patterns, validates updates, and rejects </style> injection.
$filterType = $type.Assembly.GetType('BlitzBlockFilters')
$inst = [Reflection.BindingFlags]'NonPublic,Instance'
$bundled = $filterType.GetMethod('LoadBundled', $flags).Invoke($null, @())
$verProp = $filterType.GetProperty('Version', $inst)
$domProp = $filterType.GetProperty('Domains', $inst)
$urlProp = $filterType.GetProperty('BlockedUrls', $inst)
if ($verProp.GetValue($bundled) -lt 1 -or $domProp.GetValue($bundled).Length -lt 5 -or $urlProp.GetValue($bundled).Length -lt 2) {
    throw 'Bundled filters.json did not load expected defaults.'
}
$patterns = $filterType.GetMethod('AllBlockedUrlPatterns', $inst).Invoke($bundled, @())
if ($patterns -notcontains '*/self-promotion/*' -or $patterns -notcontains '*://*.doubleclick.net/*') {
    throw 'AllBlockedUrlPatterns missing expected entries.'
}
$parse = $filterType.GetMethod('Parse', $flags)
if ($null -ne $parse.Invoke($null, @('{"version":2,"domains":["a.com"],"blockedUrls":[],"css":["body{} </style><script>alert(1)</script>"]}'))) {
    throw 'Parse accepted </style> injection.'
}
$cacheRoot = Join-Path ([IO.Path]::GetTempPath()) ([Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $cacheRoot | Out-Null
try {
    Set-Content -LiteralPath (Join-Path $cacheRoot 'filters.json') -Value '{"version":99,"domains":["test.example"],"blockedUrls":["*/ad/*"],"css":[".x{display:none}"]}' -Encoding UTF8
    $loaded = $filterType.GetMethod('Load', $flags).Invoke($null, [object[]]@([string]$cacheRoot))
    if ($verProp.GetValue($loaded) -ne 99 -or $domProp.GetValue($loaded)[0] -ne 'test.example') { throw 'Cached newer filters.json was not loaded.' }
} finally {
    Remove-Item -LiteralPath $cacheRoot -Recurse -Force
}
$validDigest = 'sha256:' + ('a' * 64)
$releaseJson = '{"tag_name":"filters","draft":false,"assets":[{"name":"filters.json","browser_download_url":"https://github.com/LiamMorganDev/blitzblock/releases/download/filters/filters.json","size":512,"digest":"' + $validDigest + '"}]}'
$findUpdate = $filterType.GetMethod('FindUpdate', $flags)
$argsOut = [object[]]@([string]$releaseJson, $null, $null)
if (-not $findUpdate.Invoke($null, $argsOut) -or $argsOut[2] -ne ('a' * 64)) {
    throw 'FindUpdate rejected a valid filters.json release asset.'
}

# Settings default to BlitzBlock theme, persist across saves/reloads, and reject invalid values.
$settingsType = $type.Assembly.GetType('BlitzBlockSettings')
$uiType = $type.Assembly.GetType('BlitzBlockUi')
$themeProp = $settingsType.GetProperty('Theme', $inst)
$pausedProp = $settingsType.GetProperty('Paused', $inst)
$mutedProp = $settingsType.GetProperty('Muted', $inst)
$settingsRoot = Join-Path ([IO.Path]::GetTempPath()) ([Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $settingsRoot | Out-Null
try {
    $def = $settingsType.GetMethod('Load', $flags).Invoke($null, [object[]]@([string]$settingsRoot))
    if ($themeProp.GetValue($def) -ne 'blitzblock' -or $pausedProp.GetValue($def) -or -not $mutedProp.GetValue($def)) {
        throw 'Default settings did not use blitzblock theme.'
    }
    $themeProp.SetValue($def, 'dracula')
    $mutedProp.SetValue($def, $true)
    $adOnlyProp = $settingsType.GetProperty('AdOnly', $inst)
    if ($adOnlyProp.GetValue($def)) { throw 'AdOnly should default to false.' }
    $settingsType.GetMethod('Save', $inst).Invoke($def, [object[]]@([string]$settingsRoot)) | Out-Null
    $reloaded = $settingsType.GetMethod('Load', $flags).Invoke($null, [object[]]@([string]$settingsRoot))
    if ($themeProp.GetValue($reloaded) -ne 'dracula' -or -not $mutedProp.GetValue($reloaded)) {
        throw 'Saved settings did not persist across reload.'
    }
    # Ad-blocking only persists, and the page state hides theme/custom CSS/mute without losing saved prefs.
    $stateMethod = $uiType.GetMethods($flags) | Where-Object { $_.Name -eq 'BuildStateJson' -and $_.GetParameters().Count -eq 8 }
    $stateOff = $stateMethod.Invoke($null, [object[]]@('1.0.0', 1, 0, $reloaded, '', 'body{}', $null, $null)) | ConvertFrom-Json
    if ($stateOff.adOnly -or -not $stateOff.themeCss -or $stateOff.customCss -ne 'body{}' -or -not $stateOff.muted) {
        throw 'State with AdOnly false should keep theme/custom CSS/mute.'
    }
    $adOnlyProp.SetValue($reloaded, $true)
    $settingsType.GetMethod('Save', $inst).Invoke($reloaded, [object[]]@([string]$settingsRoot)) | Out-Null
    $adReloaded = $settingsType.GetMethod('Load', $flags).Invoke($null, [object[]]@([string]$settingsRoot))
    if (-not $adOnlyProp.GetValue($adReloaded) -or $themeProp.GetValue($adReloaded) -ne 'dracula' -or -not $mutedProp.GetValue($adReloaded)) {
        throw 'AdOnly did not persist or clobbered saved prefs.'
    }
    $stateOn = $stateMethod.Invoke($null, [object[]]@('1.0.0', 1, 0, $adReloaded, '', 'body{}', $null, $null)) | ConvertFrom-Json
    if (-not $stateOn.adOnly -or $stateOn.themeCss -ne '' -or $stateOn.customCss -ne '' -or $stateOn.muted -or $stateOn.theme -ne 'dracula') {
        throw 'State with AdOnly true should blank themeCss/customCss/muted and keep saved theme.'
    }
    Set-Content -LiteralPath (Join-Path $settingsRoot 'custom.css') -Value 'body { outline: none; }' -Encoding UTF8
    $cssLoaded = $settingsType.GetMethod('LoadCustomCss', $flags).Invoke($null, [object[]]@([string]$settingsRoot))
    if ($cssLoaded -notlike '*outline: none*') { throw 'custom.css did not load.' }
    Set-Content -LiteralPath (Join-Path $settingsRoot 'custom.css') -Value 'body{} </style><script>x</script>' -Encoding UTF8
    if ($settingsType.GetMethod('LoadCustomCss', $flags).Invoke($null, [object[]]@([string]$settingsRoot)) -ne '') {
        throw 'custom.css accepted </style> injection.'
    }
} finally {
    Remove-Item -LiteralPath $settingsRoot -Recurse -Force
}

$themeCssMethod = $uiType.GetMethod('ThemeCss', $flags)
if ($themeCssMethod.Invoke($null, [object[]]@('blitz')) -ne '') { throw 'Default Blitz theme should not override root variables.' }
foreach ($t in 'blitzblock', 'dracula', 'emerald', 'oled', 'hextech', 'zaun', 'nord', 'crimson', 'amber', 'mocha', 'shurima', 'bilgewater', 'ixtal', 'bandle', 'runeterra') {
    $tcss = $themeCssMethod.Invoke($null, [object[]]@([string]$t))
    if ($tcss -notlike '*--shade8-hsl*' -or $tcss -notlike '*--primary-hsl*') { throw "Theme $t missing HSL tokens." }
}

# League features: settings defaults/persistence, LCU lockfile parsing, and external URL allowlist.
$leagueType = $type.Assembly.GetType('BlitzBlockLeague')
$siteProp = $settingsType.GetProperty('DefaultSite', $inst)
$acceptProp = $settingsType.GetProperty('LcuAutoAccept', $inst)
$focusProp = $settingsType.GetProperty('LcuAutoFocus', $inst)
$minProp = $settingsType.GetProperty('LcuMinimizeInGame', $inst)
$lolRoot = Join-Path ([IO.Path]::GetTempPath()) ([Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $lolRoot | Out-Null
try {
    $s = $settingsType.GetMethod('Load', $flags).Invoke($null, [object[]]@([string]$lolRoot))
    if ($siteProp.GetValue($s) -ne 'opgg' -or -not $focusProp.GetValue($s) -or $minProp.GetValue($s) -or -not $acceptProp.GetValue($s)) {
        throw 'Unexpected League setting defaults.'
    }
    $siteProp.SetValue($s, 'ugg')
    $acceptProp.SetValue($s, $false)
    $settingsType.GetMethod('Save', $inst).Invoke($s, [object[]]@([string]$lolRoot)) | Out-Null
    $s2 = $settingsType.GetMethod('Load', $flags).Invoke($null, [object[]]@([string]$lolRoot))
    if ($siteProp.GetValue($s2) -ne 'ugg' -or $acceptProp.GetValue($s2)) {
        throw 'League settings did not persist.'
    }
} finally {
    Remove-Item -LiteralPath $lolRoot -Recurse -Force
}

$parseLock = $leagueType.GetMethod('ParseLockfile', $flags)
$lockArgs = [object[]]@('LeagueClient:12345:54321:secretToken:https', 0, $null, $null)
if (-not $parseLock.Invoke($null, $lockArgs) -or $lockArgs[1] -ne 54321 -or $lockArgs[2] -ne 'secretToken' -or $lockArgs[3] -ne 'https') {
    throw 'ParseLockfile failed on valid lockfile.'
}
$allowUrl = $leagueType.GetMethod('IsAllowedExternalUrl', $flags)
if (-not $allowUrl.Invoke($null, [object[]]@('https://www.op.gg/summoners/euw/Faker-KR1'))) { throw 'Allowed OP.GG URL was rejected.' }
if ($allowUrl.Invoke($null, [object[]]@('https://evil.example/phish'))) { throw 'Disallowed external host was accepted.' }
if ($allowUrl.Invoke($null, [object[]]@('http://op.gg/x'))) { throw 'Non-HTTPS external URL was accepted.' }

# New settings round-trip (Parse/ToJson) and Clone deep-copy.
$parseSettings = $settingsType.GetMethod('Parse', $flags)
$toJsonSettings = $settingsType.GetMethod('ToJson', $inst)
$cloneSettings = $settingsType.GetMethod('Clone', $inst)

# Pre-defaultsVersion files get the recommended defaults once; theme and hover champs are kept.
$defaultsNew = $parseSettings.Invoke($null, [object[]]@('{"theme":"zaun","muted":false,"paused":true,"adOnly":true,"lcuAutoAccept":false,"lcuMinimizeInGame":true,"lcuAutoFocus":false,"liveHudEnabled":false}'))
foreach ($name in 'Muted','LcuAutoAccept','LcuAutoMuteInGame','LcuAutoFocus','LiveHudEnabled','LiveAutoPostGame') {
    if (-not $settingsType.GetProperty($name, $inst).GetValue($defaultsNew)) { throw "$name should migrate to true." }
}
foreach ($name in 'Paused','AdOnly','LcuMinimizeInGame','LcuAutoRequeue') {
    if ($settingsType.GetProperty($name, $inst).GetValue($defaultsNew)) { throw "$name should migrate to false." }
}
if ($settingsType.GetProperty('Theme', $inst).GetValue($defaultsNew) -ne 'zaun') { throw 'Defaults migration must keep the theme.' }
if ([string]$toJsonSettings.Invoke($defaultsNew, @()) -notmatch '"defaultsVersion":2') { throw 'Migrated settings must save defaultsVersion.' }
# defaultsVersion 1 files: auto-requeue forced off once, every other choice kept.
$v1 = $parseSettings.Invoke($null, [object[]]@('{"defaultsVersion":1,"muted":false,"lcuAutoAccept":false,"lcuAutoRequeue":true,"lcuAutoMuteInGame":false}'))
foreach ($name in 'Muted','LcuAutoAccept','LcuAutoRequeue','LcuAutoMuteInGame') {
    if ($settingsType.GetProperty($name, $inst).GetValue($v1)) { throw "$name wrong after v2 migration (requeue must be off, others kept)." }
}
if ([string]$toJsonSettings.Invoke($v1, @()) -notmatch '"defaultsVersion":2') { throw 'v2 migration must save defaultsVersion 2.' }
# Files already on the current defaultsVersion keep the user's own choices, including requeue turned back on.
$keptOn = $parseSettings.Invoke($null, [object[]]@('{"defaultsVersion":2,"muted":false,"lcuAutoRequeue":true}'))
if (-not $settingsType.GetProperty('LcuAutoRequeue', $inst).GetValue($keptOn)) { throw 'LcuAutoRequeue was reset after v2 migration already ran.' }
if ($settingsType.GetProperty('Muted', $inst).GetValue($keptOn)) { throw 'Muted was reset after defaults migration already ran.' }
if ($settingsType.GetProperty('LcuAutoHover', $inst).GetValue($defaultsNew)) { throw 'LcuAutoHover should default to false.' }
if ($settingsType.GetProperty('AutoRegionTheme', $inst).GetValue($defaultsNew)) { throw 'AutoRegionTheme should default to false.' }
if ($settingsType.GetProperty('LcuHoverChamps', $inst).GetValue($defaultsNew).Count -ne 0) { throw 'LcuHoverChamps should default to empty.' }

$longName = 'A' * 60
# Also verify legacy customAccentHue/Sat and regionThemeWinsAccent keys are ignored cleanly.
$rawNewJson = '{"defaultsVersion":2,"lcuAutoMuteInGame":true,"lcuAutoHover":true,"lcuAutoRequeue":true,"customAccentHue":420,"customAccentSat":10,"autoRegionTheme":true,"regionThemeWinsAccent":false,"lcuHoverChamps":{"top":"Garen","jungle":"Lee Sin","middle":"Ahri<script>","bottom":"Kai''Sa","utility":"' + $longName + '","invalid":"Teemo"}}'
$parsedNew = $parseSettings.Invoke($null, [object[]]@([string]$rawNewJson))
$roundTripJson = [string]$toJsonSettings.Invoke($parsedNew, @())
$reParsed = $parseSettings.Invoke($null, [object[]]@([string]$roundTripJson))

if (-not $settingsType.GetProperty('LcuAutoMuteInGame', $inst).GetValue($reParsed)) { throw 'LcuAutoMuteInGame did not round-trip.' }
if (-not $settingsType.GetProperty('LcuAutoHover', $inst).GetValue($reParsed)) { throw 'LcuAutoHover did not round-trip.' }
if (-not $settingsType.GetProperty('LcuAutoRequeue', $inst).GetValue($reParsed)) { throw 'LcuAutoRequeue did not round-trip.' }
if (-not $settingsType.GetProperty('AutoRegionTheme', $inst).GetValue($reParsed)) { throw 'AutoRegionTheme did not round-trip.' }
$hoverMap = $settingsType.GetProperty('LcuHoverChamps', $inst).GetValue($reParsed)
if ($hoverMap['TOP'] -ne 'Garen' -or $hoverMap['JGL'] -ne 'Lee Sin' -or $hoverMap['ADC'] -ne "Kai'Sa" -or $hoverMap['MID'] -ne 'Ahriscript' -or $hoverMap['SUP'].Length -ne 40 -or $hoverMap.ContainsKey('invalid') -or $hoverMap.Count -ne 5) {
    throw 'LcuHoverChamps normalization/round-trip failed.'
}
$cloned = $cloneSettings.Invoke($reParsed, @())
$settingsType.GetProperty('LcuHoverChamps', $inst).GetValue($cloned)['TOP'] = 'Darius'
if ($hoverMap['TOP'] -ne 'Garen') { throw 'BlitzBlockSettings.Clone did not deep-copy LcuHoverChamps.' }

# Live objective timers: pre-spawn, Dragon respawn, Elder transition, Grubs -> Herald -> Baron exclusivity.
$computeObj = $leagueType.GetMethod('ComputeLiveObjectives', $flags)
function New-ObjEvent([string]$Name, [double]$Time, [string]$Killer = '', [string]$DragonType = '') {
    $d = New-Object 'System.Collections.Generic.Dictionary[string,object]'
    $d['EventName'] = $Name
    $d['EventTime'] = $Time
    if ($Killer) { $d['KillerName'] = $Killer }
    if ($DragonType) { $d['DragonType'] = $DragonType }
    $d.PSObject.BaseObject
}
$teams = New-Object 'System.Collections.Generic.Dictionary[string,string]' ([StringComparer]::OrdinalIgnoreCase)
$teams['Ally1'] = 'ORDER'
$teams['Enemy1'] = 'CHAOS'

# ARAM returns N/A
$aramObj = $computeObj.Invoke($null, [object[]]@([double]400, 'ARAM', [object[]]@(), $teams.PSObject.BaseObject))
if ($aramObj['liveDragonIn'] -ne -1 -or $aramObj['livePitIn'] -ne -1 -or $aramObj['livePitName'] -ne '') {
    throw 'Non-CLASSIC game mode should return N/A objectives.'
}

# Pre-spawn at 120s: Dragon in 180s, Grubs in 240s
$preObj = $computeObj.Invoke($null, [object[]]@([double]120, 'CLASSIC', [object[]]@(), $teams.PSObject.BaseObject))
if ($preObj['liveDragonLabel'] -ne 'Dragon' -or $preObj['liveDragonIn'] -ne 180 -or $preObj['livePitName'] -ne 'Grubs' -or $preObj['livePitIn'] -ne 240) {
    throw 'Pre-spawn objective timers mismatch.'
}

# Dragon respawn (+300s) + Grubs cluster respawn (+240s when < 885s)
$ev1 = [object[]]@(
    (New-ObjEvent 'DragonKill' 320 'Ally1' 'Fire'),
    (New-ObjEvent 'HordeKill' 380 'Ally1'),
    (New-ObjEvent 'HordeKill' 385 'Ally1'),
    (New-ObjEvent 'HordeKill' 390 'Ally1')
)
$midObj = $computeObj.Invoke($null, [object[]]@([double]410, 'CLASSIC', $ev1, $teams.PSObject.BaseObject))
if ($midObj['liveDragonLabel'] -ne 'Dragon' -or $midObj['liveDragonIn'] -ne 210 -or $midObj['liveDragonCount'] -ne 1) {
    throw 'Dragon respawn timer mismatch.'
}
if ($midObj['livePitName'] -ne 'Grubs' -or $midObj['livePitIn'] -ne 220) {
    throw 'Grubs cluster respawn timer mismatch.'
}

# Grubs -> Herald transition when respawn >= 885s
$ev2 = [object[]]@((New-ObjEvent 'HordeKill' 650 'Ally1'))
$heraldPrep = $computeObj.Invoke($null, [object[]]@([double]700, 'CLASSIC', $ev2, $teams.PSObject.BaseObject))
if ($heraldPrep['livePitName'] -ne 'Herald' -or $heraldPrep['livePitIn'] -ne 200) {
    throw 'Grubs did not transition to Herald when respawn >= 885s.'
}

# Herald up at 900s, then transitions directly to Baron after HeraldKill
$heraldUp = $computeObj.Invoke($null, [object[]]@([double]900, 'CLASSIC', [object[]]@(), $teams.PSObject.BaseObject))
if ($heraldUp['livePitName'] -ne 'Herald' -or $heraldUp['livePitIn'] -ne 0) {
    throw 'Herald should be up at 900s.'
}
$evHerald = [object[]]@((New-ObjEvent 'HeraldKill' 940 'Ally1'))
$postHerald = $computeObj.Invoke($null, [object[]]@([double]950, 'CLASSIC', $evHerald, $teams.PSObject.BaseObject))
if ($postHerald['livePitName'] -ne 'Baron' -or $postHerald['livePitIn'] -ne 250) {
    throw 'HeraldKill did not transition Pit directly to Baron.'
}

# 3 vs 2 dragons stays Dragon (+300s); 4th dragon by one team transitions to Elder (+360s); Baron respawn (+360s)
$evSplit = [object[]]@(
    (New-ObjEvent 'DragonKill' 320 'Ally1' 'Fire'),
    (New-ObjEvent 'DragonKill' 640 'Enemy1' 'Ocean'),
    (New-ObjEvent 'DragonKill' 960 'Ally1' 'Air'),
    (New-ObjEvent 'DragonKill' 1280 'Enemy1' 'Earth'),
    (New-ObjEvent 'DragonKill' 1600 'Ally1' 'Earth')
)
$splitObj = $computeObj.Invoke($null, [object[]]@([double]1650, 'CLASSIC', $evSplit, $teams.PSObject.BaseObject))
if ($splitObj['liveDragonLabel'] -ne 'Dragon' -or $splitObj['liveDragonIn'] -ne 250 -or $splitObj['liveDragonCount'] -ne 5) {
    throw '3v2 dragon split should stay regular Dragon (+300s).'
}

$evElderBaron = [object[]]@(
    (New-ObjEvent 'DragonKill' 320 'Ally1' 'Fire'),
    (New-ObjEvent 'DragonKill' 640 'Ally1' 'Ocean'),
    (New-ObjEvent 'DragonKill' 960 'Ally1' 'Air'),
    (New-ObjEvent 'DragonKill' 1500 'Ally1' 'Air'),
    (New-ObjEvent 'BaronKill' 1250 'Ally1')
)
$elderObj = $computeObj.Invoke($null, [object[]]@([double]1520, 'CLASSIC', $evElderBaron, $teams.PSObject.BaseObject))
if ($elderObj['liveDragonLabel'] -ne 'Elder' -or $elderObj['liveDragonIn'] -ne 340 -or $elderObj['liveDragonCount'] -ne 4) {
    throw '4th dragon for one team did not transition to Elder (+360s).'
}
if ($elderObj['livePitName'] -ne 'Baron' -or $elderObj['livePitIn'] -ne 90) {
    throw 'Baron respawn (+360s) timer mismatch.'
}

# Dynamic Runeterra region theme resolver across all 14 regions + aliases + new champions + unknown.
$resolveTheme = $leagueType.GetMethod('ResolveChampionRegionTheme', $flags)
$resolveLabel = $leagueType.GetMethod('ResolveChampionRegionLabel', $flags)
$regionCases = [ordered]@{
    'Ahri' = 'dracula'
    'Lee Sin' = 'dracula'
    'MonkeyKing' = 'dracula'
    'Yunara' = 'dracula'
    'Thresh' = 'emerald'
    "Kai'Sa" = 'oled'
    'Caitlyn' = 'hextech'
    'Jinx' = 'zaun'
    'Renata Glasc' = 'zaun'
    'Ashe' = 'nord'
    'Nunu & Willump' = 'nord'
    'Darius' = 'crimson'
    'Mel' = 'crimson'
    'Leona' = 'amber'
    'Garen' = 'mocha'
    'Locke' = 'mocha'
    'Azir' = 'shurima'
    'Miss Fortune' = 'bilgewater'
    'Qiyana' = 'ixtal'
    'Skarner' = 'ixtal'
    'Teemo' = 'bandle'
    'Ryze' = 'runeterra'
    'Nami' = 'runeterra'
    'Zaahen' = 'runeterra'
    'UnknownChampXYZ' = ''
    '' = ''
}
foreach ($rc in $regionCases.GetEnumerator()) {
    $got = $resolveTheme.Invoke($null, [object[]]@([string]$rc.Key))
    if ($got -ne $rc.Value) { throw "ResolveChampionRegionTheme('$($rc.Key)') returned '$got', expected '$($rc.Value)'." }
}
if ($resolveLabel.Invoke($null, [object[]]@('Caitlyn')) -ne 'Piltover') { throw 'ResolveChampionRegionLabel failed for Caitlyn.' }
if ($resolveLabel.Invoke($null, [object[]]@('Jinx')) -ne 'Zaun') { throw 'ResolveChampionRegionLabel failed for Jinx.' }
if ($resolveLabel.Invoke($null, [object[]]@('Azir')) -ne 'Shurima') { throw 'ResolveChampionRegionLabel failed for Azir.' }
if ($resolveLabel.Invoke($null, [object[]]@('Miss Fortune')) -ne 'Bilgewater') { throw 'ResolveChampionRegionLabel failed for Miss Fortune.' }
if ($resolveLabel.Invoke($null, [object[]]@('Qiyana')) -ne 'Ixtal') { throw 'ResolveChampionRegionLabel failed for Qiyana.' }
if ($resolveLabel.Invoke($null, [object[]]@('Teemo')) -ne 'Bandle City') { throw 'ResolveChampionRegionLabel failed for Teemo.' }
if ($resolveLabel.Invoke($null, [object[]]@('Ryze')) -ne 'Runeterra') { throw 'ResolveChampionRegionLabel failed for Ryze.' }
if ($resolveLabel.Invoke($null, [object[]]@('UnknownChampXYZ')) -ne '') { throw 'ResolveChampionRegionLabel should return empty for unknown.' }

# Season card PNG validation: accepts valid PNG header, rejects non-PNG bytes, bad schemes, and >4MB payloads.
$savePng = $cdpType.GetMethod('SaveSeasonCardPngBytes', $flags)
$pngRoot = Join-Path ([IO.Path]::GetTempPath()) ('bb-png-test-' + [Guid]::NewGuid().ToString('N'))
try {
    $validPngB64 = 'data:image/png;base64,' + [Convert]::ToBase64String([byte[]]@(0x89,0x50,0x4E,0x47,0x0D,0x0A,0x1A,0x0A,0x00,0x00,0x00,0x0D))
    $pngArgs = [object[]]@([string]$validPngB64, [string]$pngRoot, [string]'')
    if (-not $savePng.Invoke($null, $pngArgs) -or -not (Test-Path -LiteralPath $pngArgs[2])) {
        throw 'SaveSeasonCardPngBytes rejected a valid PNG payload.'
    }
    $badMagic = 'data:image/png;base64,' + [Convert]::ToBase64String([byte[]]@(0xFF,0xD8,0xFF,0xE0,0x00,0x10,0x4A,0x46))
    $badArgs1 = [object[]]@([string]$badMagic, [string]$pngRoot, [string]'')
    if ($savePng.Invoke($null, $badArgs1)) { throw 'SaveSeasonCardPngBytes accepted non-PNG bytes.' }
    $badScheme = 'data:image/jpeg;base64,' + [Convert]::ToBase64String([byte[]]@(0x89,0x50,0x4E,0x47,0x0D,0x0A,0x1A,0x0A))
    $badArgs2 = [object[]]@([string]$badScheme, [string]$pngRoot, [string]'')
    if ($savePng.Invoke($null, $badArgs2)) { throw 'SaveSeasonCardPngBytes accepted non-PNG data scheme.' }
    $overBytes = New-Object byte[] (4 * 1024 * 1024 + 1)
    ([byte[]]@(0x89,0x50,0x4E,0x47,0x0D,0x0A,0x1A,0x0A)).CopyTo($overBytes, 0)
    $overB64 = 'data:image/png;base64,' + [Convert]::ToBase64String($overBytes)
    $badArgs3 = [object[]]@([string]$overB64, [string]$pngRoot, [string]'')
    if ($savePng.Invoke($null, $badArgs3)) { throw 'SaveSeasonCardPngBytes accepted >4MB decoded PNG payload.' }
} finally {
    if (Test-Path -LiteralPath $pngRoot) { Remove-Item -LiteralPath $pngRoot -Recurse -Force -ErrorAction SilentlyContinue }
}

# BuildStateJson precedence: autoRegionTheme + adOnly.
$stateMethod2 = $uiType.GetMethods($flags) | Where-Object { $_.Name -eq 'BuildStateJson' -and $_.GetParameters().Count -eq 8 }
$leagueRegion = New-Object 'System.Collections.Generic.Dictionary[string,object]'
$leagueRegion['activeRegionTheme'] = 'hextech'

$cfgOn = $parseSettings.Invoke($null, [object[]]@('{"defaultsVersion":1,"theme":"blitzblock","autoRegionTheme":true,"adOnly":false}'))
$stOn = $stateMethod2.Invoke($null, [object[]]@('1.0.0', 1, 0, $cfgOn, '', '', $leagueRegion.PSObject.BaseObject, $null)) | ConvertFrom-Json
if ($stOn.effectiveTheme -ne 'hextech' -or -not $stOn.themeCss) {
    throw 'BuildStateJson should use region theme when autoRegionTheme=true.'
}

$cfgOff = $parseSettings.Invoke($null, [object[]]@('{"defaultsVersion":1,"theme":"blitzblock","autoRegionTheme":false,"adOnly":false}'))
$stOff = $stateMethod2.Invoke($null, [object[]]@('1.0.0', 1, 0, $cfgOff, '', '', $leagueRegion.PSObject.BaseObject, $null)) | ConvertFrom-Json
if ($stOff.effectiveTheme -ne 'blitzblock' -or -not $stOff.themeCss) {
    throw 'BuildStateJson should use base theme when autoRegionTheme=false.'
}

$cfgAd = $parseSettings.Invoke($null, [object[]]@('{"defaultsVersion":1,"theme":"blitzblock","autoRegionTheme":true,"adOnly":true}'))
$stAd = $stateMethod2.Invoke($null, [object[]]@('1.0.0', 1, 0, $cfgAd, '', '', $leagueRegion.PSObject.BaseObject, $null)) | ConvertFrom-Json
if ($stAd.effectiveTheme -ne 'blitzblock' -or $stAd.themeCss -ne '') {
    throw 'BuildStateJson should suppress region theme when adOnly=true.'
}

# ResolveChampSelectChampId: active pick hover > locked/traded myTeam champ > completed pick action > declared intent.
$resolveCsChamp = $leagueType.GetMethod('ResolveChampSelectChampId', $flags)
if ($resolveCsChamp.Invoke($null, [object[]]@(122, 0, 0, 103)) -ne 122) { throw 'Active pick hover should override stale pick intent.' }
if ($resolveCsChamp.Invoke($null, [object[]]@(122, 0, 0, 0)) -ne 122) { throw 'Active pick hover should resolve without prior intent.' }
if ($resolveCsChamp.Invoke($null, [object[]]@(0, 99, 122, 103)) -ne 99) { throw 'Locked/traded myTeam champ should win once pick action is completed.' }
if ($resolveCsChamp.Invoke($null, [object[]]@(0, 0, 122, 103)) -ne 122) { throw 'Completed pick action should act as fallback when myTeam.championId lags.' }
if ($resolveCsChamp.Invoke($null, [object[]]@(0, 0, 0, 103)) -ne 103) { throw 'Declared pick intent should resolve during planning/waiting.' }
if ($resolveCsChamp.Invoke($null, [object[]]@(0, 0, 0, 0)) -ne 0) { throw 'Empty champ select state should resolve to 0.' }

# ResolveActiveChamp(phase, liveActive, liveChampion, csMyChamp, gameChamp): hover/lock theme holds through the game, clears after.
$resolveActive = $leagueType.GetMethod('ResolveActiveChamp', $flags)
$activeCases = @(
    @(@('ChampSelect', $false, '', 'Ahri', 'Ahri'), 'Ahri', 'Champ Select uses the hovered/locked champ'),
    @(@('ChampSelect', $false, '', '', 'Ahri'), '', 'Champ Select before any hover has no champ'),
    @(@('GameStart', $false, '', '', 'Ahri'), 'Ahri', 'Locked champ holds after Champ Select ends'),
    @(@('InProgress', $false, '', '', 'Ahri'), 'Ahri', 'Locked champ holds on the loading screen before Live API is up'),
    @(@('InProgress', $true, 'Ahri', '', 'Ahri'), 'Ahri', 'Live champ resolves in-game'),
    @(@('InProgress', $true, 'Nunu & Willump', '', ''), 'Nunu & Willump', 'Live champ display names resolve'),
    @(@('InProgress', $true, 'NotAChamp', '', 'Ahri'), 'Ahri', 'Unknown live champ name keeps the locked champ'),
    @(@('Reconnect', $false, '', '', 'Ahri'), 'Ahri', 'Reconnect keeps the champ theme'),
    @(@('WaitingForStats', $false, '', '', 'Ahri'), '', 'Game over reverts the theme'),
    @(@('EndOfGame', $false, '', '', ''), '', 'End of game has no champ'),
    @(@('Lobby', $false, '', '', 'Ahri'), '', 'Lobby (dodge) has no champ')
)
foreach ($ac in $activeCases) {
    $got = $resolveActive.Invoke($null, [object[]]$ac[0])
    if ($got -ne $ac[1]) { throw "ResolveActiveChamp: $($ac[2]) (got '$got')." }
}

$uiCss = [string]$uiType.GetMethod('BrandingAndUiCss', $flags).Invoke($null, @())
if ($uiCss -notlike '*prefers-reduced-motion: no-preference*' -or $uiCss -notlike '*::view-transition-old(root)*' -or $uiCss -notlike '*animation-duration: 500ms*') {
    throw 'BrandingAndUiCss missing reduced-motion-guarded theme crossfade rule.'
}

'Launch cleanup checks passed.'
