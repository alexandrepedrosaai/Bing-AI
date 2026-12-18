using Zenith.Fusion;
var builder=WebApplication.CreateBuilder(args);
builder.Services.AddCors(o=>o.AddPolicy("local-demo",p=>p.WithOrigins("http://localhost:5173","http://127.0.0.1:5173").AllowAnyHeader().AllowAnyMethod()));
var app=builder.Build();app.UseCors("local-demo");
app.MapGet("/health",()=>Results.Ok(new{status="ok",mode="mock"}));
string[] agents=["search","maps","navigation","planner","digital-twin","learning-broker","m365-retrieval"];
app.MapGet("/v1/agents",()=>Results.Ok(agents));
app.MapPost("/v1/agents/{agent}/run",(string agent,AgentRequest input)=>{
 if(!agents.Contains(agent))return Results.NotFound(new{error="Unknown agent"});
 string? error=FusionServices.Validate(input);if(error!=null)return Results.BadRequest(new{error});
 return Results.Ok(FusionServices.Run(input,agent));
});
app.MapPost("/v1/workloads/placement",(WorkloadRequest input)=>{
 try{return Results.Ok(FusionServices.Place(input));}catch(ArgumentException e){return Results.BadRequest(new{error=e.Message});}
});
app.MapPost("/v1/mola/sample",(MolaSampleRequest input)=>{
 try{return Results.Ok(FusionServices.Sample(input));}catch(ArgumentException e){return Results.BadRequest(new{error=e.Message});}
});
app.Run();
public partial class Program {}
