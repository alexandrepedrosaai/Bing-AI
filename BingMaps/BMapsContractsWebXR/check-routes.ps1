$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$data = Get-Content (Join-Path $root 'webxr/scenarios/routes.json') -Raw | ConvertFrom-Json
if (-not $data.routes -or $data.routes.Count -lt 3) { throw 'Expected at least three mock routes.' }
foreach ($route in $data.routes) {
  if ([string]::IsNullOrWhiteSpace($route.id) -or $route.points.Count -lt 2) { throw "Invalid route: $($route.id)" }
}
Write-Host "Validated $($data.routes.Count) mock routes."
