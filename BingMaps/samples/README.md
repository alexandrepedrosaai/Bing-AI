# MOLA tile loading example

1. Select a maintained MOLA MEGDR topography product from NASA PDS.
2. Download its `.IMG` plus accompanying PDS4 `.xml`, legacy `.lbl`, or ENVI `.hdr` metadata.
3. Read the metadata and provide the exact raster width, height, scale, offset, missing value, row order, and longitude origin.
4. Run the CLI `sample` command to verify known locations before generating tiles.
5. Run the CLI `tile` command to write a 16-bit PGM height tile.

The package intentionally does not guess product geometry. MOLA products exist at multiple resolutions and layouts. This prevents a visually plausible but scientifically incorrect surface.
