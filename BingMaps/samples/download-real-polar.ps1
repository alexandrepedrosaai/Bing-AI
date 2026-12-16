[CmdletBinding()]param([ValidateSet('North','South')][string]$Hemisphere='North',[ValidateSet(128,256,512)][int]$Resolution=128,[string]$OutputDirectory="$PSScriptRoot/data")
$ErrorActionPreference='Stop'; New-Item -ItemType Directory -Force -Path $OutputDirectory|Out-Null
# PDS directory naming is intentionally centralized so it can be updated without changing tests.
$root='https://pds-geosciences.wustl.edu/mgs/mgs-m-mola-5-megdr-l3-v1/mgsl_300x/polar/'
$h=if($Hemisphere-eq'North'){'n'}else{'s'}; $stem="megt_${h}_${Resolution}_1"
$files=@("$stem.img","$stem.lbl","$stem.hdr")
$manifest=@()
foreach($name in $files){$uri=$root+$name;$out=Join-Path $OutputDirectory $name;Write-Host "Downloading $uri";Invoke-WebRequest -Uri $uri -OutFile $out;if((Get-Item $out).Length-lt 64){throw "Downloaded file is unexpectedly small: $out"};$head=[IO.File]::ReadAllBytes($out)[0..([Math]::Min(15,(Get-Item $out).Length-1))];if([Text.Encoding]::ASCII.GetString($head)-match '<html'){throw "Server returned HTML, not MOLA data: $uri"};$hash=(Get-FileHash $out -Algorithm SHA256).Hash;$manifest+=[pscustomobject]@{File=$name;Sha256=$hash;Bytes=(Get-Item $out).Length;Source=$uri}}
$manifest|ConvertTo-Json|Set-Content (Join-Path $OutputDirectory 'sha256-manifest.json') -Encoding utf8
$manifest|Format-Table -AutoSize
