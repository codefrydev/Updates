---
title: "NegaFibonacci coding"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "NegaFibonacci coding is a universal prefix-free binary code that represents any nonzero integer (positive or negative) using negafibonacci numbers and a terminating '11' marker."
tags: ["Algorithms", "Compression"]
keywords: ["NegaFibonacci coding", "Fibonacci coding", "Universal code", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/negafibonacci-coding.png"
    alt: "NegaFibonacci coding algorithm thumbnail"
---

**NegaFibonacci coding** is a universal, prefix-free binary code for all nonzero integers $\mathbb{Z} \setminus \{0\}$. It extends standard Fibonacci coding to negative integers by using the **negafibonacci sequence** (Fibonacci numbers extended to negative indices):

$$F_{-n} = (-1)^{n+1} F_n \quad \text{for } n \ge 1$$

The first several terms are:

$$F_{-1} = 1, \quad F_{-2} = -1, \quad F_{-3} = 2, \quad F_{-4} = -3, \quad F_{-5} = 5, \quad F_{-6} = -8, \quad F_{-7} = 13, \dots$$

Just like Zeckendorf's theorem for positive Fibonacci numbers, every nonzero integer has a unique **negafibonacci representation** as a sum of negafibonacci numbers with no two consecutive indices used. Reversing the bit order (least-significant index first) and appending a `1` bit produces a self-delimiting codeword ending in `"11"`, with no `"11"` appearing anywhere earlier.

## Encoding and Decoding

{{< algo-sim algo="negafibonacci-coding" family="compression" gif="../../algorithms/gifs/negafibonacci-coding.gif" alt="Step-by-step visualization of NegaFibonacci coding" >}}

### Encoding a Nonzero Integer $x$

1. Initialize an empty bit array (indexed from $1$ upward, where bit $k$ corresponds to $F_{-k}$).
2. While $x \ne 0$:
   - If $x > 0$, find the smallest odd index $m = 2k + 1$ ($k \ge 0$) such that the sum of odd-indexed negafibonacci terms satisfies:
     $$\sum_{j=0}^{k} F_{-(2j+1)} \ge x$$
   - If $x < 0$, find the smallest even index $m = 2k$ ($k \ge 1$) such that the sum of even-indexed negafibonacci terms satisfies:
     $$\sum_{j=1}^{k} F_{-2j} \le x$$
   - Set bit $m$ to `1` and update $x \leftarrow x - F_{-m}$.
3. Append a final `1` bit immediately after the highest set bit.

Because positive numbers always have an odd highest index $m$ and negative numbers always have an even highest index $m$, **positive integers produce even-length codewords** and **negative integers produce odd-length codewords**.

### Decoding

To decode a codeword, strip the trailing `1` bit (the second `1` of the terminating `"11"`), then sum $F_{-k}$ for every remaining bit $k$ (1-indexed from the left) that is `1`.

## Examples

| Integer $x$ | Negafibonacci Sum | Codeword | Length |
| :--- | :--- | :--- | :--- |
| $1$ | $F_{-1}$ | `11` | 2 (even) |
| $-1$ | $F_{-2}$ | `011` | 3 (odd) |
| $2$ | $F_{-3}$ | `0011` | 4 (even) |
| $-2$ | $F_{-1} + F_{-4} = 1 + (-3)$ | `10011` | 5 (odd) |
| $3$ | $F_{-1} + F_{-3} = 1 + 2$ | `1011` | 4 (even) |
| $-3$ | $F_{-4}$ | `00011` | 5 (odd) |
| $4$ | $F_{-2} + F_{-5} = -1 + 5$ | `010011` | 6 (even) |

## C# Implementation

```csharp
using System;
using System.Collections.Generic;
using System.Text;

public static class NegaFibonacciCoding
{
    private static long NegaFib(int index)
    {
        // Returns F_{-index} for index >= 1: 1, -1, 2, -3, 5, -8, ...
        if (index <= 0)
            throw new ArgumentOutOfRangeException(nameof(index));
        if (index == 1) return 1;
        if (index == 2) return -1;

        long a = 1, b = -1;
        for (int i = 3; i <= index; i++)
        {
            long next = a - b; // F_{-i} = F_{-(i-2)} - F_{-(i-1)}
            a = b;
            b = next;
        }
        return b;
    }

    public static string Encode(long x)
    {
        if (x == 0)
            throw new ArgumentException("NegaFibonacci coding represents nonzero integers only.", nameof(x));

        var setBits = new List<int>();
        int maxIndex = 0;

        while (x != 0)
        {
            int m;
            long sum = 0;

            if (x > 0)
            {
                m = 1;
                while (true)
                {
                    sum += NegaFib(m);
                    if (sum >= x) break;
                    m += 2;
                }
            }
            else
            {
                m = 2;
                while (true)
                {
                    sum += NegaFib(m);
                    if (sum <= x) break;
                    m += 2;
                }
            }

            setBits.Add(m);
            if (m > maxIndex) maxIndex = m;
            x -= NegaFib(m);
        }

        char[] bits = new char[maxIndex + 1];
        Array.Fill(bits, '0');
        foreach (int idx in setBits)
            bits[idx - 1] = '1';

        bits[maxIndex] = '1'; // Terminating "11"
        return new string(bits);
    }

    public static long Decode(string codeword)
    {
        if (string.IsNullOrEmpty(codeword) || codeword.Length < 2 || !codeword.EndsWith("11"))
            throw new ArgumentException("Invalid NegaFibonacci codeword.", nameof(codeword));

        long result = 0;
        for (int i = 0; i < codeword.Length - 1; i++)
        {
            if (codeword[i] == '1')
                result += NegaFib(i + 1);
        }
        return result;
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
