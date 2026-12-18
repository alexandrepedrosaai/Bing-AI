# Microsoft Entra ID authentication

1. Register a single-tenant Web API in Microsoft Entra admin center. Record Directory (tenant) ID and Application (client) ID.
2. Under Expose an API, create delegated scope `Fusion.Access`. For daemon/agent callers, define application role `Fusion.Agent`, grant it explicitly to authorized clients.
3. Configure `AzureAd__TenantId` and `AzureAd__ClientId` via environment variables or managed application configuration. Never commit secrets.
4. Run `dotnet run --project dotnet/Fusion.Api`. `/health` is anonymous; other routes require a valid signed bearer access token for this API and the scope or role.
5. Test invalid, expired, wrong-audience, wrong-issuer and insufficient-scope tokens. Expect 401 for invalid authentication and 403 for missing permissions.
6. Tenant ID in request payload is NOT authorization. Before production, bind tenant context to validated token `tid` and enforce user/resource permissions and per-agent authorization. This demo is not production ready.
7. In Azure, enable managed identity for outbound resource access and least-privilege role assignments. Do not pass user access tokens to downstream unrelated services.

See Microsoft.Identity.Web official documentation for supported validation and app registration.
