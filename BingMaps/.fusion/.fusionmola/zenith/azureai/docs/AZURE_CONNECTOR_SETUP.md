# Azure AI connectors and managed identity

## Azure AI Search
1. Provision your Azure AI Search resource and an index with allowed documents. Assign its calling managed identity the narrowest read role (typically **Search Index Data Reader**).
2. Configure an approved `https://<service>.search.windows.net` endpoint and index name. Connector sends POST `/indexes/<index>/docs/search.post.search?api-version=2025-09-01` with Entra bearer token for `https://search.azure.com/.default`.
3. Test index/document-level access permissions and sanitize any retrieved data before sharing across agents. This module returns raw JSON for integration, not validated citations.

## Foundry / Azure OpenAI Responses
1. Provision a supported model deployment at your approved Azure OpenAI endpoint and confirm Responses API compatibility. Grant the workload identity an appropriate inference data-plane role on the resource.
2. Use `https://<resource>.openai.azure.com`, with deployment name passed as the `model` in POST `/openai/v1/responses`. Token scope: `https://cognitiveservices.azure.com/.default`.
3. Check cost, region, quota, content safety, privacy, retention and throttling. Do not treat the raw model response as verified facts.

## Identity
- `ManagedIdentityTokenProvider` wraps `DefaultAzureCredential`: local development may use an approved developer sign-in and Azure-hosted production uses system/user-assigned managed identity where configured.
- For user-assigned identity set the client ID when constructing the provider. Give access via Azure RBAC, never embed access keys, subscription IDs, token strings or tenant secrets in the repository.
- Set network egress allowlists, managed identity role constraints, request timeouts, retry/backoff/429 handling and structured redacted telemetry before production. The provided connectors are MVP samples, not production hardened.

References:
https://learn.microsoft.com/en-us/rest/api/searchservice/
https://learn.microsoft.com/en-us/azure/search/search-how-to-managed-identities
https://learn.microsoft.com/en-us/azure/foundry/foundry-models/concepts/endpoints
