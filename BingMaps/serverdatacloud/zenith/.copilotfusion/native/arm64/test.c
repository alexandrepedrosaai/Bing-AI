#include <stdint.h>
#include <stdio.h>
extern int64_t zenith_dot_i32(const int32_t *,const int32_t *,int64_t);
int main(void){int32_t a[]={1,2,-3},b[]={4,5,6};int64_t n=zenith_dot_i32(a,b,3);if(n!=-4){fprintf(stderr,"unexpected dot product: %lld\n",(long long)n);return 1;}puts("ARM64 assembly test passed");return 0;}
