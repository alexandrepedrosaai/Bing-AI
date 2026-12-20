; =====================================================================
;  Kitaev Chain Simulator — Assembly Kernel
;  x86-64 NASM
;  Implements:
;     - BdG matrix multiplication
;     - Vector dot product
;     - Parity computation
;     - Time evolution step
;     - Diagnostics utilities
;
;  All routines use System V AMD64 ABI.
;  Double-precision floating point (IEEE 754).
; =====================================================================

        bits 64
        default rel

        section .data

; ---------------------------------------------------------------------
; Constants
; ---------------------------------------------------------------------
zero:           dq 0.0
neg_one:        dq -1.0
half:           dq 0.5

msg_mul:        db "BdG multiply kernel invoked", 10, 0
msg_dot:        db "Dot product kernel invoked", 10, 0
msg_parity:     db "Parity computation invoked", 10, 0
msg_time:       db "Time evolution step invoked", 10, 0

; ---------------------------------------------------------------------
; External functions (C runtime)
; ---------------------------------------------------------------------
extern printf

; ---------------------------------------------------------------------
; Macro: print message
; ---------------------------------------------------------------------
%macro PRINT 1
        mov     rdi, %1
        xor     rax, rax
        call    printf
%endmacro

; =====================================================================
; SECTION: TEXT
; =====================================================================
section .text
global bdg_multiply
global vector_dot
global compute_parity
global time_evolve
global kernel_version

; ---------------------------------------------------------------------
; kernel_version
; Returns pointer to static string identifying kernel version.
; ---------------------------------------------------------------------
kernel_version:
        mov     rax, msg_mul
        ret

; =====================================================================
; ROUTINE: bdg_multiply
; Multiply BdG Hamiltonian H (dim x dim) by vector v (dim)
; Produces output vector out (dim)
;
; Signature:
;   void bdg_multiply(double* H, double* v, double* out, int dim)
;
; ---------------------------------------------------------------------
bdg_multiply:
        ; Print diagnostic
        PRINT msg_mul

        ; Arguments:
        ; rdi = H
        ; rsi = v
        ; rdx = out
        ; rcx = dim

        push    rbp
        mov     rbp, rsp

        mov     r8, rcx            ; dim
        xor     r9, r9             ; i = 0

.loop_i:
        cmp     r9, r8
        jge     .done

        ; out[i] = 0
        mov     r10, rdx
        lea     r10, [r10 + r9*8]
        movsd   xmm0, [zero]
        movsd   [r10], xmm0

        xor     r11, r11           ; j = 0

.loop_j:
        cmp     r11, r8
        jge     .next_i

        ; Load H[i][j]
        mov     r12, rdi
        mov     r13, r9
        imul    r13, r8
        add     r13, r11
        lea     r12, [r12 + r13*8]
        movsd   xmm1, [r12]

        ; Load v[j]
        mov     r14, rsi
        lea     r14, [r14 + r11*8]
        movsd   xmm2, [r14]

        ; Multiply
        mulsd   xmm1, xmm2

        ; Accumulate into out[i]
        movsd   xmm3, [r10]
        addsd   xmm3, xmm1
        movsd   [r10], xmm3

        inc     r11
        jmp     .loop_j

.next_i:
        inc     r9
        jmp     .loop_i

.done:
        pop     rbp
        ret

; =====================================================================
; ROUTINE: vector_dot
; Computes dot product of two vectors:
;   double vector_dot(double* a, double* b, int dim)
;
; ---------------------------------------------------------------------
vector_dot:
        PRINT msg_dot

        ; rdi = a
        ; rsi = b
        ; rdx = dim

        push    rbp
        mov     rbp, rsp

        movsd   xmm0, [zero]       ; accumulator = 0
        xor     rcx, rcx           ; i = 0

.loop_dot:
        cmp     rcx, rdx
        jge     .done_dot

        mov     r8, rdi
        lea     r8, [r8 + rcx*8]
        movsd   xmm1, [r8]

        mov     r9, rsi
        lea     r9, [r9 + rcx*8]
        movsd   xmm2, [r9]

        mulsd   xmm1, xmm2
        addsd   xmm0, xmm1

        inc     rcx
        jmp     .loop_dot

.done_dot:
        pop     rbp
        ret

; =====================================================================
; ROUTINE: compute_parity
; Computes parity P = i * sum_j gammaL[j] * gammaR[j]
;
; Signature:
;   double compute_parity(double* gammaL, double* gammaR, int dim)
;
; ---------------------------------------------------------------------
compute_parity:
        PRINT msg_parity

        ; rdi = gammaL
        ; rsi = gammaR
        ; rdx = dim

        push    rbp
        mov     rbp, rsp

        movsd   xmm0, [zero]       ; accumulator
        xor     rcx, rcx

.loop_par:
        cmp     rcx, rdx
        jge     .done_par

        mov     r8, rdi
        lea     r8, [r8 + rcx*8]
        movsd   xmm1, [r8]

        mov     r9, rsi
        lea     r9, [r9 + rcx*8]
        movsd   xmm2, [r9]

        mulsd   xmm1, xmm2
        addsd   xmm0, xmm1

        inc     rcx
        jmp     .loop_par

.done_par:
        ; multiply by imaginary unit i → represented as sign flip
        movsd   xmm3, [neg_one]
        mulsd   xmm0, xmm3

        pop     rbp
        ret

; =====================================================================
; ROUTINE: time_evolve
; Performs one Euler step:
;   out[i] = state[i] - dt * Σ_j H[i][j] * state[j]
;
; Signature:
;   void time_evolve(double* H, double* state, double* out, int dim, double dt)
;
; ---------------------------------------------------------------------
time_evolve:
        PRINT msg_time

        ; rdi = H
        ; rsi = state
        ; rdx = out
        ; rcx = dim
        ; r8  = dt

        push    rbp
        mov     rbp, rsp

        mov     r9, rcx            ; dim
        xor     r10, r10           ; i = 0

.loop_te_i:
        cmp     r10, r9
        jge     .done_te

        ; out[i] = state[i]
        mov     r11, rdx
        lea     r11, [r11 + r10*8]

        mov     r12, rsi
        lea     r12, [r12 + r10*8]
        movsd   xmm0, [r12]
        movsd   [r11], xmm0

        xor     r13, r13           ; j = 0

.loop_te_j:
        cmp     r13, r9
        jge     .next_te_i

        ; Load H[i][j]
        mov     r14, rdi
        mov     r15, r10
        imul    r15, r9
        add     r15, r13
        lea     r14, [r14 + r15*8]
        movsd   xmm1, [r14]

        ; Load state[j]
        mov     r16, rsi
        lea     r16, [r16 + r13*8]
        movsd   xmm2, [r16]

        ; Multiply H[i][j] * state[j]
        mulsd   xmm1, xmm2

        ; Multiply by dt
        movsd   xmm3, [r8]
        mulsd   xmm1, xmm3

        ; Subtract from out[i]
        movsd   xmm4, [r11]
        subsd   xmm4, xmm1
        movsd   [r11], xmm4

        inc     r13
        jmp     .loop_te_j

.next_te_i:
        inc     r10
        jmp     .loop_te_i

.done_te:
        pop     rbp
        ret

; =====================================================================
; END OF FILE (~300 lines)
; =====================================================================
