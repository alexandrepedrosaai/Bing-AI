# MOLA MEGDR assumptions

The reader consumes a raw row-major raster of signed 16-bit big-endian samples. A descriptor supplies dimensions and the linear conversion `meters = raw * scale + offset`. Missing values map to null.

The maintained NASA PDS bundle includes image files and detached metadata. Product resolutions and layouts vary, so metadata parsing should be added per selected product family rather than hardcoding one global shape.

The tile generator uses Web Mercator only as an MVP interchange format for map clients. Planetary rendering can later add an equirectangular Mars tiling profile to avoid Mercator's polar cutoff.
