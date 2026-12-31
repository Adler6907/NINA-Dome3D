# Dome3D – Installer 3, Windows PowerShell 5.1
$ErrorActionPreference = 'Stop'
$v = (Get-Content -LiteralPath (Join-Path $PSScriptRoot 'manifest.template.json') -Raw -Encoding UTF8 | ConvertFrom-Json).Version
$expected = [version]::new($v.Major,$v.Minor,$v.Patch,$v.Build).ToString()
$projectDir = Join-Path $PSScriptRoot 'Dome3D'
$project = Join-Path $projectDir 'Dome3D.csproj'
$info = Join-Path $projectDir 'Properties\AssemblyInfo.cs'
$outputDir = Join-Path $projectDir 'bin\Release\net8.0-windows'
$target = Join-Path $env:LOCALAPPDATA 'NINA\Plugins\3.0.0\Dome3D'
$resources = @(
    'Default.obj','Reflector.obj','Refractor.obj','SchmidtCassegrain.obj',
    'RitcheyChretien.obj','RitcheyChretienTruss.obj','Pier.obj','MountBase.obj',
    'Polar.obj','Drive.obj','CompassN.png','CompassS.png'
)

function Assert-NinaClosed {
    if (Get-Process -Name NINA -ErrorAction SilentlyContinue) {
        throw 'Bitte N.I.N.A. vollständig schließen und die Installation erneut starten.'
    }
}

function Get-DomeAssemblyVersion([string]$Path) {
    if (!(Test-Path -LiteralPath $Path -PathType Leaf)) { throw "DLL fehlt in $Path" }
    return [System.Reflection.AssemblyName]::GetAssemblyName($Path).Version.ToString()
}

function Test-DomeOutput([string]$Folder, [string]$StepName, [hashtable]$SourceHashes) {
    $path = Join-Path $Folder 'Dome3D.dll'
    $actual = Get-DomeAssemblyVersion $path
    Write-Host "$StepName  $actual  ($path)"
    if ($actual -ne $expected) {
        throw "Erwartet wurde $expected, gefunden wurde $actual in $path. Bitte das vollständige ZIP in einen neuen Ordner entpacken."
    }
    foreach ($name in $resources) {
        $resourcePath = Join-Path (Join-Path $Folder 'Resources') $name
        if ((Get-FileHash -LiteralPath $resourcePath -Algorithm SHA256).Hash -ne $SourceHashes[$name]) {
            throw "Die Datei weicht vom Quellordner ab. Bitte prüfe $resourcePath."
        }
    }
}

Assert-NinaClosed
if (!(Test-Path -LiteralPath $project -PathType Leaf)) {
    throw "Projekt fehlt in $project. Bitte das gesamte ZIP entpacken."
}
$sourceText = Get-Content -LiteralPath $info -Raw -Encoding UTF8
foreach ($attribute in @('AssemblyVersion', 'AssemblyFileVersion')) {
    $pattern = '(?m)^\s*\[assembly:\s*' + $attribute + '\s*\(\s*"([^"]+)"\s*\)\s*\]'
    $match = [regex]::Match($sourceText, $pattern)
    if (!$match.Success) { throw "$attribute fehlt in $info" }
    $value = $match.Groups[1].Value
    Write-Host "$attribute  $value  ($info)"
    if ($value -ne $expected) {
        throw "Quellstand $value gefunden, erwartet wird $expected. Bitte das ZIP in einen neuen Ordner entpacken."
    }
}
$hash = @{}
foreach ($name in $resources) {
    $sourcePath = Join-Path (Join-Path $projectDir 'Resources') $name
    if ($name.EndsWith('.obj') -and (Get-Content -LiteralPath $sourcePath -TotalCount 1) -ne '# Original Dome3D geometry | GPL-3.0 | mm') {
        throw "Unpassendes Modell in $sourcePath. Bitte das vollständige ZIP frisch entpacken."
    }
    $hash[$name] = (Get-FileHash -LiteralPath $sourcePath -Algorithm SHA256).Hash
}
$buildDll = Join-Path $outputDir 'Dome3D.dll'
if (Test-Path -LiteralPath $buildDll -PathType Leaf) {
    try { Write-Host "Vorherige Build-DLL  $(Get-DomeAssemblyVersion $buildDll)" }
    catch { Write-Warning 'Vorherige Build-DLL nicht lesbar. Sie wird neu erstellt.' }
}
Write-Host "Vollständiger Release-Build für Dome3D $expected"
Push-Location -LiteralPath $PSScriptRoot
try {
    & dotnet build $project --configuration Release --no-incremental
    if ($LASTEXITCODE -ne 0) { throw "Build fehlgeschlagen (Exitcode $LASTEXITCODE). Installation unverändert." }
} finally {
    Pop-Location
}
Test-DomeOutput $outputDir 'Neu kompilierte DLL' $hash
Assert-NinaClosed
if (Test-Path -LiteralPath $target -PathType Container) {
    $backup = Join-Path $env:LOCALAPPDATA ('Dome3D-Backups\' + (Get-Date -Format 'yyyyMMdd-HHmmss-fff'))
    New-Item -ItemType Directory -Path $backup -Force | Out-Null
    Get-ChildItem -LiteralPath $target -Force | ForEach-Object {
        Copy-Item -LiteralPath $_.FullName -Destination $backup -Recurse -Force
    }
    Write-Host "Sicherung  $backup"
}
Assert-NinaClosed
New-Item -ItemType Directory -Path $target -Force | Out-Null
Get-ChildItem -LiteralPath $outputDir -Force | ForEach-Object {
    Copy-Item -LiteralPath $_.FullName -Destination $target -Recurse -Force
}
Test-DomeOutput $target 'Installierte DLL' $hash
$installedHash = (Get-FileHash -LiteralPath (Join-Path $target 'Dome3D.dll') -Algorithm SHA256).Hash
$buildHash = (Get-FileHash -LiteralPath $buildDll -Algorithm SHA256).Hash
if ($installedHash -ne $buildHash) {
    throw 'Die installierte DLL weicht vom Build ab. Bitte die Sicherung prüfen.'
}
Write-Host '10 Modelle, beide Kompassgrafiken und DLL erfolgreich geprüft.' -ForegroundColor Green
Write-Host "Installed Dome3D $expected" -ForegroundColor Green
