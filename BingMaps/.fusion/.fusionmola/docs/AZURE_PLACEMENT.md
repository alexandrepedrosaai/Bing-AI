# Azure workload placement: estimates, not provisioning

The REST `/v1/workloads/placement` endpoint implements simple auditable policy examples. It is not telemetry-based optimization. Profiles:
- general-cpu: API gateway, mocked orchestration, light metadata processing.
- regional-low-latency: planned low-latency user requests, subject to measured SLAs and suitable regions.
- azure-gpu-candidate: research/training workloads where a published suitable GPU VM size, quota and region are confirmed. Example publicly documented family ND-MI300X-v5 uses AMD Instinct MI300X hardware, not Microsoft Maia.
- tenant-isolated-cpu: sensitive workloads requiring approved isolation, access controls and data residency.

Maia 200 and Maia 300 are optional conceptual accelerator identifiers used by an external scheduler only if official purchasable capacity, APIs and region-specific support become available. This sample neither provisions nor guarantees either processor. Differential load placement would require measured token latency, GPU memory, queue occupancy, cost, carbon and region quotas; none are simulated as real measurements here.

`infra/app.bicep` defines only a basic Linux App Service host. Running it incurs Azure charges. Secure with identity, private network access and budgets before deploying.
