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
# Old runtime folders are removed; the current one, unrelated files and in-use folders stay.
$current = $type.GetField('PayloadId', $flags).GetValue($null)
$root = Join-Path ([IO.Path]::GetTempPath()) ([Guid]::NewGuid().ToString('N'))
$payload = 'node.exe', 'Node.js LICENSE.txt', 'blitz.cjs', 'open.ps1'
function New-Payload([string]$Name, [string[]]$Files) {
    $folder = New-Item -ItemType Directory -Path (Join-Path $root $Name)
    foreach ($file in $Files) { Set-Content -LiteralPath (Join-Path $folder $file) -Value 'x' }
    $folder.FullName
}
$keep = New-Payload $current $payload
$old = New-Payload ('a' * 64) $payload
$shared = New-Payload ('b' * 64) ($payload + 'notes.txt')
$locked = New-Payload ('c' * 64) $payload
$foreign = New-Payload 'not-a-payload' $payload
$handle = [IO.File]::Open((Join-Path $locked 'node.exe'), 'Open', 'Read', 'None')
try {
    $type.GetMethod('RemoveOldPayloads', $flags).Invoke($null, @([string]$root)) | Out-Null
    if (Test-Path -LiteralPath $old) { throw 'An old runtime folder was left behind.' }
    if (!(Test-Path -LiteralPath (Join-Path $keep 'node.exe'))) { throw 'The current runtime was removed.' }
    if ((Get-ChildItem -LiteralPath $shared).Name -ne 'notes.txt') { throw 'An unrelated file was removed or payload files stayed.' }
    if (!(Test-Path -LiteralPath (Join-Path $locked 'node.exe'))) { throw 'An in-use runtime was removed.' }
    if ((Get-ChildItem -LiteralPath $foreign).Count -ne 4) { throw 'A folder that is not a runtime was changed.' }
} finally {
    $handle.Dispose()
    Remove-Item -LiteralPath $root -Recurse -Force
}
'Launch cleanup checks passed.'
