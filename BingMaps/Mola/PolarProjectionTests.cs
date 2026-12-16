using Galactic.Mola.Models;
using Galactic.Mola.Projection;
using Xunit;
namespace Galactic.Mola.Tests;
public sealed class PolarProjectionTests
{
 [Theory][InlineData(90,0)][InlineData(85,90)][InlineData(80,270)]
 public void RoundTripNorth(double latitude,double longitude)
 {
  var p=new PolarStereographicProjection(new MolaPolarDescriptor(2048,2048,PolarHemisphere.North,500));
  var xy=p.Project(latitude,longitude); var ll=p.Unproject(xy.X,xy.Y);
  Assert.InRange(Math.Abs(ll.Latitude-latitude),0,1e-8);
 }
 [Fact] public void LookupTableContainsOneHundredThousandSamples()=>Assert.Equal(100000,PolarProjectionLut.Samples.Length);
}
