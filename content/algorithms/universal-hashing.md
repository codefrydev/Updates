---
title: "Universal hashing"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Randomized hash function families that guarantee low expected collision rates even against adversarial inputs."
tags: ["Algorithms", "Data Structures"]
keywords: ["Universal hashing", "Algorithms", "Data Structures"]
cover:
    image: "algorithms/covers/universal-hashing.png"
    alt: "Universal hashing algorithm thumbnail"
---

**Universal hashing** is a randomized technique that selects a hash function $h$ uniformly at random from a carefully designed family $\mathcal{H}$ of hash functions mapping a universe $U$ into $m$ bins $[m] = \{0, 1, \dots, m - 1\}$. By choosing the hash function at runtime rather than fixing a single deterministic function, universal hashing prevents an adversary from crafting a worst-case input set $S \subseteq U$ where all keys collide in the same bin.

## Definitions and Properties

{{< algo-sim algo="universal-hashing" family="numerical" gif="../../algorithms/gifs/universal-hashing.gif" alt="Step-by-step visualization of Universal hashing" >}}

A family $\mathcal{H} = \{h : U \to [m]\}$ is **universal** if for every pair of distinct keys $x, y \in U$ ($x \neq y$), the probability of a collision when $h$ is drawn uniformly at random from $\mathcal{H}$ is at most $1/m$:

$$\Pr_{h \in \mathcal{H}}[h(x) = h(y)] \le \frac{1}{m}.$$

Common relaxations and strengthenings include:

- **$\epsilon$-Almost Universal ($\epsilon$-AU):** $\Pr_{h \in \mathcal{H}}[h(x) = h(y)] \le \epsilon$ for all $x \neq y$ (for example, $2/m$-almost universal).
- **Uniform Difference Property:** $h(x) - h(y) \pmod{m}$ is uniformly distributed over $[m]$ for all $x \neq y$ (or $h(x) \oplus h(y)$ when $m = 2^M$ for XOR-universality).
- **Strong Universality (Pairwise Independence):** For all $x \neq y$ and all $z_1, z_2 \in [m]$,
  $$\Pr_{h \in \mathcal{H}}[h(x) = z_1 \land h(y) = z_2] = \frac{1}{m^2}.$$
  Strong universality implies uniformity ($\Pr[h(x) = z] = 1/m$) and preserves universality when truncating to least-significant bits.

## Mathematical Guarantees

For any fixed dataset $S \subseteq U$ of size $n = \lvert S \rvert$ chosen independently of the random choice of $h \in \mathcal{H}$:

1. **Expected bucket size:** For any key $x \in S$, the expected number of other keys colliding with $x$ is at most $(n - 1)/m$, yielding $O(1 + n/m)$ expected lookup time in chained hash tables.
2. **Expected total collisions:** The expected number of colliding pairs $\{x, y\} \subseteq S$ is at most
   $$\binom{n}{2} \frac{1}{m} = \frac{n(n - 1)}{2m}.$$
   If $m \ge n^2$, there are zero collisions with probability at least $1/2$ (the foundation of **FKS perfect hashing**).
3. **Rehashing:** If an algorithm detects too many collisions, drawing a fresh $h \in \mathcal{H}$ succeeds in $O(1)$ expected trials.

## Common Constructions

### 1. Carter–Wegman Prime Modular Hashing (Integers)

Pick a prime $p \ge \lvert U \rvert$ and choose $a \in \{1, \dots, p - 1\}$ and $b \in \{0, \dots, p - 1\}$ uniformly at random:

$$h_{a, b}(x) = ((ax + b) \bmod p) \bmod m.$$

This family is universal: for $x \neq y$, $(x - y)^{-1} \bmod p$ exists, leaving at most $\lfloor (p - 1)/m \rfloor$ choices of $a$ that produce a collision out of $p - 1$ possible values.

### 2. Dietzfelbinger Multiply-Shift (Power-of-Two Bins)

When $m = 2^M$ and keys fit in a $w$-bit machine word, choose a random odd $w$-bit integer $a \in \{1, 3, \dots, 2^w - 1\}$:

$$h_a(x) = (a \cdot x \bmod 2^w) \gg (w - M).$$

Multiply-shift avoids integer division entirely and is $2/m$-almost universal. Using $2w$-bit arithmetic with $h_{a, b}(x) = ((ax + b) \bmod 2^{w+M}) \gg w$ achieves true $1/m$-universality.

