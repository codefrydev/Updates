---
title: "Unary coding"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Unary coding is a prefix-free, self-synchronizing entropy encoding that represents a natural number n using n ones followed by a terminating zero."
tags: ["Algorithms", "Compression"]
keywords: ["Unary coding", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/unary-coding.png"
    alt: "Unary coding algorithm thumbnail"
---

**Unary coding** (also known as **thermometer coding**) is a prefix-free, self-synchronizing entropy encoding that represents a non-negative integer $n \ge 0$ as $n$ `1` bits followed by a single terminating `0` bit (total length $n + 1$ bits). When encoding strictly positive integers $n \ge 1$, it uses $n - 1$ `1` bits followed by a `0` bit (total length $n$ bits). Swapping `0` and `1` gives an equivalent convention.

| Integer $n$ | Non-negative ($n \ge 0$) | Positive ($n \ge 1$) |
| --- | --- | --- |
| $0$ | `0` | — |
| $1$ | `10` | `0` |
| $2$ | `110` | `10` |
| $3$ | `1110` | `110` |
| $4$ | `11110` | `1110` |

## Mathematical Properties

{{< algo-sim algo="unary-coding" family="compression" gif="../../algorithms/gifs/unary-coding.gif" alt="Step-by-step visualization of Unary coding" >}}

- **Optimality**: For strictly positive integers, unary coding is an optimal symbol-by-symbol prefix code for the dyadic geometric distribution:
  $$
  P(n) = 2^{-n}, \qquad n = 1, 2, 3, \dots
  $$
  More generally, it is optimal among symbol-by-symbol prefix codes for any geometric distribution $P(n) = (k - 1)k^{-n}$ with $k \ge \varphi = \frac{1 + \sqrt{5}}{2} \approx 1.618$, and for any monotonic distribution satisfying:
  $$
  P(n) \ge P(n + 1) + P(n + 2) \qquad \forall n \ge 1
  $$
- **Prefix-Free & Self-Synchronizing**: The terminating `0` acts as an unambiguous delimiter, so codewords can be decoded instantaneously without look-ahead, and a decoder that loses synchronization resynchronizes immediately after the next `0` bit.
- **Limitation**: Codeword length grows **linearly** ($O(n)$) with the integer value, making unary coding inefficient for large integers unless paired with a binary remainder or logarithmic prefix.

## Applications

- **Golomb–Rice Coding**: Encodes the quotient $q = \lfloor n / m \rfloor$ in unary, followed by the remainder in binary.
- **Universal Codes**: Serves as the length prefix in **Elias gamma** and **Elias delta** codes.
- **UTF-8**: The leading byte of a multi-byte UTF-8 character uses a unary prefix (`110...`, `1110...`, `11110...`) to indicate the total byte count of the sequence.

## C# Implementation

```csharp
using System;
using System.Collections.Generic;

public static class UnaryCodec
{
    /// <summary>
    /// Encodes a sequence of non-negative integers (n >= 0) using unary coding
    /// (n ones followed by a terminating zero).
    /// </summary>
    public static byte[] Encode(ReadOnlySpan<int> values)
    {
        var bytes = new List<byte>();
        byte current = 0;
        int bitCount = 0;

        void WriteBit(int bit)
        {
            current = (byte)((current << 1) | (bit & 1));
            if (++bitCount == 8)
            {
                bytes.Add(current);
                current = 0;
                bitCount = 0;
            }
        }

        foreach (int n in values)
        {
            if (n < 0)
                throw new ArgumentOutOfRangeException(nameof(values), "Unary coding requires non-negative integers.");

            for (int i = 0; i < n; i++)
                WriteBit(1);
            WriteBit(0);
        }

        // Pad remaining bits in the final byte with 1s so no spurious 0 delimiter is created.
        if (bitCount > 0)
        {
            int remaining = 8 - bitCount;
            current = (byte)((current << remaining) | ((1 << remaining) - 1));
            bytes.Add(current);
        }

        return bytes.ToArray();
    }

    /// <summary>
    /// Decodes unary-encoded non-negative integers from a byte array.
    /// Trailing 1-padding in the final byte is ignored.
    /// </summary>
    public static int[] Decode(ReadOnlySpan<byte> data)
    {
        var result = new List<int>();
        int ones = 0;

        foreach (byte b in data)
        {
            for (int bitPos = 7; bitPos >= 0; bitPos--)
            {
                int bit = (b >> bitPos) & 1;
                if (bit == 1)
                {
                    ones++;
                }
                else
                {
                    result.Add(ones);
                    ones = 0;
                }
            }
        }

        return result.ToArray();
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
