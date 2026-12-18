# Zenith Copilot Fusion | MOLA and agent workload reference platform

Independent experimental architecture inspired by Bing-AI/superintelligence.go. NOT an official Microsoft product, Bing implementation, or a connection to private Microsoft services.

## Delivered implementation
- `go/mola`: big-endian signed 16-bit raster parser and pixel sampling with explicit row/column and scale/offset; supports global and polar raster file layouts where metadata and projection are supplied.
- `go/search`: repaired Go search abstraction with a deterministic mock provider. The legacy Bing Web Search v7 endpoint is retired and intentionally not used.
- `dotnet/Fusion.Api`: .NET 8 ASP.NET minimal API with search, MOLA sample, agent task planning, workload placement estimate, audit trail, and a Microsoft 365 retrieval integration contract (mock only).
- `web`: TypeScript client demo using the mock API; `native`: AArch64 assembly demo for Linux/WSL ARM64.
- `scripts`: cross-platform PowerShell setup/test/build/Azure plan, plus Linux ARM64 assembly build.
- `infra`: Bicep template for a minimal Azure App Service host (no GPU). GPU and Maia accelerators are conceptual workload profiles, not provisioned.
- `docs`: API contract, security, workstation setup, WSL/Windows 11, Azure placement and release gates.

## Quick start
Go 1.22+ and .NET 8 SDK recommended. In separate terminals:
```
cd go && go test ./... && go run ./cmd/zenith
cd dotnet/Fusion.Api && dotnet run
```
Then open `web/index.html` using a local static server. The Go CLI exercises mock search; .NET serves mock agent orchestration. No live M365, Bing or Azure inference calls.

## Constraints
- Never deploy real MOLA arrays without matching PDS/ENVI metadata, datum and projection checks.
- Use consent, tenant-scoped identity and permissions for legitimate M365 Retrieval API integration.
- Search is a mock interface: Bing Search APIs were retired August 11, 2025. For live grounding evaluate supported Microsoft Foundry agent grounding or Azure AI Search.
- 'Maia 200'/'Maia 300' are compatibility placeholders only, not a guarantee of publicly available VM SKUs or accelerator access.
- No hidden model state or unauthorized agent-to-agent learning transfer.

This is a functional reference slice, not 500,000 substantive lines. See `MANIFEST.json` for verified source inventory.
