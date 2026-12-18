param([ValidateSet('win-arm64','win-x64','linux-arm64','linux-x64','osx-arm64','osx-x64')][string]$Rid='win-arm64')
$ErrorActionPreference='Stop'
dotnet restore ./src/Fusion.Contracts/Fusion.Contracts.csproj
dotnet build ./src/Fusion.Contracts/Fusion.Contracts.csproj -c Release
dotnet test ./tests/Fusion.Contracts.Tests/Fusion.Contracts.Tests.csproj -c Release
dotnet publish ./src/Fusion.Contracts/Fusion.Contracts.csproj -c Release -r $Rid --self-contained false
