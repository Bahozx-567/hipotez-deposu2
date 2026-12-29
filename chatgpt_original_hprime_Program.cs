using System.Numerics;
using System.Diagnostics;
var sw=Stopwatch.StartNew();
long max=10000000000L;
int words=checked((int)(((max>>1)+64)/64));
Console.Error.WriteLine($"Max {max}, words {words}, two arrays {words*16L/1024/1024} MiB; available {GC.GetGCMemoryInfo().TotalAvailableMemoryBytes/1024/1024} MiB");
ulong[] prime=new ulong[words];
Array.Fill(prime,ulong.MaxValue);
void Clear(long i)=>prime[(int)(i>>6)]&=~(1UL<<(int)(i&63));
bool IsPrime(long n)=>(prime[(int)((n>>1)>>6)]&(1UL<<(int)((n>>1)&63)))!=0;
Clear(0);
for(long p=3;p*p<=max;p+=2)if(IsPrime(p)){
 long step=p;
 for(long i=(p*p)>>1;i<=max/2;i+=step)Clear(i);
}
Console.Error.WriteLine($"Sieve {sw.Elapsed}");
static ulong Reverse(ulong x){
 x=((x>>1)&0x5555555555555555UL)|((x&0x5555555555555555UL)<<1);
 x=((x>>2)&0x3333333333333333UL)|((x&0x3333333333333333UL)<<2);
 x=((x>>4)&0x0F0F0F0F0F0F0F0FUL)|((x&0x0F0F0F0F0F0F0F0FUL)<<4);
 x=((x>>8)&0x00FF00FF00FF00FFUL)|((x&0x00FF00FF00FF00FFUL)<<8);
 x=((x>>16)&0x0000FFFF0000FFFFUL)|((x&0x0000FFFF0000FFFFUL)<<16);
 return (x>>32)|(x<<32);
}
ulong[] rev=new ulong[words];
for(int i=0;i<words;i++)rev[i]=Reverse(prime[i]);
long Pairs(long n){
 long t=n/2-1,end=t/2;int h=(int)(t>>6),r=(int)(t&63),shift=63-r;
 int last=(int)(end>>6),tail=(int)(end&63);
 ulong mask=tail==63?ulong.MaxValue:(1UL<<(tail+1))-1;
 long total=0;
 if(shift==0){
  for(int w=0;w<last;w++)total+=BitOperations.PopCount(prime[w]&rev[h-w]);
  total+=BitOperations.PopCount(prime[last]&rev[h-last]&mask);
 } else {
  for(int w=0;w<last;w++){
   int j=h-w;ulong v=(rev[j]>>shift)|(rev[j-1]<<(64-shift));
   total+=BitOperations.PopCount(prime[w]&v);
  }
  int jlast=h-last;ulong vLast=(rev[jlast]>>shift)|(rev[jlast-1]<<(64-shift));
  total+=BitOperations.PopCount(prime[last]&vLast&mask);
 }
 return total;
}
Console.Error.WriteLine($"Reverse {sw.Elapsed}");
var small=new List<int>{2};
for(int p=3;(long)p*p<=max;p+=2)if(IsPrime(p))small.Add(p);
(BigInteger a,BigInteger b) FactorS(long m){
 BigInteger a=1,b=1;
 foreach(int p in small){
  if((long)p*p>m)break;
  if(m%p==0){if(p>2){a*=p-1;b*=p-2;}while(m%p==0)m/=p;}
 }
 if(m>2){a*=m-1;b*=m-2;}
 return (a,b);
}
int eligible=0,positive=0,negative=0,fail=0,notEligible=0;
double minMargin=double.PositiveInfinity;long minN=0;
using var csv=new StreamWriter(args.Length>0?args[0]:"results.csv");
csv.WriteLine("index,n,R,R_gt_1,G_previous,G_current,change");
for(int i=0;;i++){
 long n=3233230L*(2+3L*i);if(n>max)break;
 var x=FactorS(n);var y=FactorS(n-2);
 BigInteger num=x.a*y.b,den=x.b*y.a;
 bool condition=num>den;double ratio=(double)num/(double)den;
 long a=Pairs(n-2),b=Pairs(n),delta=b-a;
 if(condition){
  eligible++;
  if(ratio-1<minMargin){minMargin=ratio-1;minN=n;}
  if(delta>0)positive++;else {fail++;if(fail<=20)Console.WriteLine($"FAIL index {i+1} n {n} R {ratio:R} {a} -> {b}");}
 }else notEligible++;
 csv.WriteLine($"{i+1},{n},{ratio.ToString("R",System.Globalization.CultureInfo.InvariantCulture)},{(condition?1:0)},{a},{b},{delta}");
 if(i%200==199)Console.Error.WriteLine($"Checked {i+1}, {sw.Elapsed}");
}
Console.WriteLine($"Eligible {eligible}; increases {positive}; failures {fail}; excluded {notEligible}; min R-1 {minMargin:R} at {minN}; elapsed {sw.Elapsed}");
