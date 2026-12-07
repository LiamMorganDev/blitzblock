param([switch]$AutoStart)

$ErrorActionPreference = 'Stop'
$blitzArgs = if ($AutoStart) { '--autostart' }
$node = Join-Path $PSScriptRoot 'node.exe'
if (!(Test-Path -LiteralPath $node)) { $node = (Get-Command node.exe).Source }
& $node (Join-Path $PSScriptRoot 'blitz.cjs') @blitzArgs
exit $LASTEXITCODE
