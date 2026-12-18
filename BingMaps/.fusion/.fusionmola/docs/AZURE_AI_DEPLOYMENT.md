# Azure AI deployment guide (planning and staging)

## Prerequisites
- Authorized Azure subscription, resource group, budget alerts, Entra tenant and app registration.
- .NET 8 SDK, Go 1.22+, PowerShell 7, Azure CLI with Bicep; region and quota confirmed.
- Azure AI Search / Foundry resources only when provisioned and authorized; optional GPU VM quotas are not implied.

## Procedure
1. `az login` and `az account set --subscription <approved-subscription>`.
2. Review `infra/app.bicep` and network/auth limitations. This is a CPU App Service demonstration only.
3. `pwsh scripts/azure-whatif.ps1 -ResourceGroup <existing-rg> -Location <approved-region>`; inspect cost and planned resources.
4. Before deployment, configure Entra registration, TLS, access restrictions, monitoring, logging redaction, managed identity, RBAC and Azure budget alerts.
5. `dotnet publish dotnet/Fusion.Api/Fusion.Api.csproj -c Release -r linux-x64 --self-contained false`.
6. Only after approvals, deploy using your organization's controlled CI/CD process. No automatic deployment workflow is provided.
7. Smoke test `/health`, obtain a properly scoped Entra access token and call `/v1/fusion/execute`.
8. To add real Azure AI: implement a separate authenticated adapter using the documented Foundry/Azure AI Search SDK, managed identity, resource-specific RBAC and citation/provenance handling. No inference adapter is wired in this package.
9. Run load tests, privacy/security review, cost tests and rollback drill before production.

## Windows PC / MR Link split
Azure provides optional retrieval/inference and tile storage; PC performs interactive rendering and user-controlled MR Link display. Do not claim Azure can push an unsupported proprietary MR Link session.
