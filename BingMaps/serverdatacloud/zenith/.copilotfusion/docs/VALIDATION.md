# Package validation checklist

- [ ] `go test ./...` passes on Linux and Windows.
- [ ] `dotnet test dotnet/Zenith.Tests/Zenith.Tests.csproj` passes.
- [ ] `npm install && npm run check && npm run build` passes in `web`.
- [ ] ARM64 GNU assembly unit test prints `ARM64 assembly test passed` on ARM64 Linux.
- [ ] SHA-256 of all downloaded PDS artifacts recorded before use.
- [ ] Incorrect label, byte order, dimensions and missing data are rejected.
- [ ] Scientific unit and projection validated against product documentation.
- [ ] No hardcoded secrets, direct retired Bing Search API calls or internal endpoints.
- [ ] Managed service integrations are labelled adapters/mocks until authenticated tests exist.
- [ ] Windows ARM64 binary is tested on Windows ARM64 hardware before claiming deployment readiness.
