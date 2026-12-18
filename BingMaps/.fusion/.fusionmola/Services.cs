namespace Zenith.Fusion;
public static class FusionServices {
 public static string? Validate(AgentRequest r) =>
  string.IsNullOrWhiteSpace(r.Query) || r.Query.Length>2048 || string.IsNullOrWhiteSpace(r.CorrelationId) || string.IsNullOrWhiteSpace(r.TenantId) || string.IsNullOrWhiteSpace(r.Purpose)
   ? "query, correlationId, tenantId and purpose are required" : null;
 public static AgentResult Run(AgentRequest r,string agent){
  var sources = agent=="search" ? new[]{new SourceReference("Mars Global Surveyor", "https://science.nasa.gov/mission/mars-global-surveyor/", "mock")} : Array.Empty<SourceReference>();
  return new(agent,r.CorrelationId,$"Mock {agent} task accepted for {r.Purpose}. No external inference was invoked.",sources,true);
 }
 public static WorkloadPlacement Place(WorkloadRequest r){
  if(r.ConcurrentUsers < 0 || r.MaxLatencyMs<=0 || double.IsNaN(r.MaxLatencyMs) || r.Workload.Length>128) throw new ArgumentException("Invalid workload request");
  if(r.Sensitive) return new("tenant-isolated-cpu", "Sensitive data: require authorized tenant isolation and governance review",true,true);
  if(r.Workload.Equals("gpu-training",StringComparison.OrdinalIgnoreCase))return new("azure-gpu-candidate", "Review quota, region, pricing and GPU SKU support",true,true);
  if(r.MaxLatencyMs<100) return new("regional-low-latency", "Estimate only; benchmark before allocation",true,true);
  return new("general-cpu", "Default reference profile",false,true);
 }
 public static MolaSampleResult Sample(MolaSampleRequest r){
  if(r.Width<=0 || r.Height<=0 || r.Row<0 || r.Column<0 || r.Row>=r.Height || r.Column>=r.Width || !double.IsFinite(r.Scale) || r.Scale==0 || !double.IsFinite(r.Offset))throw new ArgumentException("Invalid MOLA metadata or pixel coordinate");
  if(r.Missing.HasValue && r.Raw==r.Missing.Value)return new(null,false,"product units");
  return new(r.Raw*r.Scale+r.Offset,true,"product units");
 }
}
