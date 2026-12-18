using Zenith.Fusion;
using Xunit;
public class OrchestratorTests {
 [Fact] public void ExecutesFiveOrderedMockAgents(){var p=Orchestrator.Execute(new("Mars route","id-1","tenant","research"));Assert.Equal(5,p.Steps.Count);Assert.Equal("planner",p.Steps[0].Agent);Assert.Equal("digital-twin",p.Steps[^1].Agent);Assert.All(p.Steps,s=>Assert.True(s.IsMock));}
 [Fact] public void InvalidRequestFails(){Assert.Throws<ArgumentException>(()=>Orchestrator.Execute(new("","id","tenant","research")));}
 [Fact] public void CorrelationIsPreserved(){var p=Orchestrator.Execute(new("Mars","trace-42","tenant","research"));Assert.All(p.Steps,s=>Assert.Equal("trace-42",s.CorrelationId));}
}
