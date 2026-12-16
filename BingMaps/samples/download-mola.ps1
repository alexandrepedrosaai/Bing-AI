[CmdletBinding()]
param(
  [Parameter(Mandatory)][ValidatePattern('^https://')][uri]$Uri,
  [Parameter(Mandatory)][string]$OutputPath,
  [string]$ExpectedSha256
)
$ErrorActionPreference = 'Stop'
New-Item -ItemType Directory -Force -Path (Split-Path -Parent $OutputPath) | Out-Null
Invoke-WebRequest -Uri $Uri -OutFile $OutputPath -UseBasicParsing
if ($ExpectedSha256) {
  $actual = (Get-FileHash -Algorithm SHA256 $OutputPath).Hash
  if ($actual -ne $ExpectedSha256) { Remove-Item $OutputPath -Force; throw "SHA-256 mismatch. Expected $ExpectedSha256, got $actual." }
}
Get-Item $OutputPath
