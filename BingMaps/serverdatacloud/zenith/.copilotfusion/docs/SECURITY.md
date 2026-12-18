# Security and release checklist

- Never hardcode API keys or Entra tokens. Use managed identity and Key Vault in Azure environments.
- The default search is mock-only; `SEARCH_AGENT_PROXY` is an HTTPS agent endpoint that must be allowlisted and authenticated in a production adapter.
- No hidden Copilot prompts, private Bing Maps data, ring telemetry, internal endpoints or model weights in the package.
- Replace localhost-only API and demo stubs with HTTPS, authentication, quotas, validation, observability and tenant isolation before deployment.
- Verify MOLA data provenance and checksum, label compatibility, polar projection, spatial units, scale, offset and nodata before science-facing display.
- Keep an audit trail of agent input origin, citations, output destination, and user consent. Do not auto-train shared models on private documents or location history.
- Test ARM64 artifacts on actual target hardware; cross-compilation is not hardware verification.
