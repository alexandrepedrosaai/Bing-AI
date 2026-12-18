# MOLA scientific data ingestion

This project parses a narrow subset of detached PDS3 labels and raw 16-bit most-significant-byte-first raster files. Files must have exactly `LINES * LINE_SAMPLES * 2` bytes. If the product has embedded labels, row padding, offsets, multiple bands, different projections, or PDS4 XML metadata, convert according to the official product metadata before using this example. `SCALING_FACTOR` and `OFFSET` are applied as `raw * scale + offset`; verify the values **and unit** in the mission-specific label. Missing values are rejected when declared. The polar request takes normalized image-space `u,v`, **not latitude and longitude**. This prevents pretending to implement a mission-specific polar stereographic transform without verified parameters. Do not use the mock route illustrations for navigation or scientific analysis.

## Getting real data
1. Use the official NASA Planetary Data System Geosciences Node MOLA archive to choose a polar raster product.
2. Download the raster alongside its PDS3 `.lbl` or PDS4 `.xml` metadata and product documentation; record product ID, version, checksums and license/usage conditions.
3. Inspect `LINES`, `LINE_SAMPLES`, `SAMPLE_BITS`, `SAMPLE_TYPE`, byte offsets, scaling, nodata and map projection. The example only accepts detached, contiguous 16-bit big-endian data.
4. If needed, use a professionally validated converter to remove prefixes, record padding or embedded labels. Preserve provenance.
5. Set `MOLA_IMG` and `MOLA_LBL`; run `go test ./...` and then query `/v1/mola/sample?u=.5&v=.5`.

The sample label in `testdata` describes only a tiny synthetic test raster, not a NASA image. Never claim it is official mission metadata.
