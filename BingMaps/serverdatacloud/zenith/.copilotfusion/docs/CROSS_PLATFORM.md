# Cross-platform prerequisites

**Windows 11 x64 or ARM64:** install Visual Studio 2022 with .NET desktop and ASP.NET workloads (WinUI/MAUI toolchains only if building future hosts), .NET SDK 8, Go 1.22+, Node LTS, Git, PowerShell 7, and WSL2 + Ubuntu. Run `./scripts/build-windows.ps1 -Runtime win-arm64` from PowerShell. This cross-publishes framework-dependent .NET and Go Windows ARM64 assets; running them requires a compatible ARM64 device and runtime.

**WSL Ubuntu / native Linux:** install Go, .NET 8 SDK, Node.js and build-essential. `cd go && go test ./...`; `cd ../dotnet && dotnet test Zenith.Tests/Zenith.Tests.csproj`. GNU ARM64 assembly self-test runs on native aarch64 Linux or QEMU with a cross toolchain; it does not assemble as Windows `.asm`.

**macOS Apple Silicon or Intel:** install Go, .NET 8 SDK, Node and the matching Xcode command-line tools. The managed and Go tests run in CI; Windows-specific UI hosts require Windows.

**CI caveat:** The Windows ARM64 job is a cross-publish from x64. A separate native Windows ARM64 or HoloLens device test runner is needed to claim native behavior.
