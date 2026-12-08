param([Parameter(Mandatory)][string]$Setup)

$ErrorActionPreference = 'Stop'
$asm = [Reflection.Assembly]::LoadFrom((Resolve-Path -LiteralPath $Setup).Path)
$type = $asm.GetType('BlitzBlockHistory')
$flags = [Reflection.BindingFlags]'NonPublic,Static'
$merge = $type.GetMethod('MergeMatches', $flags)
$load = $type.GetMethod('LoadProfileJson', $flags)
$loadAll = $type.GetMethod('LoadAllJson', $flags)
$encFile = $type.GetField('FileName', $flags).GetValue($null)
$insFile = $type.GetField('InsightsFileName', $flags).GetValue($null)

$tempRoot = Join-Path ([IO.Path]::GetTempPath()) ('bb-history-test-' + [Guid]::NewGuid().ToString('N'))
try {
    New-Item -ItemType Directory -Path $tempRoot -Force | Out-Null

    $encMatches = New-Object 'System.Collections.Generic.Dictionary[string,object]'
    $encMatch = New-Object 'System.Collections.Generic.Dictionary[string,object]'
    $encMatch['t'] = [long]1700000000000
    $encMatches['EUW1_1'] = $encMatch.PSObject.BaseObject

    $insMatches = New-Object 'System.Collections.Generic.Dictionary[string,object]'
    $insMatch = New-Object 'System.Collections.Generic.Dictionary[string,object]'
    $insMatch['t'] = [long]1700000005000
    $insMatch['side'] = 'B'
    $insMatches['EUW1_2'] = $insMatch.PSObject.BaseObject

    $encCount = $merge.Invoke($null, [object[]]@([string]$tempRoot, 'EUW1/TestUser#EUW', $encMatches.PSObject.BaseObject, [string]$encFile))
    $insCount = $merge.Invoke($null, [object[]]@([string]$tempRoot, '  euw1/testuser#euw  ', $insMatches.PSObject.BaseObject, [string]$insFile))
    if ($encCount -ne 1 -or $insCount -ne 1) { throw "Expected 1 match per file, got enc=$encCount ins=$insCount" }

    if (!(Test-Path -LiteralPath (Join-Path $tempRoot 'encounters.json'))) { throw 'encounters.json was not created.' }
    if (!(Test-Path -LiteralPath (Join-Path $tempRoot 'insights.json'))) { throw 'insights.json was not created.' }

    $encLoaded = $load.Invoke($null, [object[]]@([string]$tempRoot, 'euw1/testuser#euw', [string]$encFile)) | ConvertFrom-Json
    $insLoaded = $load.Invoke($null, [object[]]@([string]$tempRoot, 'EUW1/TestUser#EUW', [string]$insFile)) | ConvertFrom-Json

    if ($null -eq $encLoaded.matches.EUW1_1 -or $null -ne $encLoaded.matches.EUW1_2) {
        throw 'encounters.json contents were missing or mixed with insights.json.'
    }
    if ($null -eq $insLoaded.matches.EUW1_2 -or $null -ne $insLoaded.matches.EUW1_1 -or $insLoaded.matches.EUW1_2.side -ne 'B') {
        throw 'insights.json contents were missing or mixed with encounters.json.'
    }

    # Re-merging an existing key is a no-op
    $insCount2 = $merge.Invoke($null, [object[]]@([string]$tempRoot, 'euw1/testuser#euw', $insMatches.PSObject.BaseObject, [string]$insFile))
    if ($insCount2 -ne 1) { throw "Duplicate merge changed count to $insCount2" }

    # Field-level backfill adds missing fields without overwriting existing non-null fields
    $backfillMatches = New-Object 'System.Collections.Generic.Dictionary[string,object]'
    $backfillMatch = New-Object 'System.Collections.Generic.Dictionary[string,object]'
    $backfillMatch['cs'] = 7.8
    $backfillMatch['gpm'] = 432
    $backfillMatch['opp'] = 'Orianna'
    $backfillMatch['fd'] = $true
    $backfillMatch['side'] = 'R'
    $backfillMatches['EUW1_2'] = $backfillMatch.PSObject.BaseObject

    $backfillCount = $merge.Invoke($null, [object[]]@([string]$tempRoot, 'euw1/testuser#euw', $backfillMatches.PSObject.BaseObject, [string]$insFile))
    if ($backfillCount -ne 1) { throw "Backfill merge changed count to $backfillCount" }

    $insBackfilled = $load.Invoke($null, [object[]]@([string]$tempRoot, 'EUW1/TestUser#EUW', [string]$insFile)) | ConvertFrom-Json
    $bm = $insBackfilled.matches.EUW1_2
    if ($null -eq $bm -or $bm.cs -ne 7.8 -or $bm.gpm -ne 432 -or $bm.opp -ne 'Orianna' -or $bm.fd -ne $true) {
        throw 'Backfill failed to persist new fields on existing match.'
    }
    if ($bm.side -ne 'B') {
        throw "Backfill overwrote existing non-null field side: expected 'B', got '$($bm.side)'."
    }

    # No-op backfill merge must not rewrite insights.json
    $insPath = Join-Path $tempRoot 'insights.json'
    $sentinelUtc = [DateTime]::SpecifyKind([DateTime]'2020-01-01T00:00:00', 'Utc')
    [IO.File]::SetLastWriteTimeUtc($insPath, $sentinelUtc)
    $backfillCount2 = $merge.Invoke($null, [object[]]@([string]$tempRoot, 'euw1/testuser#euw', $backfillMatches.PSObject.BaseObject, [string]$insFile))
    if ($backfillCount2 -ne 1) { throw "Repeated backfill merge changed count to $backfillCount2" }
    if ([IO.File]::GetLastWriteTimeUtc($insPath) -ne $sentinelUtc) {
        throw 'No-op backfill merge unexpectedly wrote to insights.json.'
    }

    # Null-field handling: existing null gets populated; incoming null does not overwrite non-null
    $nullInitMatches = New-Object 'System.Collections.Generic.Dictionary[string,object]'
    $nullInitMatch = New-Object 'System.Collections.Generic.Dictionary[string,object]'
    $nullInitMatch['t'] = [long]1700000010000
    $nullInitMatch['side'] = 'B'
    $nullInitMatch['opp'] = $null
    $nullInitMatches['EUW1_3'] = $nullInitMatch.PSObject.BaseObject
    $nullCount1 = $merge.Invoke($null, [object[]]@([string]$tempRoot, 'euw1/testuser#euw', $nullInitMatches.PSObject.BaseObject, [string]$insFile))
    if ($nullCount1 -ne 2) { throw "Expected 2 matches after adding EUW1_3, got $nullCount1" }

    $nullBackfillMatches = New-Object 'System.Collections.Generic.Dictionary[string,object]'
    $nullBackfillMatch = New-Object 'System.Collections.Generic.Dictionary[string,object]'
    $nullBackfillMatch['opp'] = 'Lux'
    $nullBackfillMatch['side'] = $null
    $nullBackfillMatches['EUW1_3'] = $nullBackfillMatch.PSObject.BaseObject
    $nullCount2 = $merge.Invoke($null, [object[]]@([string]$tempRoot, 'euw1/testuser#euw', $nullBackfillMatches.PSObject.BaseObject, [string]$insFile))
    if ($nullCount2 -ne 2) { throw "Null-field backfill changed count to $nullCount2" }

    $nullLoaded = ($load.Invoke($null, [object[]]@([string]$tempRoot, 'EUW1/TestUser#EUW', [string]$insFile)) | ConvertFrom-Json).matches.EUW1_3
    if ($nullLoaded.opp -ne 'Lux') { throw "Existing null field opp was not populated: got '$($nullLoaded.opp)'." }
    if ($nullLoaded.side -ne 'B') { throw "Incoming null overwrote existing field side: got '$($nullLoaded.side)'." }

    # ARAM/Arena empty-string opp='' round-trips as non-null '' and is not overwritten
    $emptyInitMatches = New-Object 'System.Collections.Generic.Dictionary[string,object]'
    $emptyInitMatch = New-Object 'System.Collections.Generic.Dictionary[string,object]'
    $emptyInitMatch['t'] = [long]1700000015000
    $emptyInitMatch['opp'] = ''
    $emptyInitMatches['EUW1_4'] = $emptyInitMatch.PSObject.BaseObject
    $emptyCount1 = $merge.Invoke($null, [object[]]@([string]$tempRoot, 'euw1/testuser#euw', $emptyInitMatches.PSObject.BaseObject, [string]$insFile))
    if ($emptyCount1 -ne 3) { throw "Expected 3 matches after adding EUW1_4, got $emptyCount1" }

    $emptyLoaded1 = ($load.Invoke($null, [object[]]@([string]$tempRoot, 'EUW1/TestUser#EUW', [string]$insFile)) | ConvertFrom-Json).matches.EUW1_4
    if ($null -eq $emptyLoaded1.opp -or $emptyLoaded1.opp -ne '') {
        throw "Empty-string opp did not round-trip as non-null '': got '$($emptyLoaded1.opp)'."
    }

    $emptyOverwriteMatches = New-Object 'System.Collections.Generic.Dictionary[string,object]'
    $emptyOverwriteMatch = New-Object 'System.Collections.Generic.Dictionary[string,object]'
    $emptyOverwriteMatch['opp'] = 'Ahri'
    $emptyOverwriteMatches['EUW1_4'] = $emptyOverwriteMatch.PSObject.BaseObject
    $emptyCount2 = $merge.Invoke($null, [object[]]@([string]$tempRoot, 'euw1/testuser#euw', $emptyOverwriteMatches.PSObject.BaseObject, [string]$insFile))
    if ($emptyCount2 -ne 3) { throw "Empty-string backfill changed count to $emptyCount2" }

    $emptyLoaded2 = ($load.Invoke($null, [object[]]@([string]$tempRoot, 'EUW1/TestUser#EUW', [string]$insFile)) | ConvertFrom-Json).matches.EUW1_4
    if ($null -eq $emptyLoaded2.opp -or $emptyLoaded2.opp -ne '') {
        throw "Empty-string opp was overwritten: expected '', got '$($emptyLoaded2.opp)'."
    }

    # LoadAllJson loads all profiles from insights.json without mixing encounters.json
    $secondInsMatches = New-Object 'System.Collections.Generic.Dictionary[string,object]'
    $secondInsMatch = New-Object 'System.Collections.Generic.Dictionary[string,object]'
    $secondInsMatch['t'] = [long]1700000020000
    $secondInsMatch['side'] = 'R'
    $secondInsMatches['NA1_9'] = $secondInsMatch.PSObject.BaseObject
    $secondCount = $merge.Invoke($null, [object[]]@([string]$tempRoot, 'NA1/OtherUser#NA1', $secondInsMatches.PSObject.BaseObject, [string]$insFile))
    if ($secondCount -ne 1) { throw "Expected 1 match for second insights profile, got $secondCount" }

    $allIns = $loadAll.Invoke($null, [object[]]@([string]$tempRoot, [string]$insFile)) | ConvertFrom-Json
    if ($null -eq $allIns.profiles.'euw1/testuser#euw'.EUW1_2 -or $null -eq $allIns.profiles.'na1/otheruser#na1'.NA1_9) {
        throw 'LoadAllJson(root, InsightsFileName) did not return saved insights across profiles.'
    }
    if ($null -ne $allIns.profiles.'euw1/testuser#euw'.EUW1_1) {
        throw 'LoadAllJson(root, InsightsFileName) leaked encounters.json data.'
    }
    $allEnc = $loadAll.Invoke($null, [object[]]@([string]$tempRoot, [string]$encFile)) | ConvertFrom-Json
    if ($null -eq $allEnc.profiles.'euw1/testuser#euw'.EUW1_1 -or $null -ne $allEnc.profiles.'na1/otheruser#na1') {
        throw 'LoadAllJson(root, FileName) did not return isolated encounters.json data.'
    }

    # Corrupt history file is preserved, never overwritten with an empty store
    $corruptFile = Join-Path $tempRoot 'encounters.json'
    $corruptText = '{not valid json'
    [IO.File]::WriteAllText($corruptFile, $corruptText, [Text.UTF8Encoding]::new($false))
    $corruptCount = $merge.Invoke($null, [object[]]@([string]$tempRoot, 'EUW1/TestUser#EUW', $encMatches.PSObject.BaseObject, [string]$encFile))
    if ($corruptCount -ne 0) { throw "Merge on corrupt file should return 0, got $corruptCount" }
    if ([IO.File]::ReadAllText($corruptFile) -ne $corruptText) { throw 'Merge overwrote a corrupt history file.' }
} finally {
    if (Test-Path -LiteralPath $tempRoot) { Remove-Item -LiteralPath $tempRoot -Recurse -Force -ErrorAction SilentlyContinue }
}
'History storage isolation checks passed.'
