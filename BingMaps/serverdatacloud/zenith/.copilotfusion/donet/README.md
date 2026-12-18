# .NET API

Run `dotnet run --project Zenith.Api`, then POST JSON to `/v1/agents/execute` or `/v1/workloads/placement`. The agent executor is intentionally a mock until an approved Microsoft 365 Agents SDK / Graph / Foundry adapter is configured. Do not treat the load-placement policy as actual Maia hardware control. Run tests with `dotnet test Zenith.Tests/Zenith.Tests.csproj`.