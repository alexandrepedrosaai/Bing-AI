param([switch]$Test,[string]$Runtime="")
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot -Parent
Push-Location "$root/go"
try {go test ./...; if($LASTEXITCODE -ne 0){throw 'Go tests failed'}}finally{Pop-Location}
$project="$root/dotnet/Fusion.Api/Fusion.Api.csproj"
dotnet build $project -c Release; if($LASTEXITCODE -ne 0){throw 'API build failed'}
if($Test){dotnet test "$root/dotnet/Fusion.Tests/Fusion.Tests.csproj" -c Release;if($LASTEXITCODE -ne 0){throw 'Tests failed'}}
if($Runtime){dotnet publish $project -c Release -r $Runtime --self-contained false;if($LASTEXITCODE -ne 0){throw 'Publish failed'}}
