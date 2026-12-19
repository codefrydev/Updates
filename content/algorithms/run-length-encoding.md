---
title: "Run-length encoding"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A lossless data compression algorithm that replaces consecutive identical symbols with a single value and a repeat count."
tags: ["Algorithms", "Compression"]
keywords: ["Run-length encoding", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/run-length-encoding.png"
    alt: "Run-length encoding algorithm thumbnail"
---

**Run-length encoding (RLE)** is a lossless data compression technique that replaces consecutive identical symbols—called a **run**—with a `(count, symbol)` pair. For example, the 67-character scanline:

```text
WWWWWWWWWWWWBWWWWWWWWWWWWBBBWWWWWWWWWWWWWWWWWWWWWWWWBWWWWWWWWWWWWWW
```

compresses to:

```text
12W1B12W3B24W1B14W
```

RLE excels on data with long contiguous runs (e.g., monochrome/palette bitmaps, fax scanlines, sparse arrays, or quantized transform coefficients in JPEG) and runs in $O(n)$ time and $O(n)$ space.

---

## Avoiding Expansion on Non-Repeating Data

{{< algo-sim algo="run-length-encoding" family="compression" gif="../../algorithms/gifs/run-length-encoding.gif" alt="Step-by-step visualization of Run-length encoding" >}}

Naive RLE doubles the size of inputs that have no runs (e.g., `ABCD` becomes `1A1B1C1D`). Practical binary formats—such as Apple's **PackBits** or TGA RLE—avoid this by tagging each packet with a 1-byte header $h$:
- **Run packet ($h \ge 128$):** repeat the next single byte $(h - 128) + 3$ times (runs of length $3 \dots 130$).
- **Literal packet ($h < 128$):** copy the next $h + 1$ bytes verbatim (up to $128$ non-repeating bytes).

This bounds worst-case expansion to $\le 1\%$ on incompressible random data while still achieving high compression on long runs.

---

## Complexity & Trade-offs

| Metric | Value | Notes |
| :--- | :--- | :--- |
| **Encoding Time** | $O(n)$ | Single linear pass over input |
| **Decoding Time** | $O(m)$ | Linear in decompressed output length $m$ |
| **Auxiliary Space** | $O(1)$ | Streaming encoder/decoder needs only a small buffer |
| **Best Case** | $O(1)$ output per run | High ratio on uniform regions |
| **Worst Case** | $\sim 2\times$ (naive) / $\sim 1.008\times$ (PackBits) | Occurs on alternating/incompressible bytes |

---

## C# Implementation

Below are both a **string RLE** codec (for symbolic sequences) and a **PackBits-style binary RLE** codec for arbitrary `byte[]` streams.

```csharp
using System;
using System.Collections.Generic;
using System.Text;

public static class RunLengthEncoding
{
    /// <summary>
    /// Encodes a string into "(count, char)" pairs (e.g., "AAABBC" -> "3A2B1C").
    /// </summary>
    public static string EncodeString(string input)
    {
        if (string.IsNullOrEmpty(input)) return string.Empty;

        var sb = new StringBuilder();
        int count = 1;

        for (int i = 1; i <= input.Length; i++)
        {
            if (i < input.Length && input[i] == input[i - 1])
            {
                count++;
            }
            else
            {
                sb.Append(count).Append(input[i - 1]);
                count = 1;
            }
        }

        return sb.ToString();
    }

    /// <summary>
    /// Decodes a count-prefixed RLE string back to the original string.
    /// </summary>
    public static string DecodeString(string encoded)
    {
        if (string.IsNullOrEmpty(encoded)) return string.Empty;

        var sb = new StringBuilder();
        int count = 0;

        foreach (char c in encoded)
        {
            if (char.IsDigit(c))
            {
                count = count * 10 + (c - '0');
            }
            else
            {
                if (count <= 0)
                    throw new FormatException("Expected positive run count before symbol.");
                sb.Append(c, count);
                count = 0;
            }
        }

        if (count != 0)
            throw new FormatException("Trailing count without symbol.");

        return sb.ToString();
    }

    /// <summary>
    /// Binary RLE using literal/run control bytes:
    /// Header 0..127   => copy (header + 1) literal bytes.
    /// Header 128..255 => repeat next byte (header - 128 + 3) times.
    /// </summary>
    public static byte[] EncodeBytes(ReadOnlySpan<byte> input)
    {
        var output = new List<byte>(input.Length);
        int i = 0;

        while (i < input.Length)
        {
            // Check for a run of >= 3 identical bytes
            int runLen = 1;
            while (i + runLen < input.Length && runLen < 130 && input[i + runLen] == input[i])
                runLen++;

            if (runLen >= 3)
            {
                output.Add((byte)(128 + (runLen - 3)));
                output.Add(input[i]);
                i += runLen;
                continue;
            }

            // Collect literal bytes until a run of >= 3 starts or max literal length (128) is reached
            int litStart = i;
            int litLen = 0;
            while (i < input.Length && litLen < 128)
            {
                if (i + 2 < input.Length && input[i] == input[i + 1] && input[i] == input[i + 2])
                    break;
                i++;
                litLen++;
            }

            output.Add((byte)(litLen - 1));
            for (int j = 0; j < litLen; j++)
                output.Add(input[litStart + j]);
        }

        return output.ToArray();
    }

    public static byte[] DecodeBytes(ReadOnlySpan<byte> encoded)
    {
        var output = new List<byte>(encoded.Length * 2);
        int i = 0;

        while (i < encoded.Length)
        {
            byte header = encoded[i++];
            if (header < 128)
            {
                int count = header + 1;
                if (i + count > encoded.Length)
                    throw new FormatException("Truncated literal packet.");
                for (int j = 0; j < count; j++)
                    output.Add(encoded[i++]);
            }
            else
            {
                if (i >= encoded.Length)
                    throw new FormatException("Truncated run packet.");
                int count = (header - 128) + 3;
                byte value = encoded[i++];
                for (int j = 0; j < count; j++)
                    output.Add(value);
            }
        }

        return output.ToArray();
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
