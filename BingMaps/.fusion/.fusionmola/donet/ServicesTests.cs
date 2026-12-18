using Zenith.Fusion;
using Xunit;
public class ServicesTests {
 [Theory][InlineData("search")][InlineData("maps")][InlineData("navigation")][InlineData("planner")][InlineData("digital-twin")][InlineData("learning-broker")][InlineData("m365-retrieval")]
 public void AgentCarriesCorrelationAndMockFlag(string agent){var r=FusionServices.Run(new("Mars","trace-1","tenant-demo","research"),agent);Assert.Equal(agent,r.Agent);Assert.Equal("trace-1",r.CorrelationId);Assert.True(r.IsMock);}
 [Fact] public void RejectsMissingTenant(){Assert.NotNull(FusionServices.Validate(new("query","id","","research")));}
 [Fact] public void CalibratesPixel(){var r=FusionServices.Sample(new(0,1,2,2,2,10,3,null));Assert.Equal(16,r.Elevation);}
 [Fact] public void MissingPixelIsNotElevation(){var r=FusionServices.Sample(new(0,0,2,2,1,0,-32768,-32768));Assert.False(r.Valid);}
 [Fact] public void InvalidCoordinatesThrow(){Assert.Throws<ArgumentException>(()=>FusionServices.Sample(new(3,0,2,2,1,0,2,null)));}
 [Fact] public void SensitiveWorkloadNeedsApproval(){Assert.True(FusionServices.Place(new("inference",10,200,true)).RequiresApproval);}
 [Fact] public void GpuCandidateIsOnlyEstimate(){Assert.True(FusionServices.Place(new("gpu-training",10,500,false)).IsEstimate);}
}
