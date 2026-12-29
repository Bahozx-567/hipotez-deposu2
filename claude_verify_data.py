#!/usr/bin/env python3
"""Check the 1030-row table: family membership, R, completeness, and monotonicity.

Run from the folder that contains this file:  python3 claude_verify_data.py
Needs only the Python standard library (sympy is not required).
"""
import csv, math, os

ROOT = os.path.dirname(os.path.abspath(__file__))
B = 3233230
LIM = 10**10

def small_primes(limit):
    s = bytearray([1]) * (limit + 1); s[0:2] = b"\x00\x00"
    for i in range(2, int(limit ** 0.5) + 1):
        if s[i]: s[i*i::i] = bytearray(len(s[i*i::i]))
    return [i for i, v in enumerate(s) if v]

PRIMES = small_primes(int(math.isqrt(LIM)) + 1)

def odd_prime_factors(m):
    out = []
    for p in PRIMES:
        if p * p > m: break
        if m % p == 0:
            if p > 2: out.append(p)
            while m % p == 0: m //= p
    if m > 2: out.append(m)
    return out

def S(m):
    r = 1.0
    for p in odd_prime_factors(m): r *= (p - 1) / (p - 2)
    return r

rows = list(csv.DictReader(open(os.path.join(ROOT, "data_family_n_le_1e10_R_gt_1.csv"))))
ns = [int(r["n"]) for r in rows]
print("rows:", len(rows), "distinct:", len(set(ns)), "max n:", max(ns))
print("not in family:", sum(1 for n in ns if n % B or (n // B) % 3 != 2))
print("non-increases (G_current <= G_previous):",
      sum(1 for r in rows if int(r["G_current"]) <= int(r["G_previous"])))
maxdiff = max(abs(S(int(r["n"])) / S(int(r["n"]) - 2) - float(r["R"])) for r in rows)
print("max |R(file) - R(recomputed)|:", maxdiff)

expected = []
j = 0
while B * (3 * j + 2) <= LIM:
    n = B * (3 * j + 2)
    if S(n) / S(n - 2) > 1: expected.append(n)
    j += 1
print("expected family members with R > 1, n <= 1e10:", len(expected))
print("table equals expected set:", set(expected) == set(ns))

rec = list(csv.DictReader(open(os.path.join(ROOT, "data_claude_independent_recount.csv"))))
ok = sum(1 for r in rec if r["G_prev_claude"] == r["G_prev_chatgpt"] and r["G_cur_claude"] == r["G_cur_chatgpt"])
print("independent recount rows matching:", ok, "/", len(rec))
