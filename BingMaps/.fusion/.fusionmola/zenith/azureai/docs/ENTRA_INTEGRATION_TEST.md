# Microsoft Entra ID live integration tests

Unit tests in `Zenith.Connectors.Tests` never contact Azure. `Entra.Live.Tests` is **opt-in** and must run against a dedicated authorized test tenant and deployed staging API, not production.

1. Create test API registration and client service principal in a dedicated tenant; expose and grant the application role `Fusion.Agent` to the test client with admin consent. Configure staging API with matching tenant, audience and authorization policy.
2. Supply variables securely, never commit secrets: `ZENITH_RUN_ENTRA_LIVE=true`, `ZENITH_TEST_TENANT_ID`, `ZENITH_TEST_CLIENT_ID`, `ZENITH_TEST_CLIENT_SECRET`, `ZENITH_TEST_API_SCOPE=api://<api-app-id>/.default`, `ZENITH_TEST_API_URL=https://<staging-host>/`.
3. Run `dotnet test tests/Entra.Live.Tests/Entra.Live.Tests.csproj` in a controlled staging job with secret masking. If opt-in is unset tests return without contact and do not establish Entra correctness.
4. Expect HTTP 200 for a valid app-role token and 401 for no token. Add environment-specific negative audience, expired-token and missing-role tests in your staging harness before release. Never disable MFA or use user passwords to make tests run unattended.
5. Delete temporary credentials and app role grants after the test window. Prefer workload identity federation in CI rather than client secrets.

## Limitations
A live test requires a registered API and approved credentials. This ZIP contains neither. It cannot prove a successful Entra integration without running against your tenant. A future enhancement should derive request tenant context from the authenticated `tid` claim rather than trusting a JSON field.
