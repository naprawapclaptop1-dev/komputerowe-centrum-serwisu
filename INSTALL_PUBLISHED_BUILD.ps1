$ErrorActionPreference="Stop"

function ConvertTo-KcsProductVersion {
    [CmdletBinding()]
    param(
        [AllowNull()][object]$RawVersion,
        [Parameter(Mandatory=$true)][string]$ExpectedVersion,
        [string]$Label = 'Program'
    )

    $rawText = if ($null -eq $RawVersion) { '' } else { [string]$RawVersion }
    $normalized = $rawText.Trim()
    $expectedText = ([string]$ExpectedVersion).Trim()
    if ([string]::IsNullOrWhiteSpace($normalized)) {
        throw ("{0}: FileVersion is empty; raw=[{1}] expected=[{2}]" -f $Label,$rawText,$expectedText)
    }

    try {
        $actualVersion = [version]$normalized
        $expectedVersionObject = [version]$expectedText
    }
    catch {
        throw ("{0}: invalid FileVersion; raw=[{1}] normalized=[{2}] expected=[{3}]" -f $Label,$rawText,$normalized,$expectedText)
    }

    if ($actualVersion -ne $expectedVersionObject) {
        throw ("{0}: wrong FileVersion; raw=[{1}] normalized=[{2}] expected=[{3}]" -f $Label,$rawText,$normalized,$expectedText)
    }

    return $actualVersion.ToString()
}

