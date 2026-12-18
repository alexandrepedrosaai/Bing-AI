#include <stdint.h>
#include <stdio.h>
#include <inttypes.h>
extern uint64_t zenith_sum_u16(const uint16_t*,unsigned long);
int main(void){const uint16_t values[]={1,2,3,65535};uint64_t actual=zenith_sum_u16(values,4);if(actual!=65541){fprintf(stderr,"unexpected sum: %" PRIu64 "\n",actual);return 1;}puts("AArch64 kernel OK");return 0;}
