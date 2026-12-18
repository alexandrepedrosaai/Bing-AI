param([string]$ApiUrl='http://localhost:5000')
$ErrorActionPreference='Stop'
Write-Host 'Zenith Mixed Reality PC companion (not a Mixed Reality Link SDK plugin)'
Write-Host "Start API separately, then open the health endpoint: $ApiUrl/health"
Start-Process "$ApiUrl/health"
Write-Host 'Use the supported Mixed Reality Link desktop experience to view this PC window.'
