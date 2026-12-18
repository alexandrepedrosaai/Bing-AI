# Cross-platform setup prerequisites

This repository separates portable contracts from platform-specific UI and XR hosts.

## Common
- Git and a current .NET SDK compatible with the target project.
- PowerShell 7 for the repository validation scripts.
- Node.js is optional for serving the static WebXR demo; any local static HTTP server may be used.

## Windows x64 and Windows ARM64
- Windows 10 version 1809 or later for the supported .NET MAUI Windows target; Windows 11 is recommended for ARM64 development.
- Visual Studio 2022 17.12 or later, or Visual Studio 2026, with the .NET Multi-platform App UI development workload for MAUI development.
- Windows App SDK / WinUI dependencies must match the selected .NET MAUI release.
- Use an ARM64-capable runner/device for native ARM64 validation. Cross-publishing can create artifacts, but it is not a substitute for executing tests on ARM64 hardware.

## WSL / Linux
- Use WSL2 or a supported Linux distribution for portable .NET libraries, contract tests, PowerShell scripts, and static WebXR assets.
- WinUI 3 is a Windows UI technology. Do not treat the Linux job as a WinUI runtime test.
- MAUI platform support and tooling vary by target; keep Linux CI focused on portable libraries unless the installed workload explicitly supports the desired target.

## macOS Intel and Apple Silicon
- Install the appropriate .NET SDK architecture for the machine.
- For Mac Catalyst/iOS development, install an Xcode version compatible with the chosen .NET MAUI release.
- When building iOS or Mac Catalyst from Windows, a compatible networked Mac is required.

## WebXR demo
- Serve `webxr/` over localhost or HTTPS.
- The demo does not contact Bing, Azure Maps, Copilot, or any external API. All route and map content is mock data.
- XR entry is optional; the 2D mock map remains the fallback validation surface.

## Validation sequence
1. Run `dotnet test` for contract validation.
2. Run `powershell/validate.ps1`.
3. Serve `webxr/` and exercise every mock route.
4. Run Windows x64 and Windows ARM64 CI jobs.
5. Run Linux/WSL portable tests.
6. Run macOS x64/arm64 portable tests and MAUI target builds only where the required Apple toolchain is installed.
