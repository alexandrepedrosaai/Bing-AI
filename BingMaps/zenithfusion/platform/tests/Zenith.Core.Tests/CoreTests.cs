using Xunit;using Zenith.Core.Maps;using Zenith.Core.Cloud;using Zenith.Core.XR;using Zenith.Core.Security;using Zenith.Core.Quantum;
public class CoreTests {
 [Fact]public void TileRejectsBadZoom()=>Assert.Throws<ArgumentOutOfRangeException>(()=>new TileCoordinate(2,4,0).Validate());
 [Fact]public void TileCacheCopiesBytes(){var c=new TileCache();var k=new TileCoordinate(1,0,0);var b=new byte[]{1};c.Set(k,b);b[0]=8;Assert.Equal(1,c.Get(k)![0]);}
 [Fact]public void MercatorEquator(){var p=Mercator.Project(0,0);Assert.Equal(.5,p.X,8);Assert.Equal(.5,p.Y,8);}
 [Fact]public void CloudPolicyProtectsSensitive()=>Assert.Equal(WorkloadTarget.LocalCpu,Placement.Choose(new Workload(900,100,false,true)));
 [Fact]public void FrameBudgetIsFinite()=>Assert.Equal(11.111,FrameBudget.Milliseconds(90),3);
 [Fact]public void XrRejectsJump(){var n=new NavigationState();Assert.Throws<InvalidOperationException>(()=>n.Transition(NavigationMode.Surface));}
 [Fact]public void RejectHttpEndpoint()=>Assert.False(new EndpointAllowlist(new[]{"example.org"}).Allowed(new Uri("http://example.org")));
 [Fact]public void QuantumRequiresApproval()=>Assert.Throws<UnauthorizedAccessException>(()=>SubmissionGate.RequireConsent(false,1,5));
}
