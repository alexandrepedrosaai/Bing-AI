$ErrorActionPreference='Stop'
$required=@('contracts/openapi.yaml','webxr/index.html','webxr/demo.js','arm64/atomic_add.S','ci/build-test.yml')
foreach($f in $required){if(-not(Test-Path $f)){throw "Missing $f"}}
if((Get-Content contracts/openapi.yaml -Raw)-notmatch 'search,maps,navigation,digital-twin,learning-broker,planner'){throw 'Agent enum incomplete'}
Write-Host 'Package validation passed.'
