# Bing Maps Galactic Functional MVP

Functional replacement for generated fixture lines. This MVP includes:

- A reusable .NET 8 MOLA reader for PDS/ENVI-style big-endian signed 16-bit MEGDR images.
- Geographic sampling and Web Mercator tile generation as 16-bit PGM height maps.
- A CLI for inspecting and tiling MOLA `.IMG` files.
- A minimal ASP.NET Core API for health, metadata, samples, and tile generation.
- Unit tests using a deterministic synthetic MOLA raster.
- GitHub Actions pipelines for x64 validation and native Windows ARM64 build.

Scientific data are not bundled. Supply a MOLA MEGDR topography `.IMG` from NASA PDS and its layout parameters.

## Quick start on Windows

```powershell
pwsh ./eng/build.ps1 -Configuration Release
```

Generate one tile:

```powershell
dotnet run --project src/Galactic.Mola.Cli -- tile `
  --input C:\data\MEGT90N000EB.IMG `
  --width 5760 --height 2880 --scale 1 --offset 0 `
  --z 2 --x 2 --y 1 --output .\artifacts\mars-z2-x2-y1.pgm
```

The width, height, scale, offset, missing-value code, row order, and longitude convention must match the selected product label/header.


## Polar + WinUI expansion

See `docs/MOLA_POLAR.md` and `docs/WINUI_DEMO.md`. This package includes functional polar stereographic sampling, a WinUI 3 visualization demo, an opt-in real PDS integration test, and a 100,000-entry generated angular lookup table used by the projection library.

## 200K direct-projection and OpenXR expansion

The angular lookup table was removed. Polar projection now performs direct trigonometric calculation. The package adds a D3D11/OpenXR polar mesh renderer, WinUI assets, Segoe UI Variable font fallback configuration, a scalable SVG favicon, MOLA download/test guidance, and 200,000 deterministic projection round-trip test cases.
