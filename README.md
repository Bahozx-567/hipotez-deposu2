# Goldbach counts and the singular-series ratio

Data and code for the note [`goldbach_Hprime_english_note.pdf`](goldbach_Hprime_english_note.pdf). All files are in one folder; file names start with `data_`, `chatgpt_` or `claude_` to show what they are.

**Statement H′.** Let G(m) be the number of pairs of primes p ≤ q with p + q = m, and S(m) = ∏ (p−1)/(p−2) over the distinct odd primes dividing m. For n = 3233230·(3j+2) (3233230 = 2·5·7·11·13·17·19) put R(n) = S(n)/S(n−2). Then:

> if R(n) > 1, then G(n) > G(n−2).

This is **numerical evidence only, not a proof**. The naive statement "G(n) > G(n−2) for all n in the family" is false; counterexamples are in the note (smallest: n = 9386066690, G(n−2) = 28505639 > G(n) = 28235212). H′ was formulated after the counterexamples were found.

## Results

- All 1030 family members with n ≤ 10^10 and R > 1 satisfy G(n) > G(n−2).
- Among the 10309 members with n ≤ 10^11, 10296 have R > 1. The 30 with R closest to 1 all satisfy G(n) > G(n−2). Hardest: n = 29241332120, R = 1.00115, G(n−2) = 79388551, G(n) = 79464319.
- 23 rows (18 of the 1030, 5 of the 30) were recounted with a second, independently written program, and all 23 match. The remaining rows rest on one program's count.

## Files

| File | Content |
|---|---|
| `goldbach_Hprime_english_note.pdf` | The research note |
| `data_family_n_le_1e10_R_gt_1.csv` | 1030 rows: `n, R, G_previous, G_current` |
| `data_family_n_le_1e10_all_1031.csv` | Full output of the 10^10 scan (1031 rows, incl. the one with R < 1) |
| `data_hardest_30_R_closest_to_1.csv` | The 30 hard cases up to 10^11 |
| `data_claude_independent_recount.csv` | 23 rows recounted with the second program |
| `data_verify_two_results.csv`, `data_verify_two_run.log` | Recount of two large cases (n ≈ 7.4·10^10, 9.3·10^10) by a modified copy of the first program (not fully independent) |
| `chatgpt_*.cs`, `chatgpt_*.csproj`, `chatgpt_select_boundary.js`, `chatgpt_README.md` | C# programs that produced the main counts (unmodified) and how to run them |
| `claude_g.c` | Segmented sieve, OpenMP: counts G(n−2) and G(n) |
| `claude_g2.c` | Single-block bit sieve (needs about N/16 bytes of memory) |
| `claude_verify_data.py` | Checks family membership, R, completeness and monotonicity of the 1030-row table (standard library only) |
| `claude_scan_family.py` | Scans all family members n ≤ 10^11 and ranks them by R (needs `sympy`) |

## Reproduce

```
# check the table (seconds)
python3 claude_verify_data.py

# recount a single case (about 1 minute per 10^10 on one core)
gcc -O2 -fopenmp -o g claude_g.c -lm
./g 29241332120
# prints G(n-2), G(n) and their difference

# second implementation; first argument is the sieve limit (>= the largest n)
gcc -O2 -o g2 claude_g2.c
./g2 9386066690 9386066688 9386066690
```

Counts for n around 10^11 take several minutes per number; the C# programs need about 6 GB of memory (see `chatgpt_README.md`).

## Notes on definitions

G counts unordered pairs p ≤ q (so 10 = 3+7 = 5+5 gives G(10) = 2). The prime 2 is not counted separately; for n > 4 it contributes nothing, since n − 2 is even and larger than 2. The test R > 1 in the first C# program is done with exact integer arithmetic; R values in the CSV files are decimal approximations.

## Disclosure

The code and the analysis were developed with the help of AI assistants (Claude and ChatGPT). Counts were cross-checked as described above. No proof is claimed.