### 3. Polynomial Hashing (Strings and Variable-Length Sequences)

Treat a sequence $\bar{x} = (x_0, x_1, \dots, x_{\ell-1})$ with $x_i \in [u]$ as coefficients of a polynomial modulo a large prime $p \ge \max(u, m)$ (often a Mersenne prime such as $p = 2^{61} - 1$ for fast modular reduction):

$$h_a(\bar{x}) = \left(\sum_{i=0}^{\ell-1} x_i \cdot a^{\ell - 1 - i}\right) \bmod p.$$

Two distinct strings of length at most $\ell$ collide with probability at most $\ell / p$ before applying a final universal integer hash from $[p]$ to $[m]$.

## C# Implementation

```csharp
using System;
using System.Security.Cryptography;

public static class UniversalHashing
{
    private const ulong Mersenne61 = (1UL << 61) - 1;

    /// <summary>
    /// Dietzfelbinger multiply-shift hash for 64-bit integers into 2^M bins.
    /// 2/m-almost universal; uses no division.
    /// </summary>
    public sealed class MultiplyShift64
    {
        private readonly ulong _a;
        private readonly int _shift;

        public MultiplyShift64(int outputBits, ulong? seed = null)
        {
            if (outputBits is < 1 or > 64)
                throw new ArgumentOutOfRangeException(nameof(outputBits));

            _shift = 64 - outputBits;
            ulong raw = seed ?? NextRandomUInt64();
            _a = raw | 1UL; // Must be odd
        }

        public uint Hash(ulong x) => (uint)((_a * x) >> _shift);
    }

    /// <summary>
    /// Carter-Wegman universal integer hash: ((a * x + b) mod p) mod m
    /// using p = 2^61 - 1.
    /// </summary>
    public sealed class CarterWegman61
    {
        private readonly ulong _a;
        private readonly ulong _b;
        private readonly ulong _m;

        public CarterWegman61(ulong numBins)
        {
            if (numBins == 0)
                throw new ArgumentOutOfRangeException(nameof(numBins));

            _m = numBins;
            _a = 1 + (NextRandomUInt64() % (Mersenne61 - 1));
            _b = NextRandomUInt64() % Mersenne61;
        }

        public ulong Hash(ulong x)
        {
            ulong ax = MulMod61(_a, x % Mersenne61);
            ulong sum = AddMod61(ax, _b);
            return sum % _m;
        }
    }

    /// <summary>
    /// Polynomial rolling hash over GF(2^61 - 1) for byte spans.
    /// </summary>
    public sealed class PolynomialStringHash
    {
        private readonly ulong _base;

        public PolynomialStringHash()
        {
            _base = 257 + (NextRandomUInt64() % (Mersenne61 - 258));
        }

        public ulong Hash(ReadOnlySpan<byte> data)
        {
            ulong acc = 0;
            foreach (byte b in data)
            {
                acc = AddMod61(MulMod61(acc, _base), b + 1UL);
            }
            return acc;
        }
    }

    private static ulong AddMod61(ulong a, ulong b)
    {
        ulong s = a + b;
        return s >= Mersenne61 ? s - Mersenne61 : s;
    }

    private static ulong MulMod61(ulong a, ulong b)
    {
        UInt128 prod = (UInt128)a * b;
        ulong lo = (ulong)(prod & Mersenne61);
        ulong hi = (ulong)(prod >> 61);
        return AddMod61(lo, hi);
    }

    private static ulong NextRandomUInt64()
    {
        Span<byte> bytes = stackalloc byte[8];
        RandomNumberGenerator.Fill(bytes);
        return BitConverter.ToUInt64(bytes);
    }
}
```

## Applications and Trade-offs

- **Hash Tables & Cuckoo Hashing:** Protects against hash-flooding denial-of-service attacks where malicious keys are chosen to degrade lookup time to $O(n)$.
- **Message Authentication Codes (MACs):** Algorithms such as Poly1305 and UMAC combine universal hashing with a cryptographic nonce/cipher for high-throughput authentication.
- **Trade-off:** Universal hashing provides probabilistic guarantees against *oblivious* adversaries (who do not observe the random seed). If the seed leaks or is fixed deterministically, an adversary can again construct colliding inputs.

## Related Guide

- [Data Structures Algorithms]({{< relref "searching-trees-and-data-structures" >}})
