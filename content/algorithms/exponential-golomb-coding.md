---
title: "Exponential-Golomb coding"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A parameterized universal prefix code for nonnegative and signed integers, widely used in H.264/AVC and H.265/HEVC video standards."
tags: ["Algorithms", "Compression"]
keywords: ["Exponential-Golomb coding", "Algorithms", "Compression", "Universal code", "Video coding"]
cover:
    image: "algorithms/covers/exponential-golomb-coding.png"
    alt: "Exponential-Golomb coding algorithm thumbnail"
---

**Exponential-Golomb coding** (Exp-Golomb) is a universal prefix-free code for nonnegative integers. It is equivalent to Elias gamma coding applied to $x + 1$, which shifts the domain to include $0$ while preserving simple bit-level encoding and decoding.

## Order-0 Unsigned Encoding

{{< algo-sim algo="exponential-golomb-coding" family="compression" gif="../../algorithms/gifs/exponential-golomb-coding.gif" alt="Step-by-step visualization of Exponential-Golomb coding" >}}

To encode a nonnegative integer $x \ge 0$ in order-$0$ Exp-Golomb:

1. Compute $x + 1$ and write it in binary using $m = \lfloor \log_2(x + 1) \rfloor + 1$ bits.
2. Prepend $m - 1$ leading `0` bits.

The resulting codeword has total length $2\lfloor \log_2(x + 1) \rfloor + 1$ bits. To decode, count the $z$ leading `0` bits up to the first `1` bit, read the next $z$ bits to form the $(z+1)$-bit integer $v$, and return $v - 1$.

| $x$ | $x + 1$ (binary) | Leading zeros | Order-0 Codeword |
| :--- | :--- | :--- | :--- |
| $0$ | `1` | $0$ | `1` |
| $1$ | `10` | $1$ | `010` |
| $2$ | `11` | $1$ | `011` |
| $3$ | `100` | $2$ | `00100` |
| $4$ | `101` | $2$ | `00101` |
| $7$ | `1000` | $3$ | `0001000` |

## Signed Mapping

Video standards such as H.264/MPEG-4 AVC and H.265/HEVC use signed Exp-Golomb (`se(v)`) by folding signed integers $x \in \mathbb{Z}$ onto nonnegative indices $u(x) \ge 0$ before encoding:

$$
u(x) = \begin{cases}
2x - 1, & x > 0 \cr
-2x, & x \le 0
\end{cases}
$$

This maps $0 \mapsto 0$, $1 \mapsto 1$, $-1 \mapsto 2$, $2 \mapsto 3$, $-2 \mapsto 4$, and so on, keeping small-magnitude values short.

## Generalization to Order $k$

When larger integers are common, an order-$k$ Exp-Golomb code ($k \ge 0$) trades slightly longer codes for $0$ in exchange for shorter codes on larger values:

1. Encode $\lfloor x / 2^k \rfloor$ using order-$0$ Exp-Golomb.
2. Append the $k$ least significant bits of $x$ ($x \bmod 2^k$) in fixed-width binary.

Equivalently, encode $x + 2^k - 1$ using order-$0$ Exp-Golomb and strip $k$ leading zero bits.

## Properties

- **Prefix-free and self-delimiting**: Decoding requires no external length header.
- **Asymptotic efficiency**: Codeword length grows as $2 \log_2 x + O(1)$, making it suitable for unbounded integers with roughly geometric or heavy-tailed distributions.
- **Fast hardware/software decoding**: Requires only a count-leading-zeros (`CLZ`) instruction and a bit shift.

## C# Implementation

```csharp
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class ExpGolombCodec
{
    public static string EncodeUnsigned(uint value, int k = 0)
    {
        if (k < 0 || k > 30) throw new ArgumentOutOfRangeException(nameof(k));

        uint q = value >> k;
        uint r = value & ((1u << k) - 1);

        uint shifted = q + 1;
        int m = 32 - BitOperations.LeadingZeroCount(shifted);
        var sb = new StringBuilder();

        sb.Append('0', m - 1);
        sb.Append(Convert.ToString(shifted, 2));
        if (k > 0)
        {
            sb.Append(Convert.ToString(r, 2).PadLeft(k, '0'));
        }
        return sb.ToString();
    }

    public static uint DecodeUnsigned(string bits, ref int offset, int k = 0)
    {
        if (k < 0 || k > 30) throw new ArgumentOutOfRangeException(nameof(k));

        int leadingZeros = 0;
        while (offset < bits.Length && bits[offset] == '0')
        {
            leadingZeros++;
            offset++;
        }

        if (offset + leadingZeros >= bits.Length)
        {
            throw new FormatException("Truncated Exp-Golomb codeword.");
        }

        uint shifted = 0;
        for (int i = 0; i <= leadingZeros; i++)
        {
            shifted = (shifted << 1) | (uint)(bits[offset++] - '0');
        }

        uint q = shifted - 1;
        uint r = 0;
        for (int i = 0; i < k; i++)
        {
            if (offset >= bits.Length) throw new FormatException("Truncated remainder bits.");
            r = (r << 1) | (uint)(bits[offset++] - '0');
        }

        return (q << k) | r;
    }

    public static string EncodeSigned(int value, int k = 0)
    {
        uint mapped = value > 0
            ? (uint)(2 * value - 1)
            : (uint)(-2 * (long)value);
        return EncodeUnsigned(mapped, k);
    }

    public static int DecodeSigned(string bits, ref int offset, int k = 0)
    {
        uint u = DecodeUnsigned(bits, ref offset, k);
        if (u == 0) return 0;
        return (u & 1) == 1 ? (int)((u + 1) / 2) : -(int)(u / 2);
    }

    public static void Main()
    {
        int[] samples = { 0, 1, -1, 2, -2, 7, -15 };
        var stream = new StringBuilder();
        foreach (int s in samples)
        {
            string code = EncodeSigned(s, k: 0);
            Console.WriteLine($"{s,4} -> {code}");
            stream.Append(code);
        }

        int pos = 0;
        string bitstream = stream.ToString();
        var decoded = new List<int>();
        while (pos < bitstream.Length)
        {
            decoded.Add(DecodeSigned(bitstream, ref pos, k: 0));
        }
        Console.WriteLine($"Decoded: [{string.Join(", ", decoded)}]");
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
