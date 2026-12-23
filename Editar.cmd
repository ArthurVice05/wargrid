@echo off
setlocal
cd /d "%~dp0"
set "TEMP=D:\WargridDev\Temp"
set "TMP=%TEMP%"
set "UPM_CACHE_ROOT=D:\WargridDev\UPM"
if exist "D:\WargridDev\UnityEditor\Editor\Unity.exe" (
  start "" "D:\WargridDev\UnityEditor\Editor\Unity.exe" -projectPath "%CD%\Unity"
) else (
  unity open "%CD%\Unity"
)