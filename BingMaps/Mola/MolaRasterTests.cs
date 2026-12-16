using System.Buffers.Binary;
using Galactic.Mola;
using Galactic.Mola.Models;
using Galactic.Mola.Tiling;

namespace Galactic.Mola.Tests;
public sealed class MolaRasterTests : IDisposable
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"mola-{Guid.NewGuid():N}.img");
    public MolaRasterTests()
    {
        short[] values = [100, 200, 300, 400, 500, 600, 700, 800];
        byte[] bytes = new byte[values.Length * 2];
        for (int i = 0; i < values.Length; i++) BinaryPrimitives.WriteInt16BigEndian(bytes.AsSpan(i * 2, 2), values[i]);
        File.WriteAllBytes(_path, bytes);
    }

    [Fact] public void ReadsBigEndianCells()
    {
        using var raster = new MolaRaster(new MolaRasterDescriptor(_path, 4, 2));
        Assert.Equal(100, raster.ReadMeters(0, 0));
        Assert.Equal(800, raster.ReadMeters(1, 3));
    }

    [Fact] public void MapsCoordinatesToGrid()
    {
        using var raster = new MolaRaster(new MolaRasterDescriptor(_path, 4, 2));
        var northWest = raster.Sample(89, 1);
        var southEast = raster.Sample(-89, 359);
        Assert.Equal((0, 0), (northWest.Row, northWest.Column));
        Assert.Equal((1, 3), (southEast.Row, southEast.Column));
    }

    [Fact] public async Task WritesValidPgmTile()
    {
        using var raster = new MolaRaster(new MolaRasterDescriptor(_path, 4, 2));
        using var stream = new MemoryStream();
        await new MolaTileGenerator(raster).GeneratePgmAsync(stream, 0, 0, 0, 16);
        Assert.StartsWith("P5\n16 16\n65535\n", System.Text.Encoding.ASCII.GetString(stream.ToArray()));
    }

    public void Dispose() { if (File.Exists(_path)) File.Delete(_path); }
}
