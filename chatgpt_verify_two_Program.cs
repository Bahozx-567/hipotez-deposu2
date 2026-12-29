using System.Numerics;
using System.Diagnostics;
var sw=Stopwatch.StartNew();
long max=93492078680L;
int words=checked((int)(((max>>1)+64)/64));
Console.Error.WriteLine($"Max {max}, words {words}, two arrays {words*16L/1024/1024} MiB; available {GC.GetGCMemoryInfo().TotalAvailableMemoryBytes/1024/1024} MiB");
ulong[] prime=new ulong[words];
// Pre-sieve odd multiples of 3, 5, 7, 11 and 13 using a repeating wheel.
int[] wheelPrimes={3,5,7,11,13};
ulong[] wheel=new ulong[15015];
for(int w=0;w<wheel.Length;w++){
 ulong v=0;
 for(int b=0;b<64;b++){
  int n=2*(64*w+b)+1;bool ok=true;
  foreach(int p in wheelPrimes)if(n%p==0){ok=false;break;}
  if(ok)v|=1UL<<b;
 }
 wheel[w]=v;
}
for(int w=0;w<prime.Length;w+=wheel.Length)
 Array.Copy(wheel,0,prime,w,Math.Min(wheel.Length,prime.Length-w));
foreach(int p in wheelPrimes)if(p<=max)prime[(p>>1)>>6]|=1UL<<((p>>1)&63);
void Clear(long i)=>prime[(int)(i>>6)]&=~(1UL<<(int)(i&63));
bool IsPrime(long n)=>(prime[(int)((n>>1)>>6)]&(1UL<<(int)((n>>1)&63)))!=0;
Clear(0);
for(long p=17;p*p<=max;p+=2)if(IsPrime(p)){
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


long Pairs(long n){
 long t=n/2-1,end=t/2;int h=(int)(t>>6),r=(int)(t&63),shift=63-r;
 int last=(int)(end>>6),tail=(int)(end&63);
 ulong mask=tail==63?ulong.MaxValue:(1UL<<(tail+1))-1;
 long total=0;
 if(shift==0){
  for(int w=0;w<last;w++)total+=BitOperations.PopCount(prime[w]&Reverse(prime[h-w]));
  total+=BitOperations.PopCount(prime[last]&Reverse(prime[h-last])&mask);
 } else {
  for(int w=0;w<last;w++){
   int j=h-w;ulong v=(Reverse(prime[j])>>shift)|(Reverse(prime[j-1])<<(64-shift));
   total+=BitOperations.PopCount(prime[w]&v);
  }
  int jlast=h-last;ulong vLast=(Reverse(prime[jlast])>>shift)|(Reverse(prime[jlast-1])<<(64-shift));
  total+=BitOperations.PopCount(prime[last]&vLast&mask);
 }
 return total;
}
Console.Error.WriteLine($"Reverse {sw.Elapsed}");
var targets=new (int index,long n,double r)[]{(3015,29241332120L,1.0011541383873586),(3636,35264839610L,1.0034198571399511),(1589,15409574180L,1.0044590450561077),(5154,49988969030L,1.0062889455958006),(4441,43073090060L,1.0070730357033115),(7638,74082998990L,1.0073817913881837),(9639,93492078680L,1.0074835399610882),(7293,70736605940L,1.0080742965031102),(6304,61143612530L,1.0081227886387383),(8972,87022385450L,1.0085147668544865),(6971,67613305760L,1.0088424125852058),(4970,48204226070L,1.0092172251743889),(4303,41734532840L,1.0102661389325893),(9987,96867570800L,1.0105952525735347),(6580,63820726970L,1.0106099968805908),(8719,84568363880L,1.0125490531535428),(8121,78767949260L,1.0128906520988401),(9363,90814964240L,1.0132221094833167),(5637,54673919300L,1.0146164077198563),(2716,26341124810L,1.0151476317919128),(2624,25448753330L,1.0159867617116234),(3475,33703189520L,1.0163429198515401),(7730,74975370470L,1.0164105723684695),(2118,20540710190L,1.0164863901218870),(2279,22102360280L,1.0165579588719524),(7076,68631773210L,1.0165919196453730),(6051,58689590960L,1.0166881749100332),(1773,17194317140L,1.0167484957605919),(5177,50212061900L,1.0170220717030058),(3659,35487932480L,1.0188160475380095)};
using var csv=new StreamWriter(args.Length>0?args[0]:"boundary.csv");
csv.WriteLine("index,n,R,G_previous,G_current,change");
int up=0,fail=0;
foreach(var t in targets.Where(t=>t.index==7638 || t.index==9639)){
 long a=Pairs(t.n-2),b=Pairs(t.n),d=b-a;
 if(d>0)up++;else fail++;
 csv.WriteLine($"{t.index},{t.n},{t.r.ToString("R",System.Globalization.CultureInfo.InvariantCulture)},{a},{b},{d}");
 Console.Error.WriteLine($"Index {t.index}: {a} -> {b}, delta {d}, {sw.Elapsed}");
}
Console.WriteLine($"Total {targets.Count(t=>t.index==7638 || t.index==9639)}; up {up}; nonincrease {fail}; elapsed {sw.Elapsed}");


