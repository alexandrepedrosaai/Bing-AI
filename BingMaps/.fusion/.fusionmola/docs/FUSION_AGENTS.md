# Zenith Copilot Fusion reference architecture

This is an independent architectural label, not a shipped Microsoft Copilot Fusion feature. All agents use a bounded typed envelope containing query, purpose, tenant identifier and correlation id.

Planner -> Maps / Search -> Navigation -> Digital Twin -> optional Learning Broker review. Each downstream step must check authorization and provenance. No private model weights, hidden states, raw prompts, identity tokens or precise personal location are transferred as "learning".

Microsoft 365 Copilot Retrieval API can ground appropriately authorized retrieval against tenant content, but this package exposes only a mock M365 retrieval agent. Implement delegated Microsoft Entra ID auth, per-user consent, scopes, citations and tenant authorization based on published documentation before live calls.

Azure AI Search/Foundry IQ can supply retrieval for approved indexed resources. Grounding with Bing Search can be evaluated using authenticated, supported agent integrations, not the retired Bing Web Search v7 API.

Windows 365 and Microsoft 365 integrations are separate optional provider boundaries. No proprietary synchronization or undisclosed M365 workloads are assumed.
