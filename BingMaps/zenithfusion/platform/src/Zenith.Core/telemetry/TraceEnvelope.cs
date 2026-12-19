namespace Zenith.Core.Telemetry;public record TraceEnvelope(string CorrelationId,string Operation,TimeSpan Duration,bool Success);
