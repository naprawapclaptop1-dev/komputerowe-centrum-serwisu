$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$mod = [IO.File]::ReadAllText((Join-Path $root 'WindowsVersionSwitcherPRO.Modules.cs'))
$version = [IO.File]::ReadAllText((Join-Path $root 'VERSION.txt'))
$assembly = [IO.File]::ReadAllText((Join-Path $root 'AssemblyInfo.cs'))
$checks = @()
function Add-Check { param([bool]$Passed,[string]$Name); $script:checks += [pscustomobject]@{Passed=$Passed;Name=$Name} }
Add-Check (($version -match '(?m)^1\.0\.0\.107\s*$') -and (([IO.File]::ReadAllLines((Join-Path $root 'VERSION.txt'))[1]).Trim() -eq 'FIX200')) 'VERSION.txt identifies immutable FIX200 release'
Add-Check ($assembly.Contains('AssemblyVersion("1.0.0.107")') -and $assembly.Contains('AssemblyFileVersion("1.0.0.107")') -and $assembly.Contains('AssemblyInformationalVersion("FIX200")')) 'Assembly metadata matches FIX200 release'
Add-Check (-not $mod.Contains('LoadServiceProAppointments')) 'Calendar removed'
$form = [IO.File]::ReadAllText((Join-Path $root 'WindowsVersionSwitcherPRO.cs'))
$restore = [regex]::Match($form,'(?s)private void BuildRestore\(\)(.*?)private void BuildTools').Groups[1].Value
$mode = [regex]::Match($restore,'Panel mode=Card\(p,"[^"]+",10,(\d+),950,(\d+)\)')
$image = [regex]::Match($restore,'Panel image=Card\(p,"[^"]+",10,(\d+),950,')
$button = [regex]::Match($restore,'restoreButton=ButtonAt\(mode,"[^"]+",450,(\d+),240,')
$height = [regex]::Match($form,'return ButtonAt\(p,text,x,y,w,(\d+),click\)')
$note = [regex]::Match($restore,'restoreHint\s*=\s*LabelAt\(mode,"[^"]*",18,(\d+),900,(\d+)\)')
Add-Check ($mode.Success -and $image.Success -and ([int]$image.Groups[1].Value - [int]$mode.Groups[1].Value - [int]$mode.Groups[2].Value -ge 12)) 'FIX200: separate restore cards'
Add-Check ($button.Success -and $height.Success -and $note.Success -and ([int]$note.Groups[1].Value - [int]$button.Groups[1].Value - [int]$height.Groups[1].Value -ge 8) -and ([int]$mode.Groups[2].Value - [int]$note.Groups[1].Value - [int]$note.Groups[2].Value -ge 8)) 'FIX200: restore action and description fit inside the card'
$failed = @($checks | Where-Object { -not $_.Passed })
foreach ($check in $checks) { if ($check.Passed) { Write-Host ('[PASS] ' + $check.Name) } else { Write-Host ('[FAIL] ' + $check.Name) } }
if ($failed.Count) { Write-Host ('[FAIL] FIX200 calendar compile guard: ' + (($failed | ForEach-Object { $_.Name }) -join '; ')); exit 1 }
Write-Host ('[PASS] FIX200 calendar compile guard: {0}/{0}' -f $checks.Count)
exit 0
