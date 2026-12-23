@echo off
setlocal
cd /d "%~dp0"
if exist "D:\WargridDev\BuildUnity\Windows\Wargrid.exe" (
  start "" "D:\WargridDev\BuildUnity\Windows\Wargrid.exe"
) else (
  call Editar.cmd
)