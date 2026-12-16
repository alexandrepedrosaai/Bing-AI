# Downloading and testing MOLA polar products

This repository expects a detached MOLA polar image plus its label/header. Use only the maintained NASA PDS bundle or the PDS Geosciences Node.

## 1. Prerequisites

Install PowerShell 7, .NET 8 SDK, Visual Studio 2022 with Desktop development with C++, Universal Windows Platform development, the Windows 10/11 SDK, and an OpenXR loader/runtime. HoloLens 2 device builds use ARM64.

## 2. Download

Run:

```powershell
pwsh ./samples/mola/download-real-polar.ps1 -Hemisphere North -Resolution 128 -OutputDirectory ./data/mola/north-128
```

The script downloads the image and available detached metadata, writes a SHA-256 manifest, and rejects HTML error pages. For a south-pole product, change `North` to `South`. The PDS polar set offers 128, 256, and 512 pixels per degree.

## 3. Configure the integration test

```powershell
$env:MOLA_POLAR_IMG = Resolve-Path ./data/mola/north-128/*.img
$env:MOLA_POLAR_HDR = Resolve-Path ./data/mola/north-128/*.hdr
$env:MOLA_POLAR_HEMISPHERE = 'North'
dotnet test ./tests/Galactic.Mola.RealData.Tests/Galactic.Mola.RealData.Tests.csproj -c Release
```

The test reads dimensions and byte order from the header, validates the file length, samples finite cells, and checks projection round trips. It does not assert a fabricated elevation.

## 4. WinUI demo

Build the solution for x64 to inspect the tile on a desktop machine. Select the IMG and HDR together, then choose a latitude/longitude or render the entire polar raster.

## 5. OpenXR / HoloLens

Build `src/Galactic.OpenXR/Galactic.OpenXR.vcxproj` as `Release|ARM64`, link the static library into the OpenXR host, create the mesh after loading the raster, and call `Render` once per located view between `xrBeginFrame` and `xrEndFrame`.
