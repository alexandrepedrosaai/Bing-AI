# Mock REST API contracts

API URL: `http://localhost:5000` when started with `dotnet run --urls http://localhost:5000`.

- `GET /health` returns `{status,mode}`.
- `GET /v1/agents` returns registered agent identifiers.
- `POST /v1/agents/{agent}/run` accepts `{query,correlationId,tenantId,purpose}`. Returns `{agent,correlationId,summary,sources,isMock}`. Current response is always mock.
- `POST /v1/mola/sample` accepts `{row,column,width,height,scale,offset,raw,missing}`. Returns `{elevation,valid,units}`. Units must be resolved from actual product metadata.
- `POST /v1/workloads/placement` accepts `{workload,concurrentUsers,maxLatencyMs,sensitive}` and returns a nonbinding placement estimate; does not provision VMs.

No authenticated enterprise retrieval is exposed on the demo API. Never publish this local-only demo to the public internet without OIDC/mTLS, rate limits, validated tenant isolation, authorization, safety controls and logging policy.
