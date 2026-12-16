[CmdletBinding()]
param([ValidateSet('Debug','Release')][string]$Configuration = 'Release', [switch]$Arm64)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
Push-Location $root
try {
  dotnet --info
  dotnet restore BingMapsGalactic.sln
  dotnet build BingMapsGalactic.sln -c $Configuration --no-restore
  dotnet test BingMapsGalactic.sln -c $Configuration --no-build
  if ($Arm64) {
    dotnet publish src/Galactic.Mola.Cli/Galactic.Mola.Cli.csproj -c $Configuration -r win-arm64 --self-contained false -o artifacts/cli-win-arm64
    dotnet publish src/Galactic.Api/Galactic.Api.csproj -c $Configuration -r win-arm64 --self-contained false -o artifacts/api-win-arm64
  }
} finally { Pop-Location }
