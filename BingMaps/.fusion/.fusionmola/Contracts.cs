namespace Zenith.Fusion;
public record AgentRequest(string Query, string CorrelationId, string TenantId, string Purpose);
public record SourceReference(string Title, string Url, string Provider);
public record AgentResult(string Agent, string CorrelationId, string Summary, IReadOnlyList<SourceReference> Sources, bool IsMock);
public record WorkloadRequest(string Workload, int ConcurrentUsers, double MaxLatencyMs, bool Sensitive);
public record WorkloadPlacement(string Pool, string Reason, bool RequiresApproval, bool IsEstimate);
public record MolaSampleRequest(int Row, int Column, int Width, int Height, double Scale, double Offset, short Raw, short? Missing);
public record MolaSampleResult(double? Elevation, bool Valid, string Units);
