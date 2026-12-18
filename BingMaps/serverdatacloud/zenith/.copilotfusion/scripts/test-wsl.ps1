$ErrorActionPreference='Stop'
$root=(Resolve-Path (Join-Path $PSScriptRoot '..')).Path
wsl.exe --status
if($LASTEXITCODE -ne 0){throw 'WSL is not ready. Use wsl --install and reboot.'}
$linuxPath=(wsl.exe wslpath -a (($root -replace '\\','/')) 2>$null).Trim()
if(-not $linuxPath){Write-Warning 'Use WSL shell to cd into /mnt/c/... and run go test ./...';exit 1}
wsl.exe --cd "$linuxPath/go" -- go test ./...
if($LASTEXITCODE -ne 0){throw 'WSL Go tests failed'}
