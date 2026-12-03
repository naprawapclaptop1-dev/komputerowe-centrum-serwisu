$ErrorActionPreference = 'Stop'
$Root = $PSScriptRoot
$main = [IO.File]::ReadAllText((Join-Path $Root 'WindowsVersionSwitcherPRO.cs'))
$mod = [IO.File]::ReadAllText((Join-Path $Root 'WindowsVersionSwitcherPRO.Modules.cs'))
$version = [IO.File]::ReadAllText((Join-Path $Root 'VERSION.txt'))
$assembly = [IO.File]::ReadAllText((Join-Path $Root 'AssemblyInfo.cs'))
$checks = @()
function Add-Check { param([bool]$Passed,[string]$Name); $script:checks += [pscustomobject]@{Passed=$Passed;Name=$Name} }
Add-Check (-not (($main+$mod) -match 'ServiceProAppointment|Kalendarz wizyt PRO|appointments.xml')) 'No booking routes or calendar storage'
$failed = @($checks | Where-Object { -not $_.Passed })
foreach ($check in $checks) { if ($check.Passed) { Write-Host ('[PASS] ' + $check.Name) } else { Write-Host ('[FAIL] ' + $check.Name) } }
if ($failed.Count) { Write-Host ('[FAIL] FIX139 appointments: ' + (($failed | ForEach-Object { $_.Name }) -join '; ')); exit 1 }
Write-Host ('[PASS] FIX139 appointment checks: {0}/{0}' -f $checks.Count)
exit 0
