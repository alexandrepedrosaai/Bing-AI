# Zenith Azure AI, Entra and Windows Mixed Reality Link extension
This is a standalone additive module for the previous Zenith Fusion package. It is not a complete rebuild of that package. All online services are opt-in and require resources and permissions.

Projects: `src/Zenith.Connectors` (Azure AI Search and Foundry Responses via DefaultAzureCredential), `tests/Zenith.Connectors.Tests` (offline HTTP tests), `tests/Entra.Live.Tests` (opt-in real Entra client credentials integration).

Run: `dotnet test tests/Zenith.Connectors.Tests`. Real Entra: set the isolated test tenant variables described in `docs/ENTRA_INTEGRATION_TEST.md`, then `dotnet test tests/Entra.Live.Tests`.

The Windows Mixed Reality Link user experience is provided by the Microsoft Store app, not by these libraries. See `docs/WINDOWS_MR_LINK_SETUP.md`.
