// AArch64 Linux ABI: uint64_t zenith_sum_u16(const uint16_t* data, size_t count)
// Example numeric kernel, not a MOLA elevation calibration substitute.
.text
.global zenith_sum_u16
.type zenith_sum_u16,%function
zenith_sum_u16:
 mov x2, #0
 cbz x1, 2f
1:
 ldrh w3, [x0], #2
 add x2, x2, x3
 subs x1, x1, #1
 b.ne 1b
2:
 mov x0, x2
 ret
