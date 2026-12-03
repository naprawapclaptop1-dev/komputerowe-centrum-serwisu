$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$checks = @()
function Add-Check { param([bool]$Passed,[string]$Name); $script:checks += [pscustomobject]@{Passed=$Passed;Name=$Name} }
function Read-Text { param([string]$Name); $p=Join-Path $root $Name; if(-not(Test-Path -LiteralPath $p -PathType Leaf)){throw "Missing source: $Name"}; return [IO.File]::ReadAllText($p,[Text.Encoding]::UTF8) }
$main=Read-Text 'WindowsVersionSwitcherPRO.cs'
$modules=Read-Text 'WindowsVersionSwitcherPRO.Modules.cs'
$versionLines=[IO.File]::ReadAllLines((Join-Path $root 'VERSION.txt'))
$assembly=Read-Text 'AssemblyInfo.cs'
$setup=Read-Text 'SETUP_MODERN.iss'
$sourceGate=Read-Text 'CHECK_SOURCE.cmd'
$validator=Read-Text 'VALIDATE_FIX100_PACKAGE.ps1'
$payload=Read-Text 'VERIFY_PAYLOAD.ps1'
$allow=@(Get-Content -LiteralPath (Join-Path $root 'FIX099_SOURCE_ALLOWLIST.txt') | ForEach-Object {$_.Trim()} | Where-Object {$_})
$manifest= (Get-Content -LiteralPath (Join-Path $root 'FIX099_POWERSHELL_MANIFEST.txt') -Raw -Encoding UTF8).Replace("`r`n","`n")
$policy=Read-Text 'CHECK_FIX119_PUBLISHED_RELEASE_PRESERVATION.ps1'
$safe=[regex]::Match($policy,'\$safePaths\s*=\s*@\((.*?)\)',[Text.RegularExpressions.RegexOptions]::Singleline).Groups[1].Value
$changed=[regex]::Match($policy,'\$currentTagChanges\s*=\s*@\((.*?)\)',[Text.RegularExpressions.RegexOptions]::Singleline).Groups[1].Value
$required=@('CHECK_FIX137_SERVICE_PRO.ps1','FIX137_RELEASE_NOTES.txt','FIX137_MODULE_MAP.txt')
Add-Check ($versionLines.Count -ge 2 -and $versionLines[0].Trim() -eq '1.0.0.107' -and $versionLines[1].Trim() -eq 'FIX200') 'Product release identity is 1.0.0.107 / FIX200'
Add-Check ($assembly.Contains('AssemblyVersion("1.0.0.107")') -and $assembly.Contains('AssemblyFileVersion("1.0.0.107")') -and $assembly.Contains('AssemblyInformationalVersion("FIX200")')) 'Assembly metadata matches the new immutable product release'
Add-Check ($modules.Contains('ProgramVersion = "1.0.0.107"') -and $setup.Contains('#define MyAppVersion "1.0.0.107"') -and $setup.Contains('OutputBaseFilename=KomputeroweCentrumSerwisu_FIX200_INSTALATOR')) 'Updater and installer recipe share the new product version and FIX200 asset name'
$buildAll=Read-Text 'BUILD_ALL.cmd';$buildManager=Read-Text 'BUILD_MANAGER.cmd';$legacyInstallerMenu=Read-Text 'BUILD_INSTALLERS.cmd'
Add-Check ($buildAll.Contains('FIX200') -and $buildManager.Contains('FIX200') -and $legacyInstallerMenu.Contains('FIX200') -and -not $buildAll.Contains('FIX130')) 'All visible build menus identify the active FIX200 build'
Add-Check ($main.Contains('UniversalWindowsMigrationPRO/1.0.0.107') -and $main.Contains('Radio Stream Probe/1.0.0.107') -and $main.Contains('NAPRAW - FIX200')) 'Application diagnostics and product report use the active FIX200 identity'
Add-Check ($sourceGate.Contains('CHECK_FIX137_SERVICE_PRO.ps1') -and $sourceGate.Contains('CHECK_FIX137_SERVICE_PRO.ps1" "Technical edition')) 'Service PRO regression is active in CHECK_SOURCE'
Add-Check (($required | Where-Object {$validator.Contains($_)}).Count -eq $required.Count) 'Full package validator requires the FIX200 regression and docs'
Add-Check (($required | Where-Object {$allow -contains $_}).Count -eq $required.Count) 'Explicit source allowlist contains the FIX200 regression and docs'
Add-Check (($required | Where-Object {$safe.Contains($_)}).Count -eq $required.Count) 'FIX200 test and docs are classified as safe tooling/documentation paths'
Add-Check (($required | Where-Object {$changed.Contains($_)}).Count -eq $required.Count) 'FIX200 artifacts are included in release-preservation path classification'
Add-Check ($manifest -match '(?m)^[0-9A-F]{64}\|CHECK_FIX137_SERVICE_PRO\.ps1$') 'PowerShell SHA-256 manifest contains FIX200 regression test'
Add-Check ($payload.Contains('"CHECK_FIX137_SERVICE_PRO.ps1"') -and $payload.Contains('"1.0.0.107"') -and $payload.Contains('"FIX200"') -and $payload.Contains('"BUILD_ALL.cmd"') -and $payload.Contains('"KCS_FIX101_WORKER.cmd"')) 'Build provenance hashes Service PRO tests, active orchestration and worker with current release identity'
Add-Check (-not (($main+$modules) -match 'BuildServiceProPage|BuildServiceDeskPage|Ledger197|serviceCasesPath|BuildServiceReportDesignerPage')) 'No private desk routes or storage'
Add-Check ($main.Contains('Monitor sprzętu') -and $main.Contains('BuildServiceReport()')) 'Technical tools retained'
$failed=@($checks | Where-Object {-not $_.Passed})
foreach($c in $checks){if($c.Passed){Write-Host ('[PASS] '+$c.Name)}else{Write-Host ('[FAIL] '+$c.Name)}}
if($failed.Count){Write-Host ('[FAIL] FIX200 Service PRO: '+(($failed|ForEach-Object{$_.Name}) -join '; '));exit 1}
Write-Host ('[PASS] FIX200 Service PRO regression checks: '+$checks.Count+'/'+$checks.Count)
exit 0
