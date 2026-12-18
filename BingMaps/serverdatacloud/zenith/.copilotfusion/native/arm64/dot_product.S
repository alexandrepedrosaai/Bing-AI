// AArch64 GNU assembler calling convention: x0=array a, x1=array b, x2=count, x0=result.
// Inputs: signed 32-bit arrays, output signed 64-bit accumulation.
.text
.global zenith_dot_i32
.type zenith_dot_i32,%function
zenith_dot_i32:
    mov x3, #0
    mov x4, #0
1:  cmp x3, x2
    b.ge 2f
    ldr w5, [x0, x3, lsl #2]
    ldr w6, [x1, x3, lsl #2]
    smaddl x4, w5, w6, x4
    add x3, x3, #1
    b 1b
2:  mov x0, x4
    ret
.size zenith_dot_i32, .-zenith_dot_i32
