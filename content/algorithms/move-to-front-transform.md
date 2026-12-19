---
title: "Move-to-front transform"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "The move-to-front (MTF) transform replaces each symbol with its index in a self-organizing list, converting local symbol repetitions into runs of small integers."
tags: ["Algorithms", "Compression"]
keywords: ["Move-to-front transform", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/move-to-front-transform.png"
    alt: "Move-to-front transform algorithm thumbnail"
---

The **move-to-front (MTF) transform** (independently published as the *book stack* method by Boris Ryabko in 1980 and analyzed by Bentley et al. in 1986) is a reversible data transform that replaces each input symbol with its current 0-based position in a dynamically reordered list of symbols. It does not compress data by itself, but converts local symbol correlation into long runs of `0`s and small integers that entropy coders compress effectively.

## How the Transform Works

{{< algo-sim algo="move-to-front-transform" family="compression" gif="../../algorithms/gifs/move-to-front-transform.gif" alt="Step-by-step visualization of Move-to-front transform" >}}

Assume an ordered alphabet $\Sigma$ of size $k$ (for bytes, $k = 256$ initialized to $[0, 1, \dots, 255]$).

- **Encoding:** For each input symbol $s$:
  1. Find the index $i$ where $s$ currently resides in the list.
  2. Emit $i$ to the output stream.
  3. Move $s$ from index $i$ to index $0$, shifting elements $0 \dots i-1$ right by one position.
- **Decoding:** Maintain the exact same initial list. For each encoded index $i$:
  1. Look up the symbol $s = \text{list}[i]$ and emit $s$.
  2. Move $s$ from index $i$ to index $0$.

### Worked Example

Encoding `"bananaaa"` over the lowercase alphabet `a..z` (initially $0\text{--}25$):

1. `'b'` is at index `1` $\to$ emit `1`, list becomes `bacdef...`
2. `'a'` is now at index `1` $\to$ emit `1`, list becomes `abcdef...`
3. `'n'` is at index `13` $\to$ emit `13`, list becomes `nabcdef...`
4. `'a'` is at index `1` $\to$ emit `1`, list becomes `anbcdef...`
5. `'n'`, `'a'`, `'a'`, `'a'` emit `1, 1, 0, 0`.

Result: `[1, 1, 13, 1, 1, 1, 0, 0]`. Notice how the repeated `'a'`s at the end become `0, 0`.

## Complexity and Applications

- **Time Complexity:** $O(n \cdot k)$ using a flat array of size $k$. For bytes ($k = 256$), this array fits in L1 CPU cache and is very fast in practice. For huge alphabets, a Fenwick tree or balanced BST reduces complexity to $O(n \log k)$.
- **Space Complexity:** $O(k)$ auxiliary space.
- **Role in Compression Pipelines:** Raw English text often *expands* under standalone entropy coding after MTF because rare characters push frequent ones back. However, when applied immediately after the **Burrows–Wheeler Transform (BWT)**—as in **bzip2**—BWT groups identical contexts together, producing strong local correlation that MTF turns into dense clusters of zeros ideal for run-length and Huffman coding.

## C# Implementation

```csharp
using System;

namespace Algorithms.Compression;

public static class MoveToFrontTransform
{
    private const int AlphabetSize = 256;

    public static byte[] Encode(ReadOnlySpan<byte> input)
    {
        Span<byte> table = stackalloc byte[AlphabetSize];
        for (int i = 0; i < AlphabetSize; i++)
            table[i] = (byte)i;

        var output = new byte[input.Length];

        for (int i = 0; i < input.Length; i++)
        {
            byte symbol = input[i];
            int idx = table.IndexOf(symbol);
            output[i] = (byte)idx;

            // Shift elements [0..idx-1] right by 1 and place symbol at front
            if (idx > 0)
            {
                table[..idx].CopyTo(table.Slice(1, idx));
                table[0] = symbol;
            }
        }

        return output;
    }

    public static byte[] Decode(ReadOnlySpan<byte> encoded)
    {
        Span<byte> table = stackalloc byte[AlphabetSize];
        for (int i = 0; i < AlphabetSize; i++)
            table[i] = (byte)i;

        var output = new byte[encoded.Length];

        for (int i = 0; i < encoded.Length; i++)
        {
            int idx = encoded[i];
            byte symbol = table[idx];
            output[i] = symbol;

            if (idx > 0)
            {
                table[..idx].CopyTo(table.Slice(1, idx));
                table[0] = symbol;
            }
        }

        return output;
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
