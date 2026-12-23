param($Engine="D:/WargridDev/engine/Godot_v4.8-stable_win64.exe")
$ErrorActionPreference="Stop"
$game=(Resolve-Path "$PSScriptRoot/../game").Path
$jobs=@()
foreach($test in "core","input","duel"){
 $log=Join-Path ([IO.Path]::GetTempPath()) ("wargrid-"+[guid]::NewGuid()+".log")
 $mode=if($test -eq 'duel'){'-- --test'}else{"-s test_$test.gd"}
 $p=Start-Process -FilePath $Engine -WindowStyle Hidden -ArgumentList "--headless --path `"$game`" --log-file `"$log`" --quit-after 90 $mode" -PassThru
 $jobs+=@{process=$p;path=$log;test=$test}
}
foreach($job in $jobs){
 if(!$job.process.WaitForExit(120000)){throw "timeout"}
 $result=Get-Content $job.path -Raw
 Write-Output $result
 if($job.process.ExitCode -ne 0 -or $result -match 'ERROR' -or $result -notmatch "PASS $($job.test)"){throw "FAIL $($job.test)"}
}