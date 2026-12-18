// AArch64 example for educational build validation only.
.text
.global fusion_atomic_add
fusion_atomic_add:
1: ldaxr w2, [x0]
   add w2, w2, w1
   stlxr w3, w2, [x0]
   cbnz w3, 1b
   mov w0, w2
   ret
