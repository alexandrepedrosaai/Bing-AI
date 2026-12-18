param([Parameter(Mandatory)][string]$ResourceGroup,[string]$Location='eastus')
$ErrorActionPreference='Stop'
if(-not (Get-Command az -ErrorAction SilentlyContinue)){throw 'Azure CLI required'}
az account show | Out-Null
az deployment group what-if --resource-group $ResourceGroup --template-file "$PSScriptRoot/../infra/app.bicep" --parameters location=$Location
if($LASTEXITCODE -ne 0){throw 'Azure what-if failed'}
