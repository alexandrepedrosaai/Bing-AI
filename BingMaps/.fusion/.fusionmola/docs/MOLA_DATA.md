# Scientific MOLA data workflow

1. Select a specific NASA PDS Mars Orbiter Laser Altimeter MEGDR product from the authoritative archive.
2. Retrieve the `.img` **and** the matching PDS `.lbl`/PDS4 `.xml` or ENVI `.hdr` metadata.
3. Verify checksum, byte order, sample type, dimensions, byte offset, missing-data sentinel, map projection, pixel origin, datum/reference radius, and calibration units.
4. Translate metadata into `samples/mola-*.example.json`. The example dimensions are placeholders and MUST NOT be treated as authoritative values for a downloaded raster.
5. Run `go run ./cmd/zenith -mode mola -raster /path/file.img -meta /path/product.json -row 0 -col 0` from `go/`.
6. For polar maps: use `PolarStereographic` plus official map origin and resolution; `PixelForPolar` maps projected coordinates to raster pixels. Confirm north/south conventions against the PDS label.
7. Compare samples and extrema with the official product statistics and a known reference point. Preserve raw values and elevation units; apply vertical exaggeration only in the renderer.

Only the raster reader and projection math are implemented. Automated PDS4 XML ingestion, datum conversions and planetary terrain meshes require subsequent validated work. Test files in source are synthetic and clearly labeled.
