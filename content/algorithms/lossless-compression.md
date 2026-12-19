---
title: "Lossless compression"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Data compression methods that allow exact, bit-for-bit reconstruction of the original input."
tags: ["Algorithms", "Compression"]
keywords: ["Lossless compression", "Entropy coding", "Huffman coding", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/lossless-compression.png"
    alt: "Lossless compression algorithm thumbnail"
---

**Lossless compression** is the class of data compression algorithms that reconstructs the original data bit-for-bit with zero information loss. It is essential for executables, text, source code, databases, and archival formats (such as ZIP, PNG, and FLAC), where even a single-bit discrepancy is unacceptable.

Lossless compression works because real-world data exhibits statistical redundancy—skewed symbol frequencies, repeated substrings, or predictable spatial/temporal correlations—rather than being uniformly random.

## Theoretical Limits

{{< algo-sim algo="lossless-compression" family="compression" gif="../../algorithms/gifs/lossless-compression.gif" alt="Step-by-step visualization of Lossless compression" >}}

### Shannon's Source Coding Theorem

For a memoryless source emitting symbols $x_i$ with probability $p(x_i)$, the **Shannon entropy** $H(X)$ gives the fundamental lower bound on the average number of bits per symbol:

$$H(X) = -\sum_{i} p(x_i) \log_2 p(x_i)$$

No uniquely decodable lossless code can achieve an average code length below $H(X)$ bits per symbol.

### The Pigeonhole Principle

No lossless algorithm can shrink *every* possible input. There are $2^n$ distinct bitstrings of length $n$, and only:

$$\sum_{k=0}^{n-1} 2^k = 2^n - 1$$

bitstrings strictly shorter than $n$. By the pigeonhole principle, an injective (reversible) mapping cannot assign every length-$n$ input to a shorter output: any lossless compressor that shortens at least one input must lengthen at least one other input. Practical formats (such as DEFLATE's `STORED` block mode) include an explicit uncompressed fallback with minimal framing overhead.

## Architecture of Lossless Codecs

Most lossless compressors separate **modeling** from **entropy coding**:

1. **Modeling / Decorrelation**: Transforms the input to expose redundancy and estimate symbol probabilities.
   - *Dictionary models* (LZ77, LZ78, LZW, LZMA) replace repeated substrings with back-references.
   - *Block-sorting transforms* (Burrows–Wheeler transform + Move-to-Front) group identical contexts together.
   - *Predictive / delta models* (used in PNG filters and FLAC) encode residuals $e_t = x_t - \hat{x}_t$ concentrated near zero.
2. **Entropy Coding**: Maps symbols to variable-length bit sequences so frequent symbols take fewer bits.
   - *Huffman coding*: Assigns integer-length prefix-free codes; fast, $O(k \log k)$ tree construction, optimal among symbol-by-symbol prefix codes.
   - *Arithmetic coding / Asymmetric Numeral Systems (ANS)*: Approaches the fractional entropy bound $H(X)$ closely by encoding entire streams or maintaining fractional state.

## Trade-offs and Applications

| Method / Family | Speed | Ratio | Typical Use |
| :--- | :--- | :--- | :--- |
| LZ4 / LZO / LZJB | Very fast | Moderate | Filesystems (ZFS), zram, real-time streams |
| DEFLATE (LZ77 + Huffman) | Balanced | Good | ZIP, gzip, HTTP, PNG |
| Zstandard (LZ77 + FSE/ANS) | Fast | High | Modern archives, databases, network payloads |
| LZMA / bzip2 | Slower | Very high | Software distribution (`.xz`, `.7z`, `.bz2`) |

## C# Implementation

The following complete C# implementation demonstrates **Huffman coding**, a foundational lossless entropy coder, including prefix-free tree construction, bit-packed encoding, and exact decoding.

```csharp
using System;
using System.Collections.Generic;

public static class HuffmanCodec
{
    private sealed class Node
    {
        public byte? Symbol;
        public int Frequency;
        public Node? Left;
        public Node? Right;
    }

    public sealed record CompressedData(byte[] Payload, int BitLength, int[] Frequencies);

    public static CompressedData Compress(ReadOnlySpan<byte> input)
    {
        int[] freq = new int[256];
        foreach (byte b in input)
        {
            freq[b]++;
        }

        if (input.IsEmpty)
        {
            return new CompressedData(Array.Empty<byte>(), 0, freq);
        }

        Node root = BuildTree(freq);
        var codes = new (uint Bits, int Length)[256];
        BuildCodes(root, 0, 0, codes);

        var output = new List<byte>();
        byte currentByte = 0;
        int bitPos = 0;
        int totalBits = 0;

        foreach (byte b in input)
        {
            (uint bits, int len) = codes[b];
            for (int i = len - 1; i >= 0; i--)
            {
                if (((bits >> i) & 1) != 0)
                {
                    currentByte |= (byte)(1 << (7 - bitPos));
                }

                bitPos++;
                totalBits++;
                if (bitPos == 8)
                {
                    output.Add(currentByte);
                    currentByte = 0;
                    bitPos = 0;
                }
            }
        }

        if (bitPos > 0)
        {
            output.Add(currentByte);
        }

        return new CompressedData(output.ToArray(), totalBits, freq);
    }

    public static byte[] Decompress(CompressedData data)
    {
        if (data.BitLength == 0)
        {
            int singleCount = 0;
            byte singleSymbol = 0;
            for (int i = 0; i < 256; i++)
            {
                if (data.Frequencies[i] > 0)
                {
                    singleCount += data.Frequencies[i];
                    singleSymbol = (byte)i;
                }
            }

            if (singleCount == 0)
            {
                return Array.Empty<byte>();
            }

            byte[] repeated = new byte[singleCount];
            Array.Fill(repeated, singleSymbol);
            return repeated;
        }

        Node root = BuildTree(data.Frequencies);
        var result = new List<byte>();
        Node cursor = root;

        for (int bitIndex = 0; bitIndex < data.BitLength; bitIndex++)
        {
            int byteIndex = bitIndex / 8;
            int bitOffset = 7 - (bitIndex % 8);
            bool bit = ((data.Payload[byteIndex] >> bitOffset) & 1) != 0;

            cursor = bit ? cursor.Right! : cursor.Left!;
            if (cursor.Symbol.HasValue)
            {
                result.Add(cursor.Symbol.Value);
                cursor = root;
            }
        }

        return result.ToArray();
    }

    private static Node BuildTree(int[] freq)
    {
        var pq = new PriorityQueue<Node, (int Freq, int Order)>();
        int order = 0;

        for (int i = 0; i < 256; i++)
        {
            if (freq[i] > 0)
            {
                pq.Enqueue(new Node { Symbol = (byte)i, Frequency = freq[i] }, (freq[i], order++));
            }
        }

        while (pq.Count > 1)
        {
            Node left = pq.Dequeue();
            Node right = pq.Dequeue();
            var parent = new Node
            {
                Frequency = left.Frequency + right.Frequency,
                Left = left,
                Right = right
            };
            pq.Enqueue(parent, (parent.Frequency, order++));
        }

        return pq.Dequeue();
    }

    private static void BuildCodes(Node node, uint bits, int length, (uint Bits, int Length)[] codes)
    {
        if (node.Symbol.HasValue)
        {
            // Single-symbol input still requires 0 bits if handled separately, or 1 bit if desired.
            codes[node.Symbol.Value] = (bits, length);
            return;
        }

        if (node.Left is not null)
        {
            BuildCodes(node.Left, bits << 1, length + 1, codes);
        }

        if (node.Right is not null)
        {
            BuildCodes(node.Right, (bits << 1) | 1u, length + 1, codes);
        }
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
