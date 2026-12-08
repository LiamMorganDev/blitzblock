[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$build = Join-Path $root 'build'
$source = Join-Path $root 'src'
New-Item -ItemType Directory -Path $build -Force | Out-Null

$csc = Join-Path $env:WINDIR 'Microsoft.NET/Framework64/v4.0.30319/csc.exe'
$exe = Join-Path $build 'BlitzBlock Setup.exe'
$icon = Join-Path $source 'BlitzBlock.ico'
$filters = Join-Path $source 'filters.json'
& $csc /nologo /target:winexe /platform:x64 /optimize+ "/out:$exe" "/win32icon:$icon" `
    /reference:Microsoft.CSharp.dll /reference:System.Windows.Forms.dll /reference:System.Drawing.dll `
    /reference:System.Web.Extensions.dll /reference:System.Management.dll `
    "/resource:$filters,filters.json" `
    (Join-Path $source 'BlitzLauncher.cs') `
    (Join-Path $source 'SetupWizard.cs') `
    (Join-Path $source 'BlitzBlockUpdate.cs') `
    (Join-Path $source 'BlitzBlockTaskbar.cs') `
    (Join-Path $source 'BlitzBlockFilters.cs') `
    (Join-Path $source 'BlitzBlockSettings.cs') `
    (Join-Path $source 'BlitzBlockHistory.cs') `
    (Join-Path $source 'BlitzBlockLeague.cs') `
    (Join-Path $source 'BlitzBlockEncountersUi.cs') `
    (Join-Path $source 'BlitzBlockInsightsUi.cs') `
    (Join-Path $source 'BlitzBlockUi.cs') `
    (Join-Path $source 'BlitzBlockCdp.cs')
if ($LASTEXITCODE) { throw 'Setup build failed.' }
Get-Item -LiteralPath $exe
