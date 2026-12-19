---
title: "Delta encoding"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Lossless data differencing technique that stores sequential differences between consecutive samples or versions rather than raw values."
tags: ["Algorithms", "Compression"]
keywords: ["Delta encoding", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/delta-encoding.png"
    alt: "Delta encoding algorithm thumbnail"
---

**Delta encoding** (or **data differencing**) represents a sequence or target dataset by storing the *differences* (deltas) between consecutive elements or between a base version and a target version, rather than storing every value in full. When adjacent values are strongly correlated, their deltas have much smaller magnitude and lower variance, enabling compact variable-length or entropy coding.

## Numeric Delta Encoding

{{< algo-sim algo="delta-encoding" family="compression" gif="../../algorithms/gifs/delta-encoding.gif" alt="Step-by-step visualization of Delta encoding" >}}

Given a sequence $x_0, x_1, \dots, x_{n-1}$, the first-order delta sequence is:

$$d_i = \begin{cases} x_0 & i = 0 \cr x_i - x_{i-1} & i > 0 \end{cases}$$

For example, $(2, 4, 6, 9, 7)$ becomes $(2, 2, 2, 3, -2)$. Reconstruction is exact via prefix sums:

$$x_i = \sum_{k=0}^{i} d_k = x_{i-1} + d_i$$

### Higher-Order and XOR Deltas

- **Second-order deltas** ("delta-of-deltas"): Applying delta encoding twice maps any linear progression $f(t) = at + b$ to a constant $0$ after the first two terms. This is standard for monotonic timestamps in time-series databases (e.g., Gorilla, InfluxDB).
- **XOR deltas**: For IEEE 754 floating-point values, computing $d_i = x_i \oplus x_{i-1}$ preserves bit-level similarity without rounding error and yields leading/trailing zero runs that compress efficiently.
- **Distance-$k$ deltas**: Computing $x_i - x_{i-k}$ captures periodic correlation, such as interleaved multi-channel audio or RGBA pixel rows.

## Sequence and Binary Differencing

For unstructured files or collections, deltas are classified as:
- **Directed delta**: An edit script of `COPY(offset, length)` and `INSERT(bytes)` commands transforming a source into a target (used by `git` packfiles, VCDIFF/RFC 3284, `bsdiff`, and `rsync` rolling checksums).
- **Symmetric delta**: A reversible representation recording both additions and removals (e.g., unified `diff` patches).

## Complexity and Trade-offs

- **Time and Space**: $O(n)$ time and $O(1)$ auxiliary streaming space for numeric encoding/decoding.
- **Trade-offs**: Delta encoding is **not** a standalone compressor—it is a decorrelating *pre-filter* paired with ZigZag + varint, RLE, or Huffman/LZ coding. On uncorrelated or high-entropy data, deltas can increase value variance and hurt compression.

## C# Implementation

```csharp
using System;

public static class DeltaEncoder
{
    /// <summary>
    /// Encodes an integer sequence using k-th order delta encoding (default k = 1).
    /// </summary>
    public static int[] Encode(ReadOnlySpan<int> input, int order = 1)
    {
        if (order < 1) throw new ArgumentOutOfRangeException(nameof(order));
        int[] buffer = input.ToArray();

        for (int pass = 0; pass < order; pass++)
        {
            for (int i = buffer.Length - 1; i > pass; i--)
            {
                buffer[i] -= buffer[i - 1];
            }
        }

        return buffer;
    }

    /// <summary>
    /// Reconstructs the original integer sequence from k-th order deltas.
    /// </summary>
    public static int[] Decode(ReadOnlySpan<int> deltas, int order = 1)
    {
        if (order < 1) throw new ArgumentOutOfRangeException(nameof(order));
        int[] buffer = deltas.ToArray();

        for (int pass = order - 1; pass >= 0; pass--)
        {
            for (int i = pass + 1; i < buffer.Length; i++)
            {
                buffer[i] += buffer[i - 1];
            }
        }

        return buffer;
    }

    /// <summary>
    /// Computes reversible bitwise XOR deltas for double-precision floating-point series.
    /// </summary>
    public static ulong[] EncodeXor(ReadOnlySpan<double> values)
    {
        ulong[] deltas = new ulong[values.Length];
        ulong prev = 0;
        for (int i = 0; i < values.Length; i++)
        {
            ulong bits = (ulong)BitConverter.DoubleToInt64Bits(values[i]);
            deltas[i] = bits ^ prev;
            prev = bits;
        }
        return deltas;
    }

    public static double[] DecodeXor(ReadOnlySpan<ulong> deltas)
    {
        double[] values = new double[deltas.Length];
        ulong prev = 0;
        for (int i = 0; i < deltas.Length; i++)
        {
            ulong bits = deltas[i] ^ prev;
            values[i] = BitConverter.Int64BitsToDouble((long)bits);
            prev = bits;
        }
        return values;
    }

    public static void Main()
    {
        int[] timestamps = { 1000, 1060, 1120, 1182, 1242, 1302 };
        int[] secondOrder = Encode(timestamps, order: 2);
        int[] restored = Decode(secondOrder, order: 2);

        Console.WriteLine("2nd-order deltas: " + string.Join(", ", secondOrder));
        Console.WriteLine("Restored:         " + string.Join(", ", restored));
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
