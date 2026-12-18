param([ValidateSet('win-x64','win-arm64','linux-x64','linux-arm64','osx-x64','osx-arm64')][string]$Runtime='win-arm64')
$ErrorActionPreference='Stop'
Push-Location (Join-Path $PSScriptRoot '..')
try {
 if(-not (Get-Command dotnet -ErrorAction SilentlyContinue)){throw 'Install .NET SDK 8 first.'}
 dotnet test dotnet/Zenith.Tests/Zenith.Tests.csproj -c Release
 if($LASTEXITCODE -ne 0){throw 'Tests failed'}
 dotnet publish dotnet/Zenith.Api/Zenith.Api.csproj -c Release -r $Runtime --self-contained false -o (Join-Path 'artifacts' $Runtime)
 if($LASTEXITCODE -ne 0){throw 'Publish failed'}
 if(Get-Command go -ErrorAction SilentlyContinue){Push-Location go;try{go test ./...;if($LASTEXITCODE -ne 0){throw 'Go tests failed'}; $env:GOARCH=if($Runtime.EndsWith('arm64')){'arm64'}else{'amd64'}; $env:GOOS=if($Runtime.StartsWith('win')){'windows'}elseif($Runtime.StartsWith('linux')){'linux'}else{'darwin'};go build -o ../artifacts/zenith-go-$Runtime ./cmd/zenith;if($LASTEXITCODE -ne 0){throw 'Go build failed'}}finally{Pop-Location}}}
} finally {Pop-Location}
