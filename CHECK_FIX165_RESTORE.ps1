param([Parameter(Mandatory=$true)][string]$ExePath)
$ErrorActionPreference = 'Stop'
$asm = [Reflection.Assembly]::Load([IO.File]::ReadAllBytes($ExePath))
$form = $asm.GetType('NaprawaPC.WindowsSwitcher.MainForm',$true)
$method = $form.GetMethod('InspectBackupFiles',[Reflection.BindingFlags]'Static,NonPublic')
$job = [Activator]::CreateInstance($form.GetNestedType('RestoreJob',[Reflection.BindingFlags]::NonPublic),$true)
$dir = Join-Path ([IO.Path]::GetTempPath()) ('KCS-restore-' + [guid]::NewGuid().ToString('N'))
try {
    $src = [IO.Directory]::CreateDirectory((Join-Path $dir 'backup\Files\Docs')).FullName
    $target = [IO.Directory]::CreateDirectory((Join-Path $dir 'target\Docs')).FullName
    $job.Target = Split-Path $target
    $job.Manifest = Join-Path $dir 'backup\Backup.xml'
    $file = Join-Path $src 'a.txt'
    [IO.File]::WriteAllText($file,'abc')
    [IO.File]::WriteAllText((Join-Path $target 'a.txt'),'original')
    $prefix = '<NaprawaPCBackup FilesCopied="1"><Roots><Root Source="C:\Docs" Relative="Files\Docs"/></Roots>'
    $index = '<Files><File Path="Files\Docs\a.txt" Size="3" SHA256="ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad"/></Files>'
    [IO.File]::WriteAllText($job.Manifest,$prefix+$index+'</NaprawaPCBackup>')
    $r = $method.Invoke($null,@($job,$false))
    if ($r.Skipped -ne 1 -or $r.NewFiles -ne 0) { throw 'Skip preview failed' }
    $job.Overwrite = $true
    $r = $method.Invoke($null,@($job,$false))
    if ($r.Replacements.Count -ne 1 -or $r.Replacements[0] -ne (Join-Path $target 'a.txt')) { throw 'Overwrite preview failed' }
    $r = $method.Invoke($null,@($job,$true))
    if ($r.Problems.Count -or $r.Compared -ne 1) { throw 'Valid backup failed verification' }
    [IO.File]::WriteAllText($file,'xyz')
    $r = $method.Invoke($null,@($job,$true))
    if ($r.Problems.Count -eq 0) { throw 'Corruption not detected' }
    [IO.File]::WriteAllText($job.Manifest,$prefix+'</NaprawaPCBackup>')
    $r = $method.Invoke($null,@($job,$true))
    if ($r.Problems.Count -or $r.Compared -ne 0 -or $r.Found -ne 1) { throw 'Legacy verification failed' }
    [IO.File]::WriteAllText($job.Manifest,$prefix+$index+'</NaprawaPCBackup>')
    [IO.File]::Delete($file)
    $r = $method.Invoke($null,@($job,$true))
    if ($r.Problems.Count -eq 0) { throw 'Missing file not detected' }
    if ([IO.File]::ReadAllText((Join-Path $target 'a.txt')) -ne 'original') { throw 'Preview wrote to destination' }
    Write-Host '[PASS] FIX165 restore preview and verification'
} finally { if ([IO.Directory]::Exists($dir)) { [IO.Directory]::Delete($dir,$true) } }
