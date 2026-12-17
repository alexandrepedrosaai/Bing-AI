$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
dotnet test (Join-Path $root 'tests/Fusion.Contracts.Tests/Fusion.Contracts.Tests.csproj') -c Release
if ($LASTEXITCODE -ne 0) { throw 'Contract tests failed.' }
