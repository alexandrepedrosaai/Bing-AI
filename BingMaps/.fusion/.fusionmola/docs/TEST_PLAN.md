# Service test plan

- Go: `cd go && go test ./... && go vet ./...` tests raster calibration, missing values, polar pole projection, bounds and mock search.
- C#: `dotnet test dotnet/Fusion.Tests/Fusion.Tests.csproj -c Release` tests agent contracts, ordering, correlation, invalid input, MOLA sampling and workload policy.
- Entra integration: requires an actual authorized tenant/test app; negative tests for missing/expired/wrong-audience tokens and missing Fusion.Access/Fusion.Agent permissions. These are not executed by offline unit tests.
- Mixed Reality Link: manual Windows PC/headset compatibility and supported desktop-stream acceptance test. No automated headset test or SDK integration is claimed.
- Azure: run Bicep what-if, least-privilege review and staging smoke tests. Do not deploy before review.
