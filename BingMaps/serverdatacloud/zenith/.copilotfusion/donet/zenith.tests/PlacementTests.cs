using Zenith.Api;
using Xunit;
public class PlacementTests {
 [Fact] public void DefaultRunsLocal()=>Assert.Equal("local-or-wsl",LoadBalancer.Place(new(20,0,50,false)).Target);
 [Fact] public void HeavyCpuRoutesVm()=>Assert.Equal("azure-vm-scale-set",LoadBalancer.Place(new(91,1,30,false)).Target);
 [Fact] public void AllowedAcceleratorRoutesEndpoint()=>Assert.Equal("azure-ai-model-endpoint",LoadBalancer.Place(new(10,12,50,true)).Target);
 [Fact] public void InvalidIsRejected()=>Assert.Throws<ArgumentOutOfRangeException>(()=>LoadBalancer.Place(new(-1,0,0,false)));
}