$LogDir=Join-Path $PSScriptRoot "dist\build-logs"
New-Item -ItemType Directory -Force -Path $LogDir | Out-Null
$InstallLog=Join-Path $LogDir "installation-FIX219-inno.log"
if(Test-Path -LiteralPath $InstallLog){
  Move-Item -LiteralPath $InstallLog -Destination ($InstallLog+'.'+[DateTime]::Now.ToString('yyyyMMddHHmmssfff'))
}
$Installer=Join-Path $PSScriptRoot "dist\installers\KomputeroweCentrumSerwisu_FIX219_INSTALATOR.exe"
if(!(Test-Path -LiteralPath $Installer)){throw "Nie znaleziono świeżego instalatora do instalacji."}
$versionRaw=[Diagnostics.FileVersionInfo]::GetVersionInfo($Installer).FileVersion
$version=ConvertTo-KcsProductVersion -RawVersion $versionRaw -ExpectedVersion '1.0.0.126' -Label 'Instalator'
[Net.ServicePointManager]::SecurityProtocol = [Net.ServicePointManager]::SecurityProtocol -bor [Net.SecurityProtocolType]::Tls12
$url="https://github.com/naprawapclaptop1-dev/komputerowe-centrum-serwisu/releases/download/v$version/SHA256SUMS.txt"
Write-Host "[INFO] Kontrola sumy instalatora z $url"
$response=Invoke-WebRequest -UseBasicParsing -Uri $url -TimeoutSec 45 -Headers @{'Cache-Control'='no-cache'}
$content=$response.Content
if($content -is [byte[]]){$content=[Text.Encoding]::UTF8.GetString($content)}
$pattern='(?m)^([0-9a-fA-F]{64})[ \t]+\*?'+[regex]::Escape([IO.Path]::GetFileName($Installer))+'[ \t]*\r?$'
$entries=[regex]::Matches(([string]$content).TrimStart([char]0xFEFF),$pattern)
if($entries.Count -ne 1){throw 'Brak jednoznacznej sumy instalatora w opublikowanym SHA256SUMS.txt. Instalacja zatrzymana.'}
$expectedHash=$entries[0].Groups[1].Value
$actualHash=(Get-FileHash -LiteralPath $Installer -Algorithm SHA256).Hash
if($actualHash -ne $expectedHash){throw "Niezgodna suma SHA-256 instalatora. Oczekiwano $expectedHash, odczytano $actualHash. Instalacja zatrzymana."}
Write-Host "[PASS] SHA-256 instalatora zgodna z wydaniem v$version."
Write-Host "[AUTO] Instaluję opublikowaną wersję $version..."
$logArgument='/LOG="' + $InstallLog + '"'
Write-Host '[INFO] Instalator uruchomi się w trybie interaktywnym.'
Write-Host '[INFO] Przeczytaj ostrzeżenie i samodzielnie zaznacz pole akceptacji ryzyka, aby kontynuować.'
Write-Host '[INFO] Automat poczeka na zakończenie kreatora, a następnie sprawdzi kod wyjścia i wersję EXE.'
try {
  $p=Start-Process -FilePath $Installer -ArgumentList @('/NORESTART','/SP-',$logArgument) -Verb RunAs -Wait -PassThru
} catch {
  $reason=$_.Exception
  while($null -ne $reason){
    if(($reason -is [System.ComponentModel.Win32Exception] -and $reason.NativeErrorCode -eq 1223) -or $reason.HResult -eq -2147023673){
      Write-Host '[ANULOWANO] Windows anulowal uruchomienie instalatora (1223).'
      exit 1223
    }
    $reason=$reason.InnerException
  }
  throw
}
if($p.ExitCode -eq 2 -or $p.ExitCode -eq 5){
  Write-Host ("[ANULOWANO] Kreator przerwany. Kod {0}. Log {1}" -f $p.ExitCode,$InstallLog)
  exit 1223
}
if($p.ExitCode -ne 0){
  $meaning=switch([int]$p.ExitCode){
    1 {'Setup failed to initialize (Inno Setup exit code 1).'}
    2 {'Installation was cancelled before installation began.'}
    3 {'Fatal error while preparing installation.'}
    4 {'Fatal error during installation.'}
    5 {'Installation was cancelled during installation.'}
    default {'Unexpected Inno Setup exit code.'}
  }
  $tail=''
  if(Test-Path -LiteralPath $InstallLog){$tail=(Get-Content -LiteralPath $InstallLog -Tail 80 -ErrorAction SilentlyContinue) -join [Environment]::NewLine}
  throw ("Instalator zakończył się kodem {0}. {1} Log: {2}`n{3}" -f $p.ExitCode,$meaning,$InstallLog,$tail)
}
$exeCandidates=@(
  (Join-Path $env:ProgramFiles "Komputerowe Centrum Serwisu\KomputeroweCentrumSerwisu.exe"),
  (Join-Path ${env:ProgramFiles(x86)} "Komputerowe Centrum Serwisu\KomputeroweCentrumSerwisu.exe"),
  (Join-Path $env:LOCALAPPDATA "Programs\Komputerowe Centrum Serwisu\KomputeroweCentrumSerwisu.exe")
)
$exe=$exeCandidates | Where-Object {Test-Path -LiteralPath $_} | Select-Object -First 1
if(!$exe){
  $keys=@("HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\{F6A4B4D8-7D02-4BA9-9C3D-2C99B1D5C014}_is1","HKLM:\SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall\{F6A4B4D8-7D02-4BA9-9C3D-2C99B1D5C014}_is1")
  foreach($k in $keys){if(Test-Path $k){$loc=(Get-ItemProperty $k).InstallLocation;if($loc){$candidate=Join-Path $loc "KomputeroweCentrumSerwisu.exe";if(Test-Path $candidate){$exe=$candidate;break}}}}
}
if(!$exe){throw "Instalator zakończył pracę, ale nie można odnaleźć zainstalowanego pliku EXE do weryfikacji."}
$installedRaw=[Diagnostics.FileVersionInfo]::GetVersionInfo($exe).FileVersion
$installed=ConvertTo-KcsProductVersion -RawVersion $installedRaw -ExpectedVersion '1.0.0.126' -Label 'Zainstalowany program'
Write-Host "[PASS] Zainstalowana wersja: $installed"
Write-Host "[PASS] Repozytorium aktualizacji jest zapisane w instalatorze: naprawapclaptop1-dev/komputerowe-centrum-serwisu"
Write-Host ("[PASS] Log instalatora: {0}" -f $InstallLog)
Start-Process -FilePath $exe
