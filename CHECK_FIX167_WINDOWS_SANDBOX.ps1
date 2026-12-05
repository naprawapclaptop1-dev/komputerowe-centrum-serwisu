param([string]$PreviousInstaller)
$ErrorActionPreference='Stop'
$current=Join-Path $PSScriptRoot 'dist\installers\KomputeroweCentrumSerwisu_FIX208_INSTALATOR.exe'
if(!(Test-Path -LiteralPath $current)){throw 'Najpierw zbuduj instalator FIX208.'}
if(!$PreviousInstaller){
 Add-Type -AssemblyName System.Windows.Forms
 $pick=New-Object Windows.Forms.OpenFileDialog
 $pick.Title='Wybierz instalator poprzedniej wersji do testu aktualizacji'
 $pick.Filter='Instalator Windows|*.exe'
 if($pick.ShowDialog() -ne 'OK'){return}
 $PreviousInstaller=$pick.FileName
}
$previous=(Resolve-Path -LiteralPath $PreviousInstaller).Path
$old=[version]([Diagnostics.FileVersionInfo]::GetVersionInfo($previous).FileVersion -replace '[^0-9.].*$','')
if($old -ge [version]'1.0.0.115'){throw 'Wybierz wcześniejszy instalator.'}
$sandbox=Get-Command WindowsSandbox.exe -ErrorAction Stop
$root=Join-Path $env:LOCALAPPDATA ('KomputeroweCentrumSerwisu\TestyWydania\'+[guid]::NewGuid())
$inputDir=Join-Path $root 'wejscie';$result=Join-Path $root 'wynik'
New-Item -Type Directory -Path $inputDir,$result -Force|Out-Null
Copy-Item -LiteralPath $previous -Destination (Join-Path $inputDir 'previous.exe')
Copy-Item -LiteralPath $current -Destination (Join-Path $inputDir 'current.exe')
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'CHECK_FIX165_RESTORE.ps1') -Destination $inputDir
@'
$ErrorActionPreference='Stop'
try {
 $app='C:\KCS-QA\KomputeroweCentrumSerwisu.exe'
 foreach($f in 'previous','current'){
   $p=Start-Process "C:\Inputs\$f.exe" -ArgumentList '/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART','/SP-','/DIR=C:\KCS-QA' -PassThru -Wait
   if($p.ExitCode -ne 0 -or !(Test-Path $app)){throw "Blad instalacji $f, kod $($p.ExitCode)"}
   $v=[Diagnostics.FileVersionInfo]::GetVersionInfo($app)
   if($f -eq 'previous'){$old=$v.FileVersion}
 }
 if($v.FileMajorPart -ne 1 -or $v.FileMinorPart -ne 0 -or $v.FileBuildPart -ne 0 -or $v.FilePrivatePart -ne 115 -or $old -eq $v.FileVersion){throw 'Aktualizacja nie zmienila wersji na 1.0.0.115.'}
 & powershell.exe -NoProfile -ExecutionPolicy Bypass -File C:\Inputs\CHECK_FIX165_RESTORE.ps1 -ExePath $app *> C:\Results\testy.txt
 if($LASTEXITCODE){throw 'Niepowodzenie testow plikow. Zobacz testy.txt.'}
 "PASS: instalacja $old, aktualizacja do $($v.FileVersion) i odtworzenie probki" | Out-File C:\Results\status.txt
} catch { "FAIL: $_" | Out-File C:\Results\status.txt }
'@ | Set-Content -Encoding UTF8 -LiteralPath (Join-Path $inputDir 'run.ps1')
$escapedIn=[Security.SecurityElement]::Escape($inputDir)
$escapedOut=[Security.SecurityElement]::Escape($result)
$config=Join-Path $root 'Test.wsb'
"<Configuration><Networking>Disable</Networking><MappedFolders><MappedFolder><HostFolder>$escapedIn</HostFolder><SandboxFolder>C:\Inputs</SandboxFolder><ReadOnly>true</ReadOnly></MappedFolder><MappedFolder><HostFolder>$escapedOut</HostFolder><SandboxFolder>C:\Results</SandboxFolder><ReadOnly>false</ReadOnly></MappedFolder></MappedFolders><LogonCommand><Command>powershell.exe -NoProfile -ExecutionPolicy Bypass -File C:\Inputs\run.ps1</Command></LogonCommand></Configuration>" | Set-Content -Encoding UTF8 -LiteralPath $config
Start-Process $sandbox.Source -ArgumentList ('"'+$config+'"')
Write-Host "Raport z Windows Sandbox: $result"
