// Reconstructed standalone version of the JavaScript selection used in the session.
// It reproduces the R-based ranking; the C# original_top30 source contains
// the selected targets as constants.
const N = 1000000;
const sieve = new Uint8Array(N + 1);
sieve.fill(1, 2);
for (let p = 2; p*p <= N; p++)
  if (sieve[p]) for (let j=p*p; j<=N; j+=p) sieve[j]=0;
const primes=[];
for (let p=2; p<=N; p++) if (sieve[p]) primes.push(p);
function S(n) {
  let r=1;
  for (const p of primes) {
    if (p*p>n) break;
    if (n%p===0) {
      if (p>2) r*=(p-1)/(p-2);
      while (n%p===0) n/=p;
    }
  }
  if (n>2) r*=(n-1)/(n-2);
  return r;
}
const rows=[];
for (let i=1;;i++) {
  const n=3233230*(3*(i-1)+2);
  if (n>100000000000) break;
  const r=S(n)/S(n-2);
  if (r>1) rows.push({index:i,n,R:r});
}
rows.sort((a,b)=>a.R-b.R);
console.log(JSON.stringify(rows.slice(0,30),null,2));
