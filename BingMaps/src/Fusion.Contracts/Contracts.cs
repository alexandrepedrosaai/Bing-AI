namespace Fusion.Contracts;
public record Provenance(string Source,string CorrelationId,DateTimeOffset Timestamp);
public record AgentRequest(string Query,string Locale,string SessionId,Provenance Provenance);
public record AgentResponse(string Agent,string Summary,IReadOnlyList<string> Citations,Provenance Provenance);
public interface IAgentContract { string Name { get; } Task<AgentResponse> ExecuteAsync(AgentRequest request,CancellationToken ct=default); }
public sealed record SearchAgentRequest(string Query,string Locale,string SessionId,Provenance Provenance,int MaxResults=10):AgentRequest(Query,Locale,SessionId,Provenance);
public sealed record MapsAgentRequest(string Query,string Locale,string SessionId,Provenance Provenance,double? Latitude=null,double? Longitude=null):AgentRequest(Query,Locale,SessionId,Provenance);
public sealed record NavigationAgentRequest(string Query,string Locale,string SessionId,Provenance Provenance,string Mode="walk"):AgentRequest(Query,Locale,SessionId,Provenance);
public sealed record DigitalTwinAgentRequest(string Query,string Locale,string SessionId,Provenance Provenance,string TwinId="demo"):AgentRequest(Query,Locale,SessionId,Provenance);
public sealed record LearningBrokerRequest(string Query,string Locale,string SessionId,Provenance Provenance,IReadOnlyDictionary<string,double>? Features=null):AgentRequest(Query,Locale,SessionId,Provenance);
public sealed record PlannerAgentRequest(string Query,string Locale,string SessionId,Provenance Provenance,IReadOnlyList<string>? Goals=null):AgentRequest(Query,Locale,SessionId,Provenance);
