$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
dotnet build Dome3D/Dome3D.csproj -c Release --no-incremental
if ($LASTEXITCODE) {throw 'Build failed'}
dotnet run --project tools/EquipmentCheck/EquipmentCheck.csproj -c Release
if ($LASTEXITCODE) {throw 'WPF checks failed'}
$out=Join-Path $PSScriptRoot 'Dome3D/bin/Release/net8.0-windows'
if ([Reflection.AssemblyName]::GetAssemblyName("$out/Dome3D.dll").Version.ToString() -ne '1.0.0.0'){throw 'Version mismatch'}
$stage=New-Item -ItemType Directory -Path (Join-Path $env:TEMP ([guid]::NewGuid().ToString()))
Copy-Item "$out/Dome3D.dll","$out/HelixToolkit.Wpf.dll","$out/Resources","LICENSE","UPSTREAM-README.md" -Destination $stage.FullName -Recurse
if (@(Get-ChildItem "$stage/Resources/*.obj").Count -ne 10){throw 'Missing models'}
foreach ($f in 'CompassN.png','CompassS.png'){if (!(Test-Path "$stage/Resources/$f")){throw $f}}
$nuget=if ($env:NUGET_PACKAGES){$env:NUGET_PACKAGES}else{"$HOME/.nuget/packages"}
Add-Type -AssemblyName System.IO.Compression.FileSystem
$pkg=[IO.Compression.ZipFile]::OpenRead("$nuget/helixtoolkit.wpf/2.24.0/helixtoolkit.wpf.2.24.0.nupkg")
try {
 $license=$pkg.Entries | Where-Object {$_.Name -match '^licen[cs]e(\..*)?$'} | Select-Object -First 1
 if ($license){[IO.Compression.ZipFileExtensions]::ExtractToFile($license,"$stage/HelixToolkit-LICENSE.txt")}
 else {
  $lic=Invoke-RestMethod "https://api.github.com/repos/helix-toolkit/helix-toolkit/license?ref=v2.24.0"
  if (!$lic.content){throw "Missing Helix license"}
  [IO.File]::WriteAllBytes("$stage/HelixToolkit-LICENSE.txt",[Convert]::FromBase64String($lic.content))
 }
} finally {$pkg.Dispose()}
$zip="$PSScriptRoot/Dome3D-1.0.0.0.zip"
if(Test-Path $zip){throw 'Use a fresh build directory'}
[IO.Compression.ZipFile]::CreateFromDirectory($stage.FullName,$zip)
$hash=(Get-FileHash $zip -Algorithm SHA256).Hash
$json=(Get-Content manifest.template.json -Raw -Encoding UTF8).Replace('__SHA256__',$hash)
if (($json|ConvertFrom-Json).Installer.Checksum -ne $hash){throw 'Checksum mismatch'}
[IO.File]::WriteAllText("$PSScriptRoot/manifest.json",$json)
