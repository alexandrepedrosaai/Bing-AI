# MOLA polar raster support

The polar reader supports north and south polar stereographic products, big-endian signed 16-bit cells, missing values, scale and offset, and coordinate round trips. Always copy dimensions, map scale, sample type, scale, offset, and missing value from the official product label.

## Real-data test

```powershell
./samples/mola/download-real-polar.ps1 -Pole N -PixelsPerDegree 128
$env:MOLA_POLAR_IMG = Resolve-Path ./samples/mola/data/megt_n_128_1.img
$env:MOLA_POLAR_WIDTH = "<from label>"
$env:MOLA_POLAR_HEIGHT = "<from label>"
$env:MOLA_POLAR_MAP_SCALE = "<meters per pixel from label>"
dotnet test ./tests/Galactic.Mola.RealData.Tests/Galactic.Mola.RealData.Tests.csproj -c Release
```

The test deliberately does not invent metadata. It executes against the downloaded official file only when the environment variables are present.
