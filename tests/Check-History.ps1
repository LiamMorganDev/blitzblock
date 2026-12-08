param([Parameter(Mandatory)][string]$Setup)

$ErrorActionPreference = 'Stop'
$asm = [Reflection.Assembly]::LoadFrom((Resolve-Path -LiteralPath $Setup).Path)
$type = $asm.GetType('BlitzBlockHistory')
$flags = [Reflection.BindingFlags]'NonPublic,Static'
$merge = $type.GetMethod('MergeMatches', $flags)
$load = $type.GetMethod('LoadProfileJson', $flags)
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
