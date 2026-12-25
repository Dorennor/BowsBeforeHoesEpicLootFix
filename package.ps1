# Builds the plugin and packs the release archive into dist\ (game-root layout: BepInEx\plugins + BepInEx\config),
# ready for Vortex or for extracting into the Valheim folder.
# Usage: .\package.ps1 [-GameDir "<Valheim folder with BepInEx>"]   (default: VALHEIM_DIR, else Steam's default path)
param([string]$GameDir = $env:VALHEIM_DIR)

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression, System.IO.Compression.FileSystem

$root = $PSScriptRoot
$name = 'BowsBeforeHoesEpicLootFix'
$version = ([xml](Get-Content "$root\$name.csproj")).Project.PropertyGroup[0].Version
$dist = Join-Path $root 'dist'
$archive = Join-Path $dist "$name-$version.zip"

$buildArgs = @("$root\$name.csproj", '-c', 'Release', '--no-incremental', '-p:EnforceCodeStyleInBuild=true')
if ($GameDir) { $buildArgs += "-p:GameDir=$GameDir" }
dotnet build @buildArgs
if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }

# Zip entries use forward slashes; Compress-Archive in Windows PowerShell writes backslashes, which some tools reject.
$files = [ordered]@{
    "BepInEx/plugins/$name/$name.dll" = "$root\bin\Release\$name.dll"
    "BepInEx/plugins/$name/README.md" = "$root\README.md"
    "BepInEx/plugins/$name/LICENSE"   = "$root\LICENSE"
    "BepInEx/config/dorennor.bowsbeforehoesepiclootfix.cfg" = "$root\package\BepInEx\config\dorennor.bowsbeforehoesepiclootfix.cfg"
}

New-Item -ItemType Directory -Force $dist | Out-Null
Remove-Item $archive -ErrorAction SilentlyContinue
$zip = [System.IO.Compression.ZipFile]::Open($archive, 'Create')
try {
    foreach ($entry in $files.GetEnumerator()) {
        [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $entry.Value, $entry.Key, 'Optimal') | Out-Null
    }
}
finally {
    $zip.Dispose()
}

Write-Host "Packed $archive"
