---
title: "Lempel–Ziv–Welch"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "LZW is a universal dictionary-based lossless compression algorithm that builds a shared phrase table on the fly without transmitting the dictionary."
tags: ["Algorithms", "Compression"]
keywords: ["LZW", "Lempel–Ziv–Welch", "Dictionary compression", "GIF", "Algorithms"]
cover:
    image: "algorithms/covers/lempel-ziv-welch.png"
    alt: "Lempel–Ziv–Welch algorithm thumbnail"
---

**Lempel–Ziv–Welch** (**LZW**) is a universal lossless compression algorithm published by Terry Welch in 1984 as an improvement to LZ78. It achieves compression by replacing repeated substrings with fixed- or variable-width integer codes from a dictionary constructed dynamically by both encoder and decoder.

## How It Works

{{< algo-sim algo="lempel-ziv-welch" family="compression" gif="../../algorithms/gifs/lempel-ziv-welch.gif" alt="Step-by-step visualization of Lempel–Ziv–Welch" >}}

### Encoding

1. Initialize the dictionary with all single-symbol strings (for 8-bit bytes, codes `0`–`255`).
2. Maintain a current prefix $W$, initially empty.
3. For each next symbol $c$ in the input:
   - If $W + c$ is in the dictionary, set $W \leftarrow W + c$.
   - Otherwise, emit the code for $W$, insert $W + c$ into the dictionary with the next available code (up to the maximum table size, typically $4096$ for 12-bit codes), and reset $W \leftarrow c$.
4. At end of input, if $W$ is non-empty, emit the code for $W$.

### Decoding

Because the encoder inserts a new entry immediately after emitting each code, the decoder can reconstruct the **exact same dictionary** without receiving it explicitly:

1. Initialize the dictionary with all single-symbol strings (`0`–`255`).
2. Read the first code, output its string $P$, and set $W \leftarrow P$.
3. For each subsequent code $k$:
   - If $k$ is in the dictionary, let $E = \text{dict}[k]$.
   - **Special `cScSc` case:** If $k$ equals the next unassigned dictionary code (meaning the encoder just created and immediately emitted $k$), then $E = W + W[0]$.
   - Output $E$, add $W + E[0]$ to the dictionary, and set $W \leftarrow E$.

## Practical Refinements

- **Variable-width codes:** Formats such as GIF start at $(\text{symbol bits} + 1)$ bits and widen by 1 bit whenever the dictionary reaches $2^p$ entries, up to 12 bits.
- **Clear and stop codes:** A reserved **clear code** resets the dictionary when compression efficiency drops or the table fills; a **stop code** marks end-of-stream.
- **Bit-packing order:** GIF packs codes **LSB-first**, whereas TIFF and PDF pack codes **MSB-first** (and TIFF uses "early change", widening one code earlier).

## Complexity and Trade-offs

| Metric | Complexity | Notes |
| :--- | :--- | :--- |
| Time | $O(n)$ | Expected linear time using a hash table or trie for dictionary lookup |
| Space | $O(D)$ | Bounded by maximum dictionary size $D$ (e.g., 4096 entries) |

LZW is simple and fast in both software and hardware, though LZ77+Huffman (DEFLATE) and LZMA generally achieve better compression ratios on general-purpose data.

## C# Implementation

```csharp
using System;
using System.Collections.Generic;
using System.Text;

public static class LzwCodec
{
    private const int MaxTableSize = 4096; // 12-bit codes

    public static List<int> Encode(ReadOnlySpan<byte> input)
    {
        var result = new List<int>();
        if (input.IsEmpty) return result;

        var dictionary = new Dictionary<string, int>(MaxTableSize);
        for (int i = 0; i < 256; i++)
            dictionary[((char)i).ToString()] = i;

        string w = string.Empty;
        foreach (byte b in input)
        {
            char c = (char)b;
            string wc = w + c;
            if (dictionary.ContainsKey(wc))
            {
                w = wc;
            }
            else
            {
                result.Add(dictionary[w]);
                if (dictionary.Count < MaxTableSize)
                    dictionary[wc] = dictionary.Count;
                w = c.ToString();
            }
        }

        if (w.Length > 0)
            result.Add(dictionary[w]);

        return result;
    }

    public static byte[] Decode(IReadOnlyList<int> codes)
    {
        if (codes.Count == 0) return Array.Empty<byte>();

        var dictionary = new List<string>(MaxTableSize);
        for (int i = 0; i < 256; i++)
            dictionary.Add(((char)i).ToString());

        string w = dictionary[codes[0]];
        var output = new List<byte>(codes.Count * 2);
        foreach (char ch in w) output.Add((byte)ch);

        for (int i = 1; i < codes.Count; i++)
        {
            int k = codes[i];
            string entry;
            if (k < dictionary.Count)
                entry = dictionary[k];
            else if (k == dictionary.Count)
                entry = w + w[0]; // Handles the cScSc pattern.
            else
                throw new InvalidDataException($"Invalid LZW code: {k}");

            foreach (char ch in entry) output.Add((byte)ch);

            if (dictionary.Count < MaxTableSize)
                dictionary.Add(w + entry[0]);

            w = entry;
        }

        return output.ToArray();
    }
}

public static class Program
{
    public static void Main()
    {
        const string input = "TOBEORNOTTOBEORTOBEORNOT";
        byte[] raw = Encoding.Latin1.GetBytes(input);

        List<int> codes = LzwCodec.Encode(raw);
        byte[] decoded = LzwCodec.Decode(codes);

        Console.WriteLine($"Input bytes: {raw.Length}, LZW codes: {codes.Count}");
        Console.WriteLine("Codes: " + string.Join(", ", codes));
        Console.WriteLine($"Decoded: {Encoding.Latin1.GetString(decoded)}");
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
