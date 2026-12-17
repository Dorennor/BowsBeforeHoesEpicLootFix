# Builds the plugin and packs a Vortex archive (game-root layout: BepInEx\plugins + BepInEx\config) into D:\Downloads.
$ErrorActionPreference = 'Stop'

$root = $PSScriptRoot
$version = ([xml](Get-Content "$root\BowsBeforeHoesEpicLootFix.csproj")).Project.PropertyGroup[0].Version
$stage = Join-Path $root 'obj\package'
$archive = "D:\Downloads\BowsBeforeHoesEpicLootFix-$version.zip"

dotnet build "$root\BowsBeforeHoesEpicLootFix.csproj" -c Release --no-incremental -p:EnforceCodeStyleInBuild=true
if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }

Remove-Item $stage -Recurse -Force -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force "$stage\BepInEx\plugins\BowsBeforeHoesEpicLootFix" | Out-Null
Copy-Item "$root\bin\Release\BowsBeforeHoesEpicLootFix.dll" "$stage\BepInEx\plugins\BowsBeforeHoesEpicLootFix\"
Copy-Item "$root\README.md" "$stage\BepInEx\plugins\BowsBeforeHoesEpicLootFix\"
Copy-Item "$root\package\BepInEx" $stage -Recurse -Force

Remove-Item $archive -ErrorAction SilentlyContinue
Compress-Archive -Path "$stage\BepInEx" -DestinationPath $archive
Write-Host "Packed $archive"
