$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$mod = [IO.File]::ReadAllText((Join-Path $root 'WindowsVersionSwitcherPRO.Modules.cs'))
$version = [IO.File]::ReadAllText((Join-Path $root 'VERSION.txt'))
$assembly = [IO.File]::ReadAllText((Join-Path $root 'AssemblyInfo.cs'))
$checks = @()
function Add-Check { param([bool]$Passed,[string]$Name); $script:checks += [pscustomobject]@{Passed=$Passed;Name=$Name} }
$identity = [IO.File]::ReadAllLines((Join-Path $root 'VERSION.txt'))
$product = $identity[0].Trim()
$fix = $identity[1].Trim()
Add-Check (($product -match '^\d+\.\d+\.\d+\.\d+$') -and ($fix -eq 'FIX230')) 'VERSION.txt identifies immutable FIX230 release'
Add-Check ($assembly.Contains(('AssemblyVersion("{0}")' -f $product)) -and $assembly.Contains(('AssemblyFileVersion("{0}")' -f $product)) -and $assembly.Contains(('AssemblyInformationalVersion("{0}")' -f $fix))) 'Assembly metadata matches FIX230 release'
$client = [IO.File]::ReadAllText((Join-Path $root 'website/app.js'))
Add-Check ($client.Contains(("const productVersion = '{0}'" -f $product)) -and $client.Contains(("KomputeroweCentrumSerwisu_{0}_INSTALATOR.exe" -f $fix)) -and $client.Contains(("KomputeroweCentrumSerwisu_{0}_PORTABLE.exe" -f $fix))) 'Website assets match the application release' 
Add-Check (-not $mod.Contains('LoadServiceProAppointments')) 'Calendar removed'
$form = [IO.File]::ReadAllText((Join-Path $root 'WindowsVersionSwitcherPRO.cs'))
$restore = [regex]::Match($form,'(?s)private void BuildRestore\(\)(.*?)private void LoadToolList').Groups[1].Value
$mode = [regex]::Match($restore,'Panel mode=Card\(p,"[^"]+",10,modeY,w,compact\?(\d+):(\d+)\)')
$imageOffset = [regex]::Match($restore,'int imageY=modeY\+\(compact\?(\d+):(\d+)\)')
$image = [regex]::Match($restore,'Panel image=Card\(p,"[^"]+",10,imageY,w,')
$button = [regex]::Match($restore,'restoreButton=ButtonAt\(mode,"[^"]+",compact\?18:450,compact\?(\d+):(\d+),compact\?buttonW:240,delegate')
$height = [regex]::Match($form,'return ButtonAt\(p,text,x,y,w,(\d+),click\)')
$note = [regex]::Match($restore,'restoreHint=LabelAt\(mode,"",18,compact\?(\d+):(\d+),w-50,compact\?(\d+):(\d+)\)')
foreach ($index in 1,2) {
    $layout = @('compact','wide')[$index-1]
    $cardHeight = [int]$mode.Groups[$index].Value
    $noteTop = [int]$note.Groups[$index].Value
    $noteHeight = [int]$note.Groups[($index+2)].Value
    $buttonBottom = [int]$button.Groups[$index].Value + [int]$height.Groups[1].Value
    Add-Check ($mode.Success -and $image.Success -and $imageOffset.Success -and ([int]$imageOffset.Groups[$index].Value - $cardHeight -ge 12)) "Separate restore cards ($layout)"
    Add-Check ($button.Success -and $height.Success -and $mode.Success -and $note.Success -and ($noteTop - $buttonBottom -ge 8) -and ($cardHeight - $noteTop - $noteHeight -ge 8)) "Restore action and description fit inside card ($layout)"
}
$failed = @($checks | Where-Object { -not $_.Passed })
foreach ($check in $checks) { if ($check.Passed) { Write-Host ('[PASS] ' + $check.Name) } else { Write-Host ('[FAIL] ' + $check.Name) } }
if ($failed.Count) { Write-Host ('[FAIL] FIX230 calendar compile guard: ' + (($failed | ForEach-Object { $_.Name }) -join '; ')); exit 1 }
Write-Host ('[PASS] FIX230 calendar compile guard: {0}/{0}' -f $checks.Count)
exit 0
