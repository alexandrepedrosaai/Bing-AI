using Zenith.Api;
var builder = WebApplication.CreateBuilder(args);
var app=builder.Build();
app.MapGet("/health",()=>Results.Ok(new {status="ok", product="Zenith Copilot Fusion reference"}));
app.MapPost("/v1/agents/execute",(AgentRequest r)=>{
 var allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase){"search","maps","navigation","planner","digital-twin","learning-broker","m365"};
 if(!allowed.Contains(r.Agent)||string.IsNullOrWhiteSpace(r.Query)||r.Query.Length>1024||string.IsNullOrWhiteSpace(r.CorrelationId))return Results.BadRequest(new {error="Invalid agent request"});
 return Results.Ok(new AgentResponse(r.Agent,r.CorrelationId,$"Mock {r.Agent} response. Integrate supported APIs after authorization.",new[]{"mock:local"}));
});
app.MapPost("/v1/workloads/placement",(PlacementRequest r)=>{try{return Results.Ok(LoadBalancer.Place(r));}catch(ArgumentOutOfRangeException){return Results.BadRequest(new{error="Invalid load measurements"});}});
app.Run();
public partial class Program {}
