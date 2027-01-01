# Dome3D – Installer 4, Windows PowerShell 5.1
[CmdletBinding()]
param(
    [string]$NinaPath,
    [switch]$NoRestart
)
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
        throw 'N.I.N.A. läuft noch oder wurde erneut geöffnet. Kein Austausch bei laufendem Programm.'
    }
}

# Only ask a single, visible N.I.N.A. in this session to close normally.
# A cancellation or a pending dialog must never cause a forced shutdown.
function Close-NinaForInstall {
    $instances = @(Get-Process -Name NINA -ErrorAction SilentlyContinue)
    if ($instances.Count -gt 1) {
        throw 'Mehrere N.I.N.A.-Instanzen gefunden. Bitte nur die gewünschte Instanz geöffnet lassen.'
    }
    if ($instances.Count -eq 1) {
        $app = $instances[0]
        if ($app.SessionId -ne [System.Diagnostics.Process]::GetCurrentProcess().SessionId -or
            $app.MainWindowHandle -eq [IntPtr]::Zero) {
            throw 'Kein erreichbares N.I.N.A.-Hauptfenster in dieser Sitzung. Bitte N.I.N.A. selbst schließen.'
        }
        $exe = $app.Path
        if (!$exe -or !(Test-Path -LiteralPath $exe -PathType Leaf)) {
            throw 'Der Pfad der laufenden N.I.N.A.-Instanz konnte nicht ermittelt werden.'
        }
        if ($NinaPath -and (Resolve-Path -LiteralPath $NinaPath).ProviderPath -ne $exe) {
            throw 'Der angegebene Pfad passt nicht zur laufenden N.I.N.A.-Instanz.'
        }
        Write-Host "N.I.N.A. wird regulär geschlossen. Bitte mögliche Rückfragen in N.I.N.A. beantworten. ($exe)"
        if (!$app.CloseMainWindow() -or !$app.WaitForExit(120000)) {
            throw 'N.I.N.A. wurde nicht geschlossen. Die bisherige Installation bleibt erhalten.'
        }
        return $exe
    }
    if ($NoRestart) { return }
    if ($NinaPath) {
        $exe = (Resolve-Path -LiteralPath $NinaPath).ProviderPath
        if (!(Test-Path -LiteralPath $exe -PathType Leaf) -or [IO.Path]::GetFileName($exe) -ne 'NINA.exe') {
            throw 'Bitte mit -NinaPath den vollständigen Pfad zur NINA.exe angeben.'
        }
        return $exe
    }
    $locations = @($env:ProgramW6432, $env:ProgramFiles, ${env:ProgramFiles(x86)}) |
        Where-Object { $_ } | Select-Object -Unique
    $found = @(foreach ($folder in $locations) {
        foreach ($subdir in @("N.I.N.A. - Nighttime Imaging 'N' Astronomy", 'N.I.N.A.', 'NINA')) {
            $exe = Join-Path (Join-Path $folder $subdir) 'NINA.exe'
            if (Test-Path -LiteralPath $exe -PathType Leaf) { $exe }
        }
    })
    if ($found.Count -eq 1) { return $found[0] }
    Write-Warning 'Kein eindeutiger N.I.N.A.-Pfad gefunden. Bitte nach der Installation selbst starten.'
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
Write-Host 'Bitte nur außerhalb einer Aufnahme installieren. Nach bestandenen Tests wird N.I.N.A. geschlossen.' -ForegroundColor Yellow
Push-Location -LiteralPath $PSScriptRoot
$oldRollForward = $env:DOTNET_ROLL_FORWARD
try {
    & dotnet build $project --configuration Release --no-incremental
    if ($LASTEXITCODE -ne 0) { throw "Build fehlgeschlagen (Exitcode $LASTEXITCODE). Installation unverändert." }
    $env:DOTNET_ROLL_FORWARD = 'Major'
    & dotnet run --project (Join-Path $PSScriptRoot 'tools\EquipmentCheck\EquipmentCheck.csproj') --configuration Release
    if ($LASTEXITCODE -ne 0) { throw "Windows-Prüfungen fehlgeschlagen (Exitcode $LASTEXITCODE). Installation unverändert." }
} finally {
    $env:DOTNET_ROLL_FORWARD = $oldRollForward
    Pop-Location
}
Test-DomeOutput $outputDir 'Neu kompilierte DLL' $hash

# Prepare a verified, clean plugin outside N.I.N.A.'s discovery path.
$backups = Join-Path $env:LOCALAPPDATA 'Dome3D-Backups'
$stage = Join-Path $backups ('.stage-' + [Guid]::NewGuid().ToString('N'))
$backup = Join-Path $backups (Get-Date -Format 'yyyyMMdd-HHmmss-fff')
$parent = Split-Path -Parent $target
New-Item -ItemType Directory -Path $parent,$backups -Force | Out-Null
New-Item -ItemType Directory -Path $stage | Out-Null
$restart = $null
$backedUp = $false
$installed = $false
try {
    $dllHashes = @{}
    foreach ($name in @('Dome3D.dll','HelixToolkit.Wpf.dll')) {
        $source = Join-Path $outputDir $name
        $dllHashes[$name] = (Get-FileHash -LiteralPath $source -Algorithm SHA256).Hash
        Copy-Item -LiteralPath $source -Destination $stage
    }
    Copy-Item -LiteralPath (Join-Path $outputDir 'Resources') -Destination $stage -Recurse
    $docFolder = New-Item -ItemType Directory -Path (Join-Path $stage 'docs')
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'docs\Verlauf.md') -Destination $docFolder.FullName
    foreach ($name in @('LICENSE','UPSTREAM-README.md','CHANGELOG.md')) {
        Copy-Item -LiteralPath (Join-Path $PSScriptRoot $name) -Destination $stage
    }
    function Test-DomePackage([string]$Folder, [string]$StepName) {
        Test-DomeOutput $Folder $StepName $hash
        foreach ($name in $dllHashes.Keys) {
            $actual = (Get-FileHash -LiteralPath (Join-Path $Folder $name) -Algorithm SHA256).Hash
            if ($actual -ne $dllHashes[$name]) { throw "Die Datei $name weicht vom Build ab." }
        }
    }
    Test-DomePackage $stage 'Einbaufertige DLL'
    $restart = Close-NinaForInstall
    Assert-NinaClosed
    if (Test-Path -LiteralPath $target -PathType Container) {
        [IO.Directory]::Move($target, $backup)
        $backedUp = $true
        Write-Host "Sicherung  $backup"
    }
    try {
        Assert-NinaClosed
        [IO.Directory]::Move($stage, $target)
        $installed = $true
        Test-DomePackage $target 'Installierte DLL'
    } catch {
        if ($installed) {
            [IO.Directory]::Move($target, (Join-Path $backups ('failed-' + [Guid]::NewGuid().ToString('N'))))
        }
        if ($backedUp) {
            [IO.Directory]::Move($backup, $target)
            Write-Warning 'Die vorherige Plugin-Version wurde wiederhergestellt.'
        }
        throw
    }
} finally {
    if (Test-Path -LiteralPath $stage -PathType Container) {
        Remove-Item -LiteralPath $stage -Recurse -Force
    }
}
Write-Host '10 Modelle, beide Kompassgrafiken und beide DLLs erfolgreich geprüft.' -ForegroundColor Green
Write-Host "Installed Dome3D $expected" -ForegroundColor Green
if ($restart -and !$NoRestart -and !(Get-Process -Name NINA -ErrorAction SilentlyContinue)) {
    try {
        Start-Process -FilePath $restart -WorkingDirectory (Split-Path -Parent $restart) -ErrorAction Stop
        Write-Host "N.I.N.A. gestartet  $restart"
    } catch {
        Write-Warning "Dome3D ist installiert. Bitte N.I.N.A. selbst starten. $($_.Exception.Message)"
    }
}
