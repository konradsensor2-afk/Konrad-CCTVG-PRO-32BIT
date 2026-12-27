@echo off
cd /d "%~dp0"
powershell.exe -NoProfile -File "%~dp0build-windows.ps1"
if errorlevel 1 (echo BUILD FAILED) else (echo BUILD COMPLETED)
pause
