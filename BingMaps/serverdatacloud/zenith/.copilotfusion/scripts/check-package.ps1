$ErrorActionPreference='Stop'
$root = Resolve-Path (Join-Path $PSScriptRoot '..')
$required=@('go/go.mod','go/internal/mola/label.go','dotnet/Zenith.Api/Program.cs','web/src/main.ts','native/arm64/dot_product.S','docs/SECURITY.md')
foreach($item in $required){if(-not (Test-Path (Join-Path $root $item))){throw "Missing: $item"}}
Write-Host 'Package layout OK'
