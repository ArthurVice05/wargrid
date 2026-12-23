param([ValidateSet("Configure","Windows","Android")]$Mode="Configure", $Editor="D:/WargridDev/UnityEditor/Editor/Unity.exe")
$ErrorActionPreference="Stop"
$root=(Resolve-Path "$PSScriptRoot/../Unity").Path
$env:TEMP=$env:TMP="D:/WargridDev/Temp"
$env:UPM_CACHE_ROOT="D:/WargridDev/UPM"
$env:WARGRID_BUILD="D:/WargridDev/BuildUnity"
$env:GRADLE_USER_HOME="D:/WargridDev/Gradle"
$env:ANDROID_USER_HOME="D:/WargridDev/AndroidUser"
$env:JAVA_TOOL_OPTIONS="-Djava.io.tmpdir=D:/WargridDev/Temp"
New-Item -Force -ItemType Directory $env:GRADLE_USER_HOME,$env:ANDROID_USER_HOME | Out-Null
New-Item -Force -ItemType Directory $env:WARGRID_BUILD,$env:TEMP | Out-Null
$target=if($Mode -eq "Android"){"Android"}else{"Win64"}
$log="$env:WARGRID_BUILD/$Mode.log"
$p=Start-Process -FilePath $Editor -WindowStyle Hidden -PassThru -Wait -ArgumentList "-batchmode -nographics -quit -projectPath `"$root`" -buildTarget $target -executeMethod WargridBuild.$Mode -logFile `"$log`""
if($p.ExitCode -ne 0){Get-Content $log -Tail 35; throw "Falha em $Mode"}
Select-String -Path $log -Pattern 'PASS |WARGRID TESTS|Build completed|Build Finished'
