# Platform matrix

- Windows ARM64/x64: .NET contracts and PowerShell automation; WinUI 3 shell can consume the contracts.
- .NET MAUI: shared contract library is platform-neutral; Windows MAUI uses WinUI 3 underneath its Windows target.
- WSL/Linux: run `dotnet test` and serve `webxr/` with a local static HTTP server.
- macOS Apple Silicon/Intel: contract tests and browser mock demo.
- Intel Windows/Linux/macOS: x64 RIDs are covered by the CI matrix.

The WebXR demo deliberately uses mock map data and no private Bing services.
