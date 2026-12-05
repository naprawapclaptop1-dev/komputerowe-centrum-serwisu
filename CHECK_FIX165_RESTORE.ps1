param([Parameter(Mandatory=$true)][string]$ExePath)
$ErrorActionPreference = 'Stop'
# Windows PowerShell 5.1 can keep ETS wrappers inside object[] even for filesystem paths.
Add-Type -ReferencedAssemblies ([System.Management.Automation.PSObject].Assembly.Location) -TypeDefinition @'
using System;
using System.Reflection;
using System.Management.Automation;

public static class KcsRestoreReflection168
{
    private static object Unwrap(object value)
    {
        while (value is PSObject)
            value = ((PSObject)value).BaseObject;
        return value;
    }

    public static object Call(MethodInfo method, object instance, object[] arguments)
    {
        ParameterInfo[] parameters = method.GetParameters();
        if (parameters.Length != arguments.Length)
            throw new ArgumentException(method.Name + ": incorrect argument count");
        object[] values = new object[arguments.Length];
        for (int i = 0; i < values.Length; i++)
        {
            values[i] = Unwrap(arguments[i]);
            if (values[i] != null && !parameters[i].ParameterType.IsInstanceOfType(values[i]))
                throw new ArgumentException(method.Name + ": " + parameters[i].Name +
                    " expects " + parameters[i].ParameterType + ", received " + values[i].GetType());
        }
        try { return method.Invoke(Unwrap(instance), values); }
        catch (TargetInvocationException ex)
        {
            throw new InvalidOperationException(method.Name + ": " + ex.InnerException.Message, ex.InnerException);
        }
    }
}
'@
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
    $r = [KcsRestoreReflection168]::Call($method,$null,@($job,$false))
    if ($r.Skipped -ne 1 -or $r.NewFiles -ne 0) { throw 'Skip preview failed' }
    $job.Overwrite = $true
    $r = [KcsRestoreReflection168]::Call($method,$null,@($job,$false))
    if ($r.Replacements.Count -ne 1 -or $r.Replacements[0] -ne (Join-Path $target 'a.txt')) { throw 'Overwrite preview failed' }
    $r = [KcsRestoreReflection168]::Call($method,$null,@($job,$true))
    if ($r.Problems.Count -or $r.Compared -ne 1) { throw 'Valid backup failed verification' }
    [IO.File]::WriteAllText($file,'xyz')
    $r = [KcsRestoreReflection168]::Call($method,$null,@($job,$true))
    if ($r.Problems.Count -eq 0) { throw 'Corruption not detected' }
    [IO.File]::WriteAllText($job.Manifest,$prefix+'</NaprawaPCBackup>')
    $r = [KcsRestoreReflection168]::Call($method,$null,@($job,$true))
    if ($r.Problems.Count -or $r.Compared -ne 0 -or $r.Found -ne 1) { throw 'Legacy verification failed' }
    [IO.File]::WriteAllText($job.Manifest,$prefix+$index+'</NaprawaPCBackup>')
    [IO.File]::Delete($file)
    $r = [KcsRestoreReflection168]::Call($method,$null,@($job,$true))
    if ($r.Problems.Count -eq 0) { throw 'Missing file not detected' }
    if ([IO.File]::ReadAllText((Join-Path $target 'a.txt')) -ne 'original') { throw 'Preview wrote to destination' }

    [IO.File]::WriteAllText($file,'abc')
    $session=Join-Path $dir 'session.xml'
    $plan=New-Object System.Xml.XmlDocument
    $plan.LoadXml('<Restore mode="2" date="2026-01-01"><File/></Restore>')
    $root=$plan.DocumentElement
    $root.SetAttribute('manifest',$job.Manifest)
    $root.SetAttribute('manifestHash',(Get-FileHash -LiteralPath $job.Manifest -Algorithm SHA256).Hash)
    $row=$root.SelectSingleNode('File')
    $row.SetAttribute('src',$file)
    $row.SetAttribute('dst',(Join-Path $target 'a.txt'))
    $row.SetAttribute('hash',(Get-FileHash -LiteralPath $file -Algorithm SHA256).Hash)
    $plan.Save($session)
    $run=$form.GetMethod('ExecuteRestoreSession',[Reflection.BindingFlags]'Static,NonPublic')
    $r=[KcsRestoreReflection168]::Call($run,$null,@($session,$null))
    if($r.Done -ne 1 -or $r.Errors -ne 0){throw 'Restore commit failed'}
    $r=[KcsRestoreReflection168]::Call($run,$null,@($session,$null))
    if($r.Done -ne 1 -or @(Get-ChildItem $target -Filter '*.txt').Count -ne 2){throw 'Resume duplicated output'}
    if([IO.File]::ReadAllText((Join-Path $target 'a.txt')) -ne 'original'){throw 'Conflict changed original'}
    [IO.File]::Delete((Join-Path $target 'a (z kopii 2026-01-01).txt'))
    [IO.File]::WriteAllText($file,'bad')
    $row.SetAttribute('dst',(Join-Path $target 'other.txt'))
    $secondSession = $session + '.second'
    $plan.Save($secondSession)
    $r=[KcsRestoreReflection168]::Call($run,$null,@($secondSession,$null))
    if($r.Errors -ne 1 -or (Test-Path (Join-Path $target 'other.txt'))){throw 'Invalid copy was committed'}

    $blockCopy=$form.GetMethod('TransferBlocks',[Reflection.BindingFlags]'Static,NonPublic')
    $inputBytes=New-Object byte[] (9MB)
    (New-Object Random 167).NextBytes($inputBytes)
    $big=Join-Path $dir 'blocks.bin';$part=Join-Path $dir 'blocks.part'
    [IO.File]::WriteAllBytes($big,$inputBytes)
    $stream=[IO.File]::Create($part)
    try{$stream.Write($inputBytes,0,4MB);$stream.WriteByte(0)}finally{$stream.Dispose()}
    [KcsRestoreReflection168]::Call($blockCopy,$null,@($big,$part,$null))
    if((Get-FileHash $big).Hash -ne (Get-FileHash $part).Hash){throw 'Block resume failed'}
    $static217=[Reflection.BindingFlags]'Static,NonPublic'
    $source222=$form.GetMethod('Source222',$static217)
    $parse222=$form.GetMethod('Parse222',$static217)
    $images222=[KcsRestoreReflection168]::Call($parse222,$null,@('C:\Media test\install.wim',"Index : 1`r`nName : Home`r`nIndex : 6`r`nName : Pro"))
    if($images222.Count -ne 2 -or $images222[1].Index -ne 6){throw 'Image list mismatch'}
    foreach($ext222 in 'wim','esd'){
        $file222='C:\Media test\install.'+$ext222
        $arg222=[KcsRestoreReflection168]::Call($source222,$null,@($file222,6))
        if($arg222 -ne (' /Source:"'+$ext222+':'+$file222+':6" /LimitAccess')){throw 'Local source argument mismatch'}
    }
    Write-Host '[PASS] Offline source arguments and image indexes'
    $plan221=$form.GetMethod('Plan221',$static217)
    $check221=[KcsRestoreReflection168]::Call($plan221,$null,@($false))
    $repair221=[KcsRestoreReflection168]::Call($plan221,$null,@($true))
    if($check221.Count -ne 2 -or $check221[0] -notmatch '/ScanHealth' -or $check221[1] -ne '/verifyonly'){throw 'Unexpected check sequence'}
    if($repair221.Count -ne 5 -or $repair221[0] -ne $check221[0] -or $repair221[1] -notmatch '/RestoreHealth' -or $repair221[2] -ne '/scannow' -or $repair221[3] -ne $check221[0] -or $repair221[4] -ne '/verifyonly'){throw 'Unexpected repair sequence'}
    $hint221=$form.GetMethod('Hint221',$static217)
    $restart221=[KcsRestoreReflection168]::Call($hint221,$null,@(3010))
    if($restart221 -notmatch 'restart'){throw 'Missing restart advice'}
    Write-Host '[PASS] Windows check, repair sequence and restart advice'
    $pattern219=$form.GetMethod('Pattern219',$static217)
    $expected219=@(0,255,85,170,3,252,8,247)
    for($pass219=0;$pass219 -lt 8;$pass219++){
        $got219=[KcsRestoreReflection168]::Call($pattern219,$null,@(3,[int]$pass219))
        if($got219 -ne $expected219[$pass219]){throw "RAM pattern mismatch $pass219"}
    }
    Write-Host '[PASS] Eight RAM patterns'
    $advice218=$form.GetMethod('Advice218',$static217)
    foreach($row218 in @('6,1','7,1','9,1','11,2','5,2','10,3')){
        $pair218=$row218.Split(',')
        $answer218=[KcsRestoreReflection168]::Call($advice218,$null,@([int]$pair218[0],'CPU'))
        if(!$answer218.StartsWith($pair218[1])){throw "Priority mismatch $row218"}
    }
    Write-Host '[PASS] Six diagnostic priority cases'
    $drop217=$form.GetMethod('Drop217',$static217)
    $streak217=$form.GetMethod('Streak217',$static217)
    $extent217=$form.GetMethod('Extent217',$static217)
    if(-not [KcsRestoreReflection168]::Call($drop217,$null,@([double]3300,[double]90,[double]4000))){throw 'Missing clock drop'}
    if([KcsRestoreReflection168]::Call($drop217,$null,@([double]3300,[double]30,[double]4000))){throw 'False idle clock drop'}
    if([KcsRestoreReflection168]::Call($drop217,$null,@([double]3400,[double]80,[double]4000))){throw 'Clock boundary'}
    if([KcsRestoreReflection168]::Call($streak217,$null,@([double]90,90,2)) -ne 3){throw 'Alarm boundary'}
    if([KcsRestoreReflection168]::Call($streak217,$null,@([double]::NaN,90,2)) -ne 0){throw 'Missing sensor reset'}
    foreach($pct217 in 100,125,150,175,200){
        $got217=[KcsRestoreReflection168]::Call($extent217,$null,@(800,[single]($pct217/100.0)))
        if($got217 -ne (8*$pct217)){throw "Scale extent $pct217"}
    }
    Write-Host '[PASS] Clock thresholds, missing sensor and five page extent calculations.'
    $flags=[Reflection.BindingFlags]'Instance,NonPublic'
    $shell=[Runtime.Serialization.FormatterServices]::GetUninitializedObject($form)
    foreach($scale in 1.0,1.25,1.5,1.75,2.0){
        $form.GetField('layoutScaleY',$flags).SetValue($shell,[single]$scale)
        $uy=$form.GetMethod('UY',$flags)
        $cardEnd=[KcsRestoreReflection168]::Call($uy,$shell,@(140))+[KcsRestoreReflection168]::Call($uy,$shell,@(218))
        if($cardEnd -gt [KcsRestoreReflection168]::Call($uy,$shell,@(375))){throw "Overlapping panels at $scale"}
    }
    $identity=$form.GetMethod('VolumeIdentity',[Reflection.BindingFlags]'Static,NonPublic')
    $mounted=$form.GetMethod('MountedPath',[Reflection.BindingFlags]'Static,NonPublic')
    $id=[KcsRestoreReflection168]::Call($identity,$null,@([IO.Path]::GetPathRoot($big)))
    if(!$id -or [KcsRestoreReflection168]::Call($mounted,$null,@($big,$id)) -ne $big){throw 'Volume resolution failed'}
    $readSnapshot=$form.GetMethod('ReadSnapshot',[Reflection.BindingFlags]'Static,NonPublic')
    $snapshot=Join-Path $dir 'test.snapshot.xml'
    $digest=(Get-FileHash $big).Hash.ToLowerInvariant()
    [IO.File]::WriteAllText($snapshot,('<Snapshot><File name="folder/a.txt" hash="'+$digest+'" /></Snapshot>'))
    $map=[KcsRestoreReflection168]::Call($readSnapshot,$null,@($snapshot))
    if($map['folder/a.txt'] -ne $digest){throw 'Snapshot catalog mismatch'}
    [IO.File]::WriteAllText($snapshot,('<Snapshot><File name="../outside" hash="'+$digest+'" /></Snapshot>'))
    $rejected=$false
    try{$null=[KcsRestoreReflection168]::Call($readSnapshot,$null,@($snapshot))}catch{if($_.Exception.GetBaseException() -isnot [IO.InvalidDataException]){throw};$rejected=$true}
    if(!$rejected){throw 'Invalid snapshot accepted'}
    Write-Host '[PASS] FIX222 block resume and restore panel coordinates at five scales.'
    Write-Host '[PASS] FIX222 keep both, resume, verified commit'
    Write-Host '[PASS] FIX222 restore preview and verification'
} finally { if ([IO.Directory]::Exists($dir)) { [IO.Directory]::Delete($dir,$true) } }
