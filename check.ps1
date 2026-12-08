[CmdletBinding()]
param()

# Local CI for main: build, run the tests and check whitespace. GitHub CI runs on the release branch.
$ErrorActionPreference = 'Stop'
# A PowerShell 7 module path breaks the Windows PowerShell child processes.
Remove-Item Env:PSModulePath -ErrorAction SilentlyContinue
$root = $PSScriptRoot
$setup = Join-Path $root 'build\BlitzBlock Setup.exe'

& powershell -NoProfile -File (Join-Path $root 'build.ps1') | Out-Null
if ($LASTEXITCODE) { throw 'Build failed.' }

$tests = 'Check-Update', 'Check-History', 'Check-InsightsJs', 'Check-Launch', 'Check-SingleInstance'
$mutex = New-Object System.Threading.Mutex($false, 'Local\LiamMorganDev.BlitzBlock')
try {
    if ($mutex.WaitOne(0)) { $mutex.ReleaseMutex() }
    else {
        # The contention check needs the session lock; release CI still runs it.
        Write-Warning 'BlitzBlock is running, so Check-SingleInstance is skipped.'
        $tests = $tests | Where-Object { $_ -ne 'Check-SingleInstance' }
    }
} catch [System.Threading.AbandonedMutexException] { $mutex.ReleaseMutex() }
finally { $mutex.Dispose() }

foreach ($test in $tests) {
    & powershell -NoProfile -File (Join-Path $root "tests\$test.ps1") -Setup $setup
    if ($LASTEXITCODE) { throw "$test failed." }
}
git -C $root diff --check
if ($LASTEXITCODE) { throw 'git diff --check found whitespace errors.' }
'All checks passed.'
