using Microsoft.Identity.Web;
using Microsoft.AspNetCore.Authorization;
using Zenith.Fusion;
var builder=WebApplication.CreateBuilder(args);
builder.Services.AddMicrosoftIdentityWebApiAuthentication(builder.Configuration);
builder.Services.AddAuthorization(o=>o.AddPolicy("FusionAccess",p=>p.RequireAuthenticatedUser().RequireAssertion(ctx=>
 ctx.User.FindAll("scp").Any(c=>c.Value.Split(' ').Contains("Fusion.Access")) || ctx.User.IsInRole("Fusion.Agent"))));
var app=builder.Build();app.UseAuthentication();app.UseAuthorization();
app.MapGet("/health",()=>Results.Ok(new {status="ok",mode="mock",auth="entra-required"})).AllowAnonymous();
app.MapPost("/v1/fusion/execute",(AgentRequest input)=>{
 try{return Results.Ok(Orchestrator.Execute(input));}
 catch(ArgumentException e){return Results.BadRequest(new {error=e.Message});}
}).RequireAuthorization("FusionAccess");
app.MapPost("/v1/mola/sample",(MolaSampleRequest input)=>{
 try{return Results.Ok(FusionServices.Sample(input));}
 catch(ArgumentException e){return Results.BadRequest(new {error=e.Message});}
}).RequireAuthorization("FusionAccess");
app.MapPost("/v1/workloads/placement",(WorkloadRequest input)=>{
 try{return Results.Ok(FusionServices.Place(input));}
 catch(ArgumentException e){return Results.BadRequest(new {error=e.Message});}
}).RequireAuthorization("FusionAccess");
app.Run();
public partial class Program {}
