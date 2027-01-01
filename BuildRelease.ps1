#requires -Version 5.1
[CmdletBinding()]
param()
$ErrorActionPreference = 'Stop'
Push-Location -LiteralPath $PSScriptRoot
$stage = $null
try {
    $template = Get-Content -LiteralPath 'manifest.template.json' -Raw -Encoding UTF8
    $manifest = $template | ConvertFrom-Json
    $v = $manifest.Version
    $version = [version]::new($v.Major,$v.Minor,$v.Patch,$v.Build).ToString()
    $asset = "Dome3D-$version.zip"
    $base = 'https://github.com/Adler6907/NINA-Dome3D'
    $expectedURL = "$base/releases/download/v$version/$asset"
    if ($manifest.Installer.URL -cne $expectedURL -or $manifest.Repository -cne $base -or
        $manifest.Identifier -ne 'dce7efdb-0ece-4abf-8021-975a3c14a36c' -or
        $manifest.Installer.Type -cne 'ARCHIVE' -or $manifest.Installer.ChecksumType -cne 'SHA256' -or
        $manifest.Installer.Checksum -cne '__SHA256__') { throw 'Inconsistent manifest.template.json' }
    $src = Get-Content -LiteralPath 'Dome3D/Properties/AssemblyInfo.cs' -Raw -Encoding UTF8
    foreach ($attribute in 'AssemblyVersion','AssemblyFileVersion') {
        if (!$src.Contains($attribute + '("' + $version + '")')) { throw "Check $attribute for $version" }
    }
    $artwork = 'https://raw.githubusercontent.com/Adler6907/NINA-Dome3D/main/'
    if ($manifest.Descriptions.FeaturedImageURL -cne ($artwork + 'Dome3D/Resources/Dome3D_Logo.png')) {
        throw 'The plugin logo must be available before publishing the version tag.'
    }
    foreach ($field in 'FeaturedImageURL','ScreenshotURL','AltScreenshotURL') {
        $url = $manifest.Descriptions.$field
        $prefix = "https://raw.githubusercontent.com/Adler6907/NINA-Dome3D/v$version/"
        if ($url.StartsWith($artwork)) { $prefix = $artwork }
        if (!$url.StartsWith($prefix) -or !$src.Contains($url) -or
            !(Test-Path -LiteralPath ($url.Substring($prefix.Length)) -PathType Leaf)) { throw "Check $field" }
    }
    $dest = Join-Path $PSScriptRoot 'artifacts'
    $zip = Join-Path $dest $asset
    $json = Join-Path $dest 'manifest.json'
    if ((Test-Path -LiteralPath $zip) -or (Test-Path -LiteralPath $json)) {
        throw 'Move the previous artifacts folder before starting a new build.'
    }
    dotnet build Dome3D/Dome3D.csproj --configuration Release --no-incremental
    if ($LASTEXITCODE) {throw 'Build failed'}
    dotnet run --project tools/EquipmentCheck/EquipmentCheck.csproj -c Release
    if ($LASTEXITCODE) {throw 'WPF checks failed'}
    $out = Join-Path $PSScriptRoot 'Dome3D/bin/Release/net8.0-windows'
    if ([Reflection.AssemblyName]::GetAssemblyName("$out/Dome3D.dll").Version.ToString() -ne $version) {throw 'Unexpected DLL version'}
    $stage = (New-Item -ItemType Directory -Path (Join-Path ([IO.Path]::GetTempPath()) ([guid]::NewGuid().ToString()))).FullName
    Copy-Item -LiteralPath "$out/Dome3D.dll","$out/HelixToolkit.Wpf.dll","$out/Resources","LICENSE","UPSTREAM-README.md" -Destination $stage -Recurse
    Copy-Item -LiteralPath 'CHANGELOG.md' -Destination $stage
    $docFolder = New-Item -ItemType Directory -Path (Join-Path $stage 'docs')
    Copy-Item -LiteralPath 'docs/Verlauf.md' -Destination $docFolder.FullName
    if (@(Get-ChildItem "$stage/Resources/*.obj").Count -ne 10) {throw 'Missing models'}
    foreach ($f in 'CompassN.png','CompassS.png') {if (!(Test-Path "$stage/Resources/$f")) {throw $f}}
    $nuget = if ($env:NUGET_PACKAGES) { $env:NUGET_PACKAGES } else { "$HOME/.nuget/packages" }
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $pkg = [IO.Compression.ZipFile]::OpenRead("$nuget/helixtoolkit.wpf/2.24.0/helixtoolkit.wpf.2.24.0.nupkg")
    try {
        $license = $pkg.Entries | Where-Object { $_.Name -match '^licen[cs]e(\..*)?$' } | Select-Object -First 1
        if ($license) {
            [IO.Compression.ZipFileExtensions]::ExtractToFile($license,"$stage/HelixToolkit-LICENSE.txt")
        } else {
            $lic = Invoke-RestMethod 'https://api.github.com/repos/helix-toolkit/helix-toolkit/license?ref=v2.24.0'
            if (!$lic.content) {throw 'Missing Helix license'}
            [IO.File]::WriteAllBytes("$stage/HelixToolkit-LICENSE.txt",[Convert]::FromBase64String($lic.content))
        }
    } finally { $pkg.Dispose() }
    [IO.Directory]::CreateDirectory($dest) | Out-Null
    [IO.Compression.ZipFile]::CreateFromDirectory($stage,$zip)
    $hash = (Get-FileHash -LiteralPath $zip -Algorithm SHA256).Hash
    $data = $template.Replace('__SHA256__',$hash)
    if (($data | ConvertFrom-Json).Installer.Checksum -cne $hash) {throw 'Checksum mismatch'}
    [IO.File]::WriteAllText($json,$data,[Text.UTF8Encoding]::new($false))
    Write-Host "Dome3D $version | SHA256 $hash"
    Write-Host "Package $zip"
    Write-Host "Manifest $json"
} finally {
    if ($stage) { Remove-Item -LiteralPath $stage -Recurse -Force -ErrorAction SilentlyContinue }
    Pop-Location
}
