param($Engine="D:/WargridDev/engine/Godot_v4.8-stable_win64.exe")
$ErrorActionPreference="Stop"
$game=(Resolve-Path "$PSScriptRoot/../game").Path
$folder=Join-Path ([IO.Path]::GetTempPath()) ("duel-"+[guid]::NewGuid())
New-Item -ItemType Directory $folder | Out-Null
$port=Get-Random -Minimum 30000 -Maximum 49000
function Start-DuelProcess($role,$name){
 Start-Process -FilePath $Engine -WindowStyle Hidden -ArgumentList "--headless --path `"$game`" --log-file `"$folder/$name.log`" --quit-after 2400 -- --$role --port=$port --harness" -PassThru
}
Write-Output $folder
$s=Start-DuelProcess server server
for($i=0;$i -lt 90;$i++){
 if((Test-Path "$folder/server.log") -and (Select-String -Path "$folder/server.log" -Pattern "READY server")){break}
 Start-Sleep 1
}
$a=Start-DuelProcess client a
$b=Start-DuelProcess client b
foreach($proc in @($a,$b,$s)){if(!$proc.WaitForExit(120000)){throw "timeout"}}
foreach($file in "server","a","b"){
 $log=Get-Content "$folder/$file.log" -Raw
 Write-Output $log
 if($log -match "ERROR" -or $log -notmatch "PASS (match|result)"){throw "FAIL $file"}
}