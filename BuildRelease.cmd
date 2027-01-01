@echo off
setlocal
title Dome3D - ZIP und Manifest lokal erstellen
pushd "%~dp0" || exit /b 1
set "DOTNET_ROLL_FORWARD=Major"
echo Erstellt das Plugin-Paket und die manifest.json. Keine Installation oder Veroeffentlichung.
"%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe" -NoLogo -NoProfile -ExecutionPolicy Bypass -File "%~dp0BuildRelease.ps1"
set "result=%ERRORLEVEL%"
if "%result%"=="0" echo Paket und Manifest liegen im Ordner artifacts.
if not "%result%"=="0" echo Erstellung fehlgeschlagen. Bitte die Meldung oben beachten.
popd
pause
exit /b %result%
