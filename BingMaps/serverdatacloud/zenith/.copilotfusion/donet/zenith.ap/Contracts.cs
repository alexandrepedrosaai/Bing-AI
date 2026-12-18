namespace Zenith.Api;
public record AgentRequest(string Agent, string Query, string CorrelationId);
public record AgentResponse(string Agent, string CorrelationId, string Message, string[] Provenance);
public record PlacementRequest(int CpuPercent, int QueueDepth, int LatencyMs, bool HasAccelerator);
public record PlacementDecision(string Target, string Reason);
public static class LoadBalancer {
  // Local policy demonstration, not scheduling access to Microsoft-managed Maia silicon.
  public static PlacementDecision Place(PlacementRequest req) {
    if(req.CpuPercent is < 0 or > 100 || req.QueueDepth < 0 || req.LatencyMs < 0) throw new ArgumentOutOfRangeException(nameof(req));
    if(req.HasAccelerator && req.QueueDepth>8) return new("azure-ai-model-endpoint", "Large inference queue and permitted accelerator endpoint");
    if(req.CpuPercent>=80 || req.LatencyMs>250) return new("azure-vm-scale-set", "CPU or latency threshold exceeded");
    return new("local-or-wsl", "Suitable for development workload");
  }
}
