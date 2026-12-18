# Windows 11, WSL and ARM64 build guide

1. On Windows 11 install WSL 2 and a supported Linux distribution. Install .NET SDK 8, Go 1.22+, PowerShell 7, Node.js 22 and Azure CLI only if required.
2. From Windows PowerShell 7: `pwsh -File scripts/build.ps1 -Test -Runtime win-arm64` (for ARM64 publication; compilation can run on x64 Windows).
3. From Ubuntu WSL: `cd go && go test ./...`; for Linux ARM64 binaries: `GOOS=linux GOARCH=arm64 go build ./cmd/zenith`.
4. Native AArch64 assembly must run on ARM64 Linux/WSL or an explicitly configured cross-compiler and emulator. `bash scripts/build-arm64-wsl.sh` checks the CPU, compiles and runs a unit smoke test.
5. Intel x64: `dotnet publish dotnet/Fusion.Api/Fusion.Api.csproj -r win-x64 --self-contained false`.
6. macOS Intel/Apple Silicon: use `osx-x64`/`osx-arm64` RID. WinUI 3 is Windows-only; MAUI and HoloLens are extension targets, not compiled apps in this package.
7. Azure deployment: use `az deployment group what-if` before any apply. Provisioning needs separately approved identities, secrets, network rules and service budgets.

Never confuse cross-compilation with verified execution on an actual ARM64/HoloLens device.
