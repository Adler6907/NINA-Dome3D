@echo off
setlocal
title Dome3D - Windows Test
pushd "%~dp0" || exit /b 1
echo Test ohne Installation. Es wird kein Geraet verbunden.
where dotnet >nul 2>nul
if errorlevel 1 (
  echo Bitte das .NET 8 SDK fuer Windows installieren.
  goto failed
)
"%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe" -NoLogo -NoProfile -Command "try { $null = [scriptblock]::Create([IO.File]::ReadAllText((Join-Path $PWD 'Install-Dome3D.ps1'))) } catch { Write-Error $_; exit 1 }"
if errorlevel 1 goto failed
dotnet build "Dome3D\Dome3D.csproj" --configuration Release --no-incremental
if errorlevel 1 goto failed
set "DOTNET_ROLL_FORWARD=Major"
dotnet run --project "tools\EquipmentCheck\EquipmentCheck.csproj" --configuration Release
if errorlevel 1 goto failed
echo Alle Windows-Pruefungen bestanden. N.I.N.A. blieb unveraendert.
popd
pause
exit /b 0
:failed
echo Test fehlgeschlagen. Es wurde nichts installiert.
popd
pause
exit /b 1
