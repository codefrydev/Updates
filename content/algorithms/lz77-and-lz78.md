---
title: "LZ77 and LZ78"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "The two foundational dictionary-based lossless compression algorithms by Abraham Lempel and Jacob Ziv."
tags: ["Algorithms", "Compression"]
keywords: ["LZ77", "LZ78", "Lempel-Ziv", "Dictionary compression", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/lz77-and-lz78.png"
    alt: "LZ77 and LZ78 algorithm thumbnail"
---

**LZ77** (1977) and **LZ78** (1978), published by Abraham Lempel and Jacob Ziv, are the two foundational dictionary-based lossless compression algorithms. Almost all modern general-purpose compressors—including DEFLATE (ZIP/gzip/PNG), LZSS, LZ4, Zstandard, LZMA, and LZW—descend from one of these two designs.

Both algorithms are asymptotically optimal for stationary ergodic sources: as input length $n \to \infty$, their compression ratio approaches the source entropy rate without requiring prior knowledge of symbol probabilities.

## LZ77 (Sliding-Window Compression)

{{< algo-sim algo="lz77-and-lz78" family="compression" gif="../../algorithms/gifs/lz77-and-lz78.gif" alt="Step-by-step visualization of LZ77 and LZ78" >}}

LZ77 replaces repeated substrings with back-references into a fixed-size **sliding window** of recently processed bytes (e.g., $4\text{ KiB}$ or $32\text{ KiB}$).

At each step, the encoder finds the longest prefix of the lookahead buffer that matches a substring starting inside the search window, and emits a triple:

$$(d, \ell, c)$$

where $d$ is the backward distance to the match start, $\ell$ is the match length, and $c$ is the next unmatched symbol (or $(0, 0, c)$ if no match is found).

### Overlap Copies ($\ell > d$)

LZ77 allows the match length $\ell$ to exceed the distance $d$. Copying one byte at a time from position $i - d$ to $i$ naturally feeds newly written bytes back into the copy source, turning a single $(d, \ell, c)$ token into a general **run-length encoding** of any period-$d$ pattern.

## LZ78 (Explicit Trie Dictionary)

Instead of a sliding window, LZ78 builds an explicit **prefix trie** of phrases observed so far, initialized with entry $0$ representing the empty string.

The encoder greedily reads input symbols while traversing the trie until the current phrase $w \cdot c$ is not yet in the dictionary. It then:
1. Outputs the pair $(\text{index}(w), c)$.
2. Inserts $w \cdot c$ into the dictionary with the next available index.
3. Resets the current phrase to the root ($0$).

The decoder reconstructs the exact same dictionary in lockstep without needing the dictionary transmitted. **LZW** improves on LZ78 by pre-initializing the dictionary with all single-byte symbols so only indices need to be emitted.

## Comparison

| Property | LZ77 | LZ78 |
| :--- | :--- | :--- |
| Dictionary model | Implicit sliding window of recent bytes | Explicit prefix trie of parsed phrases |
| Token format | $(d, \ell, c)$ (or flag + literal / $(d, \ell)$ in LZSS) | $(\text{index}, c)$ |
| Memory bound | Fixed window size $W$ | Grows with distinct phrases (requires reset/eviction) |
| Notable descendants | LZSS, DEFLATE, LZ4, Zstandard, LZMA | LZW (GIF, TIFF), V.42bis |

## C# Implementation

The following C# implementation provides clean, self-contained encoders and decoders for both **LZ77** (supporting overlap copies where $\ell > d$) and **LZ78**.

```csharp
using System;
using System.Collections.Generic;

public static class LempelZivCodecs
{
    public readonly record struct Lz77Token(int Distance, int Length, byte? Next);
    public readonly record struct Lz78Token(int Index, byte? Next);

    public static List<Lz77Token> CompressLz77(ReadOnlySpan<byte> input, int windowSize = 4096)
    {
        var tokens = new List<Lz77Token>();
        int pos = 0;

        while (pos < input.Length)
        {
            int bestLen = 0;
            int bestDist = 0;
            int searchStart = Math.Max(0, pos - windowSize);

            for (int start = pos - 1; start >= searchStart; start--)
            {
                int len = 0;
                // Allow len > (pos - start) for overlap run-length copies, leaving 1 byte if possible for Next.
                while (pos + len < input.Length - 1 && input[start + len] == input[pos + len])
                {
                    len++;
                }

                if (len > bestLen)
                {
                    bestLen = len;
                    bestDist = pos - start;
                }
            }

            byte? next = pos + bestLen < input.Length ? input[pos + bestLen] : null;
            tokens.Add(new Lz77Token(bestDist, bestLen, next));
            pos += bestLen + (next.HasValue ? 1 : 0);
        }

        return tokens;
    }

    public static byte[] DecompressLz77(IEnumerable<Lz77Token> tokens)
    {
        var output = new List<byte>();

        foreach (Lz77Token token in tokens)
        {
            int copyStart = output.Count - token.Distance;
            for (int i = 0; i < token.Length; i++)
            {
                output.Add(output[copyStart + i]);
            }

            if (token.Next.HasValue)
            {
                output.Add(token.Next.Value);
            }
        }

        return output.ToArray();
    }

    public static List<Lz78Token> CompressLz78(ReadOnlySpan<byte> input)
    {
        var tokens = new List<Lz78Token>();
        var trie = new Dictionary<(int Parent, byte Symbol), int>();
        int nextIndex = 1;
        int current = 0;

        for (int i = 0; i < input.Length; i++)
        {
            byte b = input[i];
            if (trie.TryGetValue((current, b), out int child))
            {
                current = child;
            }
            else
            {
                tokens.Add(new Lz78Token(current, b));
                trie[(current, b)] = nextIndex++;
                current = 0;
            }
        }

        if (current != 0)
        {
            tokens.Add(new Lz78Token(current, null));
        }

        return tokens;
    }

    public static byte[] DecompressLz78(IEnumerable<Lz78Token> tokens)
    {
        var dictionary = new List<byte[]> { Array.Empty<byte>() };
        var output = new List<byte>();

        foreach (Lz78Token token in tokens)
        {
            byte[] prefix = dictionary[token.Index];
            output.AddRange(prefix);

            if (token.Next.HasValue)
            {
                byte[] phrase = new byte[prefix.Length + 1];
                Buffer.BlockCopy(prefix, 0, phrase, 0, prefix.Length);
                phrase[prefix.Length] = token.Next.Value;

                dictionary.Add(phrase);
                output.Add(token.Next.Value);
            }
        }

        return output.ToArray();
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
