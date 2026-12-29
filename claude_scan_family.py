"""Scan the family n = 3233230*(3j+2) <= 1e11, compute R(n), list the 13 with R<1 and the hardest R>1."""
import sympy  # pip install sympy
def S(m):
    r=1.0
    for p in sympy.factorint(m):
        if p>2: r*=(p-1)/(p-2)
    return r
B=3233230; LIM=10**11
rows=[]
j=0
while B*(3*j+2)<=LIM:
    n=B*(3*j+2); rows.append((S(n)/S(n-2),j+1,n)); j+=1
print("family members n <= 1e11:",len(rows))
print("R < 1:",sum(1 for r in rows if r[0]<1))
hard=sorted(r for r in rows if r[0]>=1)
print("hardest 12 with R >= 1 (R, No, n):")
for r in hard[:12]: print(round(r[0],5),r[1],r[2])
import json; json.dump(hard[:40],open("hard.json","w"))
