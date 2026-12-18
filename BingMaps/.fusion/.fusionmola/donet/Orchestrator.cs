namespace Zenith.Fusion;
public record FusionPlan(string CorrelationId, string TenantId, IReadOnlyList<AgentResult> Steps, bool IsMock);
public static class Orchestrator {
 public static FusionPlan Execute(AgentRequest request) {
  var error=FusionServices.Validate(request);
  if(error is not null) throw new ArgumentException(error);
  var agents=new[]{"planner","search","maps","navigation","digital-twin"};
  return new(request.CorrelationId,request.TenantId,agents.Select(a=>FusionServices.Run(request,a)).ToArray(),true);
 }
}
