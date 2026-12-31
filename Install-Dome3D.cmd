@echo off
setlocal
title Dome3D 1.0.0.0 - Installation
"%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe" -NoLogo -NoProfile -ExecutionPolicy Bypass -File "%~dp0Install-Dome3D.ps1"
set "result=%ERRORLEVEL%"
echo.
if not "%result%"=="0" echo Installation abgebrochen. Bitte die Fehlermeldung oben beachten.
pause
exit /b %result%
