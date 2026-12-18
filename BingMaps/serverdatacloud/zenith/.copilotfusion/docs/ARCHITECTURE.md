# Zenith Copilot Fusion architecture

Local demo workflow: map web client -> mock route; Go HTTP service -> MOLA pixel data and search provider; .NET gateway -> typed agent requests -> local mock agent; placement policy -> *suggested* Azure VM/local/AI endpoint classification. For production replace mocks with supported service-specific SDKs and tenant authorization, rate limiting, observability, per-request identities, and explicit user consent.

## Windows 11 Zenith
"Zenith" and "Copilot Fusion" are project names here, not Microsoft product SKUs. Both WSL2 Linux and native Windows can build Go and .NET services. WinUI 3 and .NET MAUI are future hosts, not implemented apps in this ZIP.

## Microsoft 365 and Windows 365
Use Microsoft 365 Agents SDK to publish a custom engine agent to supported Microsoft 365 Copilot channels, or approved Microsoft 365 Copilot APIs to retrieve permitted organizational context. Do not assume Windows 365 exposes a general Copilot inference API. Treat Cloud PC as a user endpoint from which the same applications can connect to your service after Entra ID auth. Never relay user files, location telemetry or tenant results between cross-tenant agents without an access-policy decision.

## Azure AI and Maia
Deploy approved Azure AI model inference through supported Foundry/model endpoints; deploy custom services on Azure Kubernetes Service, Azure VMs or VM Scale Sets. The load balancer is an illustrative policy, not Azure VM creation or a Maui/200/300 hardware control API. Maia 200 is Microsoft-operated production infrastructure; Maia 300 is announced for 2027. No public control-plane contract to select an individual Maia device is assumed.

## Bing grounding
Direct Bing Search v7 REST is retired. Configure a trusted backed agent gateway that uses currently supported Microsoft Foundry web-search or Bing grounding tooling. Respect citations and data handling contracts. The proxy adapter deliberately does not emit fake Bing results or accept a direct Bing v7 API key.
