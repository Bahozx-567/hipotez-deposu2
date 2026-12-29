#include <stdio.h>
#include <stdlib.h>
#include <string.h>
typedef unsigned long long u64;
// bit i of array = odd number 2i+1 is composite
static unsigned char *bits;
#define GET(x) ((bits[(x)>>4]>>(((x)>>1)&7))&1)   /* x odd */
#define SET(x) (bits[(x)>>4]|=1<<(((x)>>1)&7))
int main(int c,char**v){
  u64 N=strtoull(v[1],0,10); // sieve up to N
  u64 sz=N/16+2; bits=calloc(sz,1); if(!bits){puts("nomem");return 1;}
  for(u64 i=3;i*i<=N;i+=2) if(!GET(i)) for(u64 j=i*i;j<=N;j+=2*i) SET(j);
  for(int k=1;k<c-1+1&&k<c;k++){} 
  for(int a=2;a<c;a++){
    u64 m=strtoull(v[a],0,10); u64 cnt=0;
    if(m-2>=2){ u64 q=m-2; int pr=1; if(q%2==0&&q!=2)pr=0; if(pr&&q>2)pr=!GET(q); if(q<2)pr=0; if(q%2==0&&q>2)pr=0; cnt+=pr;}  // p=2
    for(u64 p=3;p<=m/2;p+=2){ if(GET(p))continue; u64 q=m-p; if(!GET(q))cnt++; }
    printf("m=%llu G=%llu\n",m,cnt);
  }
}
