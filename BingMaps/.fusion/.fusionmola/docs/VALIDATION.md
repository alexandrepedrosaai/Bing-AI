# Release validation checklist

- [ ] `go test ./...` passes and `go vet ./...` passes.
- [ ] `dotnet test dotnet/Fusion.Tests/Fusion.Tests.csproj -c Release` passes.
- [ ] `npm install && npm run check` passes in `web/`.
- [ ] Runtime-specific publish succeeds on Windows x64 and ARM64; real device smoke tests are recorded separately.
- [ ] Assembly kernel passes on ARM64 Linux/WSL ARM64.
- [ ] No live secret, proprietary endpoint, generated padding or unlicensed raster enters the repository.
- [ ] Official PDS product metadata validated before enabling real tile ingestion.
- [ ] AuthN/AuthZ/rate-limit/threat model gates completed before hosting any API.
- [ ] Check project-wide data retention, provenance and authorization prior to enabling agent learning scenarios.
- [ ] Azure Bicep `what-if`, quota, region, costs, rollback and change approval reviewed.
