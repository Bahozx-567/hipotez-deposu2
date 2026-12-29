#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <math.h>
#include <omp.h>
typedef unsigned long long u64;
static unsigned *bp; static int nbp;
static void seg(u64 lo, u64 cnt, unsigned char*a){ // odd numbers lo(odd), lo+2,... cnt of them
  memset(a,1,cnt); u64 hi=lo+2*cnt;
  for(int k=0;k<nbp;k++){u64 p=bp[k]; if(p*p>=hi)break;
    u64 s=p*p; if(s<lo){s=((lo+p-1)/p)*p; if(!(s&1))s+=p;}
    for(;s<hi;s+=2*p)a[(s-lo)/2]=0;}
  if(lo==1)a[0]=0;
}
u64 G(u64 m){
  u64 half=m/2; u64 SEG=1<<22; u64 total=0;
  u64 nseg=(half+SEG*2)/(SEG*2)+1;
  #pragma omp parallel reduction(+:total)
  {
    unsigned char*A=malloc(SEG),*B=malloc(SEG);
    #pragma omp for schedule(dynamic)
    for(long long s=0;s<(long long)nseg;s++){
      u64 lo=1+ (u64)s*SEG*2; if(lo>half)continue;
      u64 hi=lo+2*SEG; if(hi>half+1)hi=half+1|1; // p<=half
      u64 cnt=(hi-lo+1)/2; if(lo+2*(cnt-1)>half)cnt--; if(!cnt)continue;
      u64 plast=lo+2*(cnt-1);
      // q = m-p, p increasing -> q decreasing; q range [m-plast, m-lo], odd
      u64 qlo=m-plast;
      seg(lo,cnt,A); seg(qlo,cnt,B);
      for(u64 i=0;i<cnt;i++) if(A[i]&&B[cnt-1-i])total++;
    }
    free(A);free(B);
  }
  // p=2
  u64 q=m-2; int pr=q>1; for(u64 d=2;d*d<=q&&pr;d++)if(q%d==0)pr=0; if(pr)total++;
  return total;
}
int main(int c,char**v){
  u64 n=strtoull(v[1],0,10); u64 L=(u64)sqrt((double)n)+10;
  char*s=calloc(L+1,1); bp=malloc(sizeof(unsigned)*L); nbp=0;
  for(u64 i=3;i<=L;i+=2)if(!s[i]){bp[nbp++]=i;for(u64 j=i*i;j<=L;j+=2*i)s[j]=1;}
  u64 a=G(n-2),b=G(n);
  printf("n=%llu G(n-2)=%llu G(n)=%llu diff=%lld ratio=%.5f\n",n,a,b,(long long)b-(long long)a,(double)b/a);
}
