$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'KCS_RELEASE_POLICY.ps1')
$checks = @()
function Add-Check { param([bool]$Passed,[string]$Name); $script:checks += [pscustomobject]@{Passed=$Passed;Name=$Name} }
$safePaths = @(
 'BUILD_ALL.cmd','BUILD_INSTALLERS.cmd','BUILD_MANAGER.cmd',
 'CHANGELOG.txt','CHECK_SOURCE.cmd','URUCHOM_TYLKO_TEN_PLIK.cmd','KCS_FIX101_WORKER.cmd','CHECK_FIX072_UPDATE_ENDPOINTS.ps1','CHECK_FIX108_RELEASE_PUBLISHING.ps1','CHECK_FIX112_VERIFICATION.ps1','CHECK_FIX116_RELEASE_VERSION_NORMALIZATION.ps1','CHECK_FIX117_WEBSITE_FEATURES.ps1','CHECK_FIX118_WEBSITE_REGRESSION.ps1','CHECK_FIX119_PUBLISHED_RELEASE_PRESERVATION.ps1','CHECK_FIX123_INSTALLER_INITIALIZATION.ps1','CHECK_FIX124_SOURCE_GATE_DIAGNOSTICS.ps1','CHECK_FIX125_DIAGNOSTICS_PROPAGATION.ps1','CHECK_FIX126_SOURCE_GATE_EXIT_CODE.ps1','CHECK_FIX127_PUBLISHER_VERSION_RESOLVER.ps1','CHECK_FIX128_INTERACTIVE_INSTALL_CONSENT.ps1','CHECK_FIX129_CONFIG_PERSISTENCE.ps1','CHECK_FIX130_DIAGNOSTICS_MONITORING.ps1','CHECK_FIX131_WEBSITE_PRODUCT_MARKER.ps1','CHECK_FIX132_HISTORICAL_TEST_IDENTITY.ps1','FIX132_RELEASE_NOTES.txt','FIX132_MODULE_MAP.txt','FIX131_RELEASE_NOTES.txt','FIX131_MODULE_MAP.txt','FIX124_RELEASE_NOTES.txt','FIX124_MODULE_MAP.txt','FIX125_RELEASE_NOTES.txt','FIX125_MODULE_MAP.txt','FIX126_RELEASE_NOTES.txt','FIX126_MODULE_MAP.txt','FIX127_RELEASE_NOTES.txt','FIX127_MODULE_MAP.txt','FIX128_RELEASE_NOTES.txt','FIX128_MODULE_MAP.txt','FIX129_RELEASE_NOTES.txt','FIX129_MODULE_MAP.txt','FIX130_RELEASE_NOTES.txt','FIX130_MODULE_MAP.txt','FIX099_POWERSHELL_MANIFEST.txt','FIX099_SOURCE_ALLOWLIST.txt','VALIDATE_FIX100_PACKAGE.ps1','PUBLISH_GITHUB_RELEASES.ps1','GENERATE_UPDATE_MANIFEST.ps1','VERIFY_GLOBAL_UPDATE_SERVER.ps1','VERIFY_PUBLIC_DEPLOYMENT.ps1','INSTALL_PUBLISHED_BUILD.ps1','KCS_RELEASE_POLICY.ps1','GLOBAL_UPDATE_DEPLOYMENT.txt','README.txt','README_PORTABLE.txt','UPDATE_MANIFEST_TEMPLATE.xml','website/app.js','website/index.html'
,'CHECK_FIX133_CRLF_IDENTITY_NORMALIZATION.ps1','FIX133_RELEASE_NOTES.txt','FIX133_MODULE_MAP.txt','CHECK_FIX134_RELEASE_POLICY_SYNTAX.ps1','FIX134_RELEASE_NOTES.txt','FIX134_MODULE_MAP.txt','CHECK_FIX135_SOURCE_GATE_EXIT_CAPTURE.ps1','FIX135_RELEASE_NOTES.txt','FIX135_MODULE_MAP.txt','CHECK_FIX072_REPOSITORY_INPUT.ps1','CHECK_FIX136_SOURCE_BUILD_IDENTITY.ps1','FIX136_RELEASE_NOTES.txt','FIX136_MODULE_MAP.txt','CHECK_FIX137_SERVICE_PRO.ps1','FIX137_RELEASE_NOTES.txt','FIX137_MODULE_MAP.txt','CHECK_FIX138_HISTORICAL_RELEASE_REGRESSIONS.ps1','FIX138_RELEASE_NOTES.txt','FIX138_MODULE_MAP.txt','CHECK_FIX139_APPOINTMENTS.ps1','FIX139_RELEASE_NOTES.txt','FIX139_MODULE_MAP.txt','CHECK_FIX140_CALENDAR_COMPILE_GUARD.ps1','CHECK_FIX141_APPOINTMENTS.ps1','FIX146_RELEASE_NOTES.txt','FIX146_MODULE_MAP.txt','CHECK_FIX147_PUBLIC_VERSION_RESOLVER.ps1','FIX147_RELEASE_NOTES.txt','FIX147_MODULE_MAP.txt','CHECK_FIX148_PACKAGE_ARTIFACTS.ps1','FIX148_RELEASE_NOTES.txt','FIX148_MODULE_MAP.txt','CHECK_FIX149_XP_INSTALLER_IDENTITY.ps1','FIX149_RELEASE_NOTES.txt','FIX149_MODULE_MAP.txt','CHECK_FIX150_OPTIONAL_XP_ORCHESTRATION.ps1','FIX150_RELEASE_NOTES.txt','FIX150_MODULE_MAP.txt','CHECK_FIX151_CMD_BOM.ps1','FIX151_RELEASE_NOTES.txt','FIX151_MODULE_MAP.txt','FIX140_RELEASE_NOTES.txt','FIX140_MODULE_MAP.txt','FIX141_RELEASE_NOTES.txt','FIX141_MODULE_MAP.txt','FIX142_RELEASE_NOTES.txt','FIX142_MODULE_MAP.txt','FIX143_RELEASE_NOTES.txt','FIX143_MODULE_MAP.txt','FIX144_RELEASE_NOTES.txt','FIX144_MODULE_MAP.txt','FIX145_RELEASE_NOTES.txt','FIX145_MODULE_MAP.txt')
Add-Check (Test-KcsReleaseIndependentChangeSet -Status 'ahead' -ChangedPaths $safePaths -ReportedPathCount $safePaths.Count -AssetsComplete $true -TagIsAncestor $true) 'Website, tests, release tooling and docs may reuse a complete public release'
$reportedPaths = @(
    'BUILD_ALL.cmd',
    'BUILD_INSTALLERS.cmd',
    'BUILD_INSTALLER_XP.cmd',
    'BUILD_MANAGER.cmd',
    'CHANGELOG.txt',
    'CHECK_FIX119_PUBLISHED_RELEASE_PRESERVATION.ps1',
    'CHECK_FIX147_PUBLIC_VERSION_RESOLVER.ps1',
    'CHECK_FIX148_PACKAGE_ARTIFACTS.ps1',
    'CHECK_FIX149_XP_INSTALLER_IDENTITY.ps1',
    'CHECK_FIX150_OPTIONAL_XP_ORCHESTRATION.ps1',
    'CHECK_FIX151_CMD_BOM.ps1',
    'CHECK_FIX152_POWERSHELL_TEST_BOM.ps1',
    'CHECK_FIX153_VALIDATOR_ENCODING.ps1',
    'CHECK_FIX154_OPTIONAL_XP_DIAGNOSTICS.ps1',
    'CHECK_FIX155_RELEASE_REUSE_POLICY.ps1',
    'CHECK_FIX156_SOURCE_GATE_ARGUMENTS.ps1',
    'CHECK_FIX157_VALIDATOR_MANIFEST_HASH.ps1',
    'CHECK_FIX160_DYNAMIC_RELEASE_TAG.ps1',
    'CHECK_SOURCE.cmd',
    'FIX099_POWERSHELL_MANIFEST.txt',
    'FIX099_SOURCE_ALLOWLIST.txt',
    'FIX147_MODULE_MAP.txt',
    'FIX147_RELEASE_NOTES.txt',
    'FIX148_MODULE_MAP.txt',
    'FIX148_RELEASE_NOTES.txt',
    'FIX149_MODULE_MAP.txt',
    'FIX149_RELEASE_NOTES.txt',
    'FIX150_MODULE_MAP.txt',
    'FIX150_RELEASE_NOTES.txt',
    'FIX151_MODULE_MAP.txt',
    'FIX151_RELEASE_NOTES.txt',
    'FIX152_MODULE_MAP.txt',
    'FIX152_RELEASE_NOTES.txt',
    'FIX153_MODULE_MAP.txt',
    'FIX153_RELEASE_NOTES.txt',
    'FIX154_MODULE_MAP.txt',
    'FIX154_RELEASE_NOTES.txt',
    'FIX155_MODULE_MAP.txt',
    'FIX155_RELEASE_NOTES.txt',
    'FIX156_MODULE_MAP.txt',
    'FIX156_RELEASE_NOTES.txt',
    'FIX157_MODULE_MAP.txt',
    'FIX157_RELEASE_NOTES.txt',
    'FIX158_MODULE_MAP.txt',
    'FIX158_RELEASE_NOTES.txt',
    'FIX160_MODULE_MAP.txt',
    'FIX160_RELEASE_NOTES.txt',
    'KCS_RELEASE_POLICY.ps1',
    'VALIDATE_FIX100_PACKAGE.ps1',
    'VERIFY_PUBLIC_DEPLOYMENT.ps1'
)
Add-Check (Test-KcsReleaseIndependentChangeSet -Status 'ahead' -ChangedPaths $reportedPaths -ReportedPathCount 50 -AssetsComplete $true -TagIsAncestor $true) 'FIX162: all 50 paths from the reported release are eligible for reuse'
$currentTagChanges = @('AssemblyInfo.cs','BUILD_ALL.cmd','BUILD_INSTALLERS.cmd','BUILD_INSTALLER_MODERN.cmd','BUILD_INSTALLER_XP.cmd','BUILD_MANAGER.cmd','BUILD_PORTABLE.cmd','CHANGELOG.txt','CHECK_FIX108_RELEASE_PUBLISHING.ps1','CHECK_FIX112_VERIFICATION.ps1','CHECK_FIX117_WEBSITE_FEATURES.ps1','CHECK_FIX118_WEBSITE_REGRESSION.ps1','CHECK_FIX119_PUBLISHED_RELEASE_PRESERVATION.ps1','CHECK_FIX123_INSTALLER_INITIALIZATION.ps1','CHECK_FIX124_SOURCE_GATE_DIAGNOSTICS.ps1','CHECK_FIX125_DIAGNOSTICS_PROPAGATION.ps1','CHECK_FIX126_SOURCE_GATE_EXIT_CODE.ps1','CHECK_FIX127_PUBLISHER_VERSION_RESOLVER.ps1','CHECK_FIX128_INTERACTIVE_INSTALL_CONSENT.ps1','CHECK_FIX129_CONFIG_PERSISTENCE.ps1','CHECK_SOURCE.cmd','FIX099_POWERSHELL_MANIFEST.txt','FIX099_SOURCE_ALLOWLIST.txt','GENERATE_UPDATE_MANIFEST.ps1','GLOBAL_UPDATE_DEPLOYMENT.txt','INSTALL_PUBLISHED_BUILD.ps1','KCS_FIX101_WORKER.cmd','KCS_RELEASE_POLICY.ps1','PUBLISH_GITHUB_RELEASES.ps1','README.txt','README_PORTABLE.txt','SETUP_LEGACY_XP.iss','SETUP_MODERN.iss','UPDATE_MANIFEST_TEMPLATE.xml','URUCHOM_TYLKO_TEN_PLIK.cmd','VALIDATE_FIX100_PACKAGE.ps1','VERIFY_BUILD.ps1','VERIFY_GLOBAL_UPDATE_SERVER.ps1','VERIFY_PAYLOAD.ps1','VERIFY_PUBLIC_DEPLOYMENT.ps1','VERSION.txt','WindowsVersionSwitcherPRO.Modules.cs','WindowsVersionSwitcherPRO.cs','website/app.js','website/index.html','CHECK_FIX130_DIAGNOSTICS_MONITORING.ps1','FIX130_MODULE_MAP.txt','FIX130_RELEASE_NOTES.txt','CHECK_FIX131_WEBSITE_PRODUCT_MARKER.ps1','FIX131_MODULE_MAP.txt','FIX131_RELEASE_NOTES.txt','CHECK_FIX132_HISTORICAL_TEST_IDENTITY.ps1','FIX132_MODULE_MAP.txt','FIX132_RELEASE_NOTES.txt','CHECK_FIX133_CRLF_IDENTITY_NORMALIZATION.ps1','FIX133_RELEASE_NOTES.txt','FIX133_MODULE_MAP.txt','CHECK_FIX134_RELEASE_POLICY_SYNTAX.ps1','FIX134_RELEASE_NOTES.txt','FIX134_MODULE_MAP.txt','CHECK_FIX135_SOURCE_GATE_EXIT_CAPTURE.ps1','FIX135_RELEASE_NOTES.txt','FIX135_MODULE_MAP.txt','CHECK_FIX072_REPOSITORY_INPUT.ps1','CHECK_FIX136_SOURCE_BUILD_IDENTITY.ps1','FIX136_RELEASE_NOTES.txt','FIX136_MODULE_MAP.txt','CHECK_FIX137_SERVICE_PRO.ps1','FIX137_RELEASE_NOTES.txt','FIX137_MODULE_MAP.txt','CHECK_FIX138_HISTORICAL_RELEASE_REGRESSIONS.ps1','FIX138_RELEASE_NOTES.txt','FIX138_MODULE_MAP.txt','CHECK_FIX139_APPOINTMENTS.ps1','FIX139_RELEASE_NOTES.txt','FIX139_MODULE_MAP.txt','CHECK_FIX140_CALENDAR_COMPILE_GUARD.ps1','CHECK_FIX141_APPOINTMENTS.ps1','FIX146_RELEASE_NOTES.txt','FIX146_MODULE_MAP.txt','CHECK_FIX147_PUBLIC_VERSION_RESOLVER.ps1','FIX147_RELEASE_NOTES.txt','FIX147_MODULE_MAP.txt','CHECK_FIX148_PACKAGE_ARTIFACTS.ps1','FIX148_RELEASE_NOTES.txt','FIX148_MODULE_MAP.txt','CHECK_FIX149_XP_INSTALLER_IDENTITY.ps1','FIX149_RELEASE_NOTES.txt','FIX149_MODULE_MAP.txt','CHECK_FIX150_OPTIONAL_XP_ORCHESTRATION.ps1','FIX150_RELEASE_NOTES.txt','FIX150_MODULE_MAP.txt','CHECK_FIX151_CMD_BOM.ps1','FIX151_RELEASE_NOTES.txt','FIX151_MODULE_MAP.txt','FIX140_RELEASE_NOTES.txt','FIX140_MODULE_MAP.txt','FIX141_RELEASE_NOTES.txt','FIX141_MODULE_MAP.txt','FIX142_RELEASE_NOTES.txt','FIX142_MODULE_MAP.txt','FIX143_RELEASE_NOTES.txt','FIX143_MODULE_MAP.txt','FIX144_RELEASE_NOTES.txt','FIX144_MODULE_MAP.txt','FIX145_RELEASE_NOTES.txt','FIX145_MODULE_MAP.txt')
Add-Check (-not (Test-KcsReleaseIndependentChangeSet -Status 'ahead' -ChangedPaths $currentTagChanges -ReportedPathCount $currentTagChanges.Count -AssetsComplete $true -TagIsAncestor $true)) 'FIX140/FIX219 application, assembly and installer changes require a new immutable product release instead of reusing v1.0.0.75'
Add-Check (Test-KcsReleaseIndependentChangeSet -Status 'ahead' -ChangedPaths $safePaths -ReportedPathCount $safePaths.Count -AssetsComplete $true -TagIsAncestor $true) 'Website, tests, tooling and docs from the next baseline remain eligible for safe release reuse'
Add-Check (-not (Test-KcsReleaseIndependentChangeSet -Status 'ahead' -ChangedPaths @('WindowsVersionSwitcherPRO.cs') -ReportedPathCount 1 -AssetsComplete $true -TagIsAncestor $true)) 'Application C# changes cannot reuse an old public release'
Add-Check (-not (Test-KcsReleaseIndependentChangeSet -Status 'ahead' -ChangedPaths @('SETUP_MODERN.iss') -ReportedPathCount 1 -AssetsComplete $true -TagIsAncestor $true)) 'Installer recipe changes cannot reuse an old public release'
Add-Check (-not (Test-KcsReleaseIndependentChangeSet -Status 'ahead' -ChangedPaths @('NaprawaPC.ico') -ReportedPathCount 1 -AssetsComplete $true -TagIsAncestor $true)) 'Application resource changes cannot reuse an old public release'
Add-Check (-not (Test-KcsReleaseIndependentChangeSet -Status 'diverged' -ChangedPaths @() -ReportedPathCount 0 -AssetsComplete $true -TagIsAncestor $false)) 'Diverged history fails closed'
Add-Check (-not (Test-KcsReleaseIndependentChangeSet -Status 'ahead' -ChangedPaths @('website/app.js') -ReportedPathCount 1 -AssetsComplete $false -TagIsAncestor $true)) 'Incomplete public release asset set fails closed'
Add-Check (-not (Test-KcsReleaseIndependentChangeSet -Status 'ahead' -ChangedPaths @('website/app.js') -ReportedPathCount 300 -AssetsComplete $true -TagIsAncestor $true)) 'Potentially truncated GitHub comparison fails closed'
Add-Check (-not (Test-KcsReleaseIndependentChangeSet -Status 'ahead' -ChangedPaths @('unknown.bin') -ReportedPathCount 1 -AssetsComplete $true -TagIsAncestor $true)) 'Unknown changed files fail closed'
$xmlBytes=[Text.Encoding]::UTF8.GetBytes('<?xml version="1.0" encoding="utf-8"?><Update version="1.0.0.70" />')
$xmlText=ConvertTo-KcsResponseText -Content $xmlBytes
$xmlDoc=[xml]$xmlText
Add-Check ($xmlDoc.DocumentElement.Name -eq 'Update' -and $xmlDoc.DocumentElement.GetAttribute('version') -eq '1.0.0.70') 'PowerShell 5.1 byte-array HTTP content is decoded as UTF-8 before XML parsing'
$sumBytes=[Text.Encoding]::UTF8.GetBytes(('a'*64)+'  package.exe')
$sumText=ConvertTo-KcsResponseText -Content $sumBytes
Add-Check ($sumText.Contains('package.exe') -and $sumText.Contains(('a'*64))) 'Byte-array checksum response is decoded as UTF-8 text'
$publisher=Get-Content -LiteralPath (Join-Path $PSScriptRoot 'PUBLISH_GITHUB_RELEASES.ps1') -Raw -Encoding UTF8
$globalVerifier=Get-Content -LiteralPath (Join-Path $PSScriptRoot 'VERIFY_GLOBAL_UPDATE_SERVER.ps1') -Raw -Encoding UTF8
Add-Check ($publisher.Contains('compare/$Tag...') -and $publisher.Contains('Test-KcsReleaseIndependentChangeSet') -and $publisher.Contains('$reusePublishedRelease')) 'Publisher classifies changes against the published tag before reusing assets'
Add-Check ($publisher.Contains('Nie modyfikuję publicznego wydania') -and $publisher -notmatch 'release upload.*--clobber' -and $publisher -notmatch 'release delete-asset') 'Public release assets are never deleted or clobbered'
Add-Check ($publisher.Contains('$publicMissing.Count -gt 0') -and $publisher.Contains('$releaseInfo.isDraft') -and $publisher.Contains('$compare.base_commit.sha')) 'Missing assets, draft state and tag ancestry are checked before reusing a public release'
Add-Check ($publisher.Contains('$Version="1.0.0.126"') -and $publisher.Contains('$Tag="v$Version"')) 'New immutable product version 1.0.0.126 and public release tag are configured'
Add-Check ($globalVerifier.Contains('ConvertTo-KcsResponseText -Content $manifest.Content') -and $globalVerifier.Contains('ConvertTo-KcsResponseText -Content $sumResponse.Content')) 'Global verifier uses safe response decoding for XML and checksums'
$failed=@($checks | Where-Object {-not $_.Passed})
foreach($c in $checks){if($c.Passed){Write-Host ('[PASS] '+$c.Name)}else{Write-Host ('[FAIL] '+$c.Name)}}
if($failed.Count){Write-Host ('[FAIL] FIX119 release preservation: '+(($failed | ForEach-Object {$_.Name}) -join '; '));exit 1}
Write-Host ('[PASS] FIX119 published-release preservation checks: '+$checks.Count+'/'+$checks.Count)
exit 0
