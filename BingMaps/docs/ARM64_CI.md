# Windows ARM64 CI

The ARM64 workflow uses the GitHub-hosted `windows-11-arm` label. If that runner is unavailable to the repository or organization, change `runs-on` to a self-hosted Windows ARM64 label and install .NET 8 on that runner.

The workflow restores for `win-arm64`, runs architecture-neutral unit tests, publishes the CLI and API for Windows ARM64, and uploads both publish directories as one artifact.

For HoloLens packaging, add the WinUI/OpenXR application project to this solution and invoke MSBuild with `Platform=ARM64`; keep signing certificates in GitHub Environments or repository secrets, never in source control.
