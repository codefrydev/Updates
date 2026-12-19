---
title: "Dictionary coder"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Lossless substitution compression algorithms (LZ77, LZ78, LZW, Brotli) that replace repeated substrings with compact references to a static or adaptive dictionary."
tags: ["Algorithms", "Compression"]
keywords: ["Dictionary coder", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/dictionary-coder.png"
    alt: "Dictionary coder algorithm thumbnail"
---

A **dictionary coder** (or **substitution coder**) is a lossless data compression algorithm that maintains a dictionary of strings and replaces repeated occurrences in the input with compact references (indices or `(distance, length)` pairs) into that dictionary.

## Dictionary Strategies

{{< algo-sim algo="dictionary-coder" family="compression" gif="../../algorithms/gifs/dictionary-coder.gif" alt="Step-by-step visualization of Dictionary coder" >}}

### 1. Static Dictionaries
The dictionary is constructed *before* compression begins and remains fixed during coding:
- **Predefined shared dictionaries**: Brotli embeds a static ~120 KiB dictionary of common English words and HTML/CSS/JS tokens.
- **Trained corpus dictionaries**: Zstandard (`zstd --train`) learns frequent substrings from a sample corpus so small messages (e.g., JSON payloads, log lines) compress well without needing warm-up data.

### 2. Adaptive Sliding-Window Dictionaries (LZ77)
The dictionary is implicitly the last $W$ uncompressed bytes in a circular buffer (the **sliding window**, e.g., 32 KiB in DEFLATE). Matches are emitted as `(distance, length)` pointers back into the window.

### 3. Adaptive Explicit Dictionaries (LZ78 and LZW)
An explicit table maps integer codes to substrings discovered during a single pass:
- **LZ78**: Starts empty and emits `(index, nextChar)` pairs as new phrases are inserted.
- **LZW (Lempel–Ziv–Welch)**: Initializes the dictionary with all $256$ single-byte symbols (`0..255`). The encoder greedily finds the longest known prefix $w$ followed by byte $c$, outputs `code(w)`, and inserts `w + c` at the next available code (`>= 256`).

Because the decoder reconstructs the dictionary on the fly from the code stream, no dictionary needs to be transmitted—requiring only a small handler for the `KwKwK` edge case where the decoder encounters a code it is about to insert.

## Complexity and Trade-offs

- **Time**: $O(n)$ for LZW encoding/decoding using a hash table or trie; $O(n)$ decoding for LZ77, while LZ77 encoding ranges from $O(n)$ to $O(n \cdot W_{\text{chain}})$ depending on match-finder depth.
- **Space**: Bounded by maximum dictionary size (e.g., $4096$ entries for 12-bit LZW) or sliding-window size $W$.
- **Trade-offs**: Adaptive coders need no prior knowledge of the data but suffer poor ratios on very short inputs (< 100 bytes) until the dictionary warms up; static/trained dictionaries solve this at the cost of sharing the dictionary between encoder and decoder.

## C# Implementation

Below is a complete, idiomatic **LZW dictionary coder** supporting arbitrary byte streams, including the `KwKwK` edge case during decompression.

```csharp
using System;
using System.Collections.Generic;
using System.Text;

public static class LzwDictionaryCoder
{
    public static List<int> Compress(ReadOnlySpan<byte> input, int maxDictionarySize = 4096)
    {
        var dictionary = new Dictionary<string, int>(maxDictionarySize);
        for (int i = 0; i < 256; i++)
            dictionary[((char)i).ToString()] = i;

        var result = new List<int>();
        if (input.IsEmpty) return result;

        string current = ((char)input[0]).ToString();
        for (int i = 1; i < input.Length; i++)
        {
            char next = (char)input[i];
            string combined = current + next;

            if (dictionary.ContainsKey(combined))
            {
                current = combined;
            }
            else
            {
                result.Add(dictionary[current]);
                if (dictionary.Count < maxDictionarySize)
                    dictionary[combined] = dictionary.Count;
                current = next.ToString();
            }
        }

        result.Add(dictionary[current]);
        return result;
    }

    public static byte[] Decompress(IReadOnlyList<int> codes, int maxDictionarySize = 4096)
    {
        if (codes.Count == 0) return Array.Empty<byte>();

        var dictionary = new List<byte[]>(maxDictionarySize);
        for (int i = 0; i < 256; i++)
            dictionary.Add(new[] { (byte)i });

        var output = new List<byte>();
        byte[] previous = dictionary[codes[0]];
        output.AddRange(previous);

        for (int i = 1; i < codes.Count; i++)
        {
            int code = codes[i];
            byte[] entry;

            if (code < dictionary.Count)
            {
                entry = dictionary[code];
            }
            else if (code == dictionary.Count)
            {
                // Classic KwKwK edge case: new entry is previous + previous[0]
                entry = new byte[previous.Length + 1];
                Buffer.BlockCopy(previous, 0, entry, 0, previous.Length);
                entry[previous.Length] = previous[0];
            }
            else
            {
                throw new InvalidDataException($"Invalid LZW code: {code}");
            }

            output.AddRange(entry);

            if (dictionary.Count < maxDictionarySize)
            {
                var nextEntry = new byte[previous.Length + 1];
                Buffer.BlockCopy(previous, 0, nextEntry, 0, previous.Length);
                nextEntry[previous.Length] = entry[0];
                dictionary.Add(nextEntry);
            }

            previous = entry;
        }

        return output.ToArray();
    }

    public static void Main()
    {
        string text = "TOBEORNOTTOBEORTOBEORNOT";
        byte[] raw = Encoding.ASCII.GetBytes(text);

        List<int> codes = Compress(raw);
        byte[] restored = Decompress(codes);

        Console.WriteLine($"Input bytes: {raw.Length}, LZW codes ({codes.Count}): {string.Join(", ", codes)}");
        Console.WriteLine($"Restored: {Encoding.ASCII.GetString(restored)}");
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
