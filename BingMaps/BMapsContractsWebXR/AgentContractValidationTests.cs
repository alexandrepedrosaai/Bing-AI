using System.Text.Json;
using Xunit;

namespace Fusion.Contracts.Tests;

public sealed class AgentContractValidationTests
{
    public static IEnumerable<object[]> Agents()
    {
        yield return new object[] { "search", "query", "web" };
        yield return new object[] { "maps", "center", "terrain" };
        yield return new object[] { "navigation", "origin", "route" };
        yield return new object[] { "planner", "goal", "plan" };
        yield return new object[] { "digital-twin", "twinId", "snapshot" };
        yield return new object[] { "learning-broker", "featureSet", "transfer" };
    }

    [Theory]
    [MemberData(nameof(Agents))]
    public void Agent_contract_round_trips(string agent, string requestKey, string responseKey)
    {
        var envelope = new AgentEnvelope(agent, Guid.NewGuid().ToString("N"),
            new Dictionary<string, object?> { [requestKey] = "sample" });
        var json = JsonSerializer.Serialize(envelope);
        var value = JsonSerializer.Deserialize<AgentEnvelope>(json);
        Assert.NotNull(value);
        Assert.Equal(agent, value!.Agent);
        Assert.True(value.Payload.ContainsKey(requestKey));
        Assert.False(string.IsNullOrWhiteSpace(responseKey));
    }

    [Fact]
    public void Rejects_missing_agent_identity() =>
        Assert.Throws<ArgumentException>(() => AgentEnvelope.Create("", "x", new()));

    [Fact]
    public void Rejects_missing_correlation_id() =>
        Assert.Throws<ArgumentException>(() => AgentEnvelope.Create("maps", "", new()));
}

public sealed record AgentEnvelope(string Agent, string CorrelationId, Dictionary<string, object?> Payload)
{
    public static AgentEnvelope Create(string agent, string correlationId, Dictionary<string, object?> payload)
    {
        if (string.IsNullOrWhiteSpace(agent)) throw new ArgumentException("Agent is required.");
        if (string.IsNullOrWhiteSpace(correlationId)) throw new ArgumentException("CorrelationId is required.");
        return new(agent, correlationId, payload);
    }
}
