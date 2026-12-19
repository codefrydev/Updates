---
title: "Elias omega coding"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Recursive, asymptotically optimal universal prefix-free code for positive integers developed by Peter Elias."
tags: ["Algorithms", "Compression"]
keywords: ["Elias omega coding", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/elias-omega-coding.png"
    alt: "Elias omega coding algorithm thumbnail"
---

**Elias omega ($\omega$) coding** is a universal prefix-free code for positive integers $N \ge 1$ developed by Peter Elias. Whereas Elias $\gamma$ encodes the bit-length in unary and Elias $\delta$ encodes it in $\gamma$, Elias $\omega$ **recursively encodes** each length prefix until reaching $1$, achieving asymptotic optimality.

## Encoding & Decoding

{{< algo-sim algo="elias-omega-coding" family="compression" gif="../../algorithms/gifs/elias-omega-coding.gif" alt="Step-by-step visualization of Elias omega coding" >}}

**Encoding a positive integer $N \ge 1$**:
1. Start with a terminating `0` bit at the end of the code.
2. While $N > 1$:
   - Prepend the binary representation of $N$ (at least $2$ bits, always starting with `1`).
   - Set $N \leftarrow (\text{number of bits just prepended}) - 1 = \lfloor \log_2 N \rfloor$.
3. Stop when $N = 1$.

**Decoding**:
1. Initialize $N = 1$.
2. Read the next bit:
   - If it is `0`, stop and return $N$.
   - If it is `1`, read that bit plus the next $N$ bits as an $(N + 1)$-bit binary integer, assign it to $N$, and repeat step 2.

### Example ($N = 16$)
- Start with `0`.
- $N = 16 \to$ prepend `10000` ($5$ bits), new $N = 5 - 1 = 4$.
- $N = 4 \to$ prepend `100` ($3$ bits), new $N = 3 - 1 = 2$.
- $N = 2 \to$ prepend `10` ($2$ bits), new $N = 2 - 1 = 1$.
- Stop. Result: `10 100 10000 0` ($11$ bits).

## Codeword Length & Asymptotic Optimality

Let $f(x) = \lfloor \log_2 x \rfloor$. The code length $B(N)$ satisfies the recurrence:

$$B(1) = 1, \qquad B(N) = 1 + \lfloor \log_2 N \rfloor + B(\lfloor \log_2 N \rfloor) \quad (N \ge 2)$$

Expanding this yields:

$$B(N) = 1 + (1 + \lfloor \log_2 N \rfloor) + (1 + \lfloor \log_2 \lfloor \log_2 N \rfloor \rfloor) + \cdots = \Theta\!\left(\log_2 N + \log_2 \log_2 N + \cdots\right)$$

with at most $\log_2^*(N)$ (iterated logarithm) groups. Because $\sum_{n=1}^\infty 2^{-B(n)} \le 1$ sits right at the boundary of convergence for the Kraft inequality, Elias $\omega$ is **asymptotically optimal** among universal codes: $\lim_{N \to \infty} B(N) / \log_2 N = 1$.

| $N$ | $\omega(N)$ | Length |
| :--- | :--- | :--- |
| $1$ | `0` | $1$ |
| $2$ | `10 0` | $3$ |
| $3$ | `11 0` | $3$ |
| $4$ | `10 100 0` | $6$ |
| $7$ | `10 111 0` | $6$ |
| $8$ | `11 1000 0` | $7$ |
| $16$ | `10 100 10000 0` | $11$ |

- **Trade-off**: For small integers ($N < 16$), $\gamma$ and $\delta$ can match or beat $\omega$ in length and are simpler to decode via lookup tables; for very large integers (e.g., $10^{100}$), $\omega$ has the smallest length-header overhead.

## C# Implementation

```csharp
using System;
using System.Collections.Generic;
using System.Numerics;

public static class EliasOmegaCodec
{
    public static List<bool> Encode(ulong value)
    {
        if (value == 0)
        {
            throw new ArgumentOutOfRangeException(nameof(value), "Elias omega coding requires value >= 1.");
        }

        // Build groups in reverse order, starting with the terminating '0' bit.
        var reversedBits = new List<bool> { false };

        ulong n = value;
        while (n > 1)
        {
            int bitLength = BitOperations.Log2(n) + 1;

            // Append binary bits of n from LSB to MSB so reversing puts MSB first.
            for (int i = 0; i < bitLength; i++)
            {
                reversedBits.Add(((n >> i) & 1UL) != 0);
            }

            n = (ulong)(bitLength - 1);
        }

        reversedBits.Reverse();
        return reversedBits;
    }

    public static ulong Decode(IReadOnlyList<bool> bits, ref int offset)
    {
        ulong n = 1;

        while (true)
        {
            if (offset >= bits.Count)
            {
                throw new FormatException("Unexpected end of stream while decoding Elias omega code.");
            }

            if (!bits[offset])
            {
                offset++; // Consume terminating '0' bit.
                return n;
            }

            // Read (n + 1) bits starting with the '1' bit at offset.
            int groupLength = checked((int)n + 1);
            if (offset + groupLength > bits.Count)
            {
                throw new FormatException("Truncated Elias omega group.");
            }

            ulong nextN = 0;
            for (int i = 0; i < groupLength; i++)
            {
                nextN = (nextN << 1) | (bits[offset++] ? 1UL : 0UL);
            }

            n = nextN;
        }
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
