---
title: "Incremental encoding"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Incremental encoding (front coding) compresses sorted string lists by storing each entry's longest common prefix length with its predecessor plus the remaining suffix."
tags: ["Algorithms", "Compression"]
keywords: ["Incremental encoding", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/incremental-encoding.png"
    alt: "Incremental encoding algorithm thumbnail"
---

**Incremental encoding**—also known as **front coding** or **front compression**—is a lossless delta compression technique for **sorted lists of strings**. Instead of storing repeated leading characters across adjacent entries, each string is encoded as the length of its **longest common prefix (LCP)** with the preceding string, followed by its remaining suffix.

## How It Works

{{< algo-sim algo="incremental-encoding" family="compression" gif="../../algorithms/gifs/incremental-encoding.gif" alt="Step-by-step visualization of Incremental encoding" >}}

Given a lexicographically sorted sequence of strings $s_0, s_1, \dots, s_{n-1}$, define $p_0 = 0$, and for each $i \ge 1$:

$$p_i = \max \{ k \ge 0 : s_{i-1}[0 \dots k-1] = s_i[0 \dots k-1] \}$$

Entry $i$ is stored as the pair $(p_i, s_i[p_i \dots])$.

### Example

| Index | Original String | Common Prefix Length ($p_i$) | Remaining Suffix |
| :--- | :--- | :--- | :--- |
| `0` | `algorithm` | `0` | `algorithm` |
| `1` | `alligator` | `2` (`al`) | `ligator` |
| `2` | `allocate` | `3` (`all`) | `ocate` |
| `3` | `allocation` | `7` (`allocat`) | `ion` |

## Block-Based Front Coding (Restart Points)

Pure incremental encoding requires sequential decoding from $s_0$ to reconstruct $s_i$. To support **fast random access and binary search** in databases and search indexes (such as RocksDB SSTables, Apache Lucene term dictionaries, and B-tree leaf pages):

1. Partition the sorted list into fixed-size blocks of $B$ strings (typically $B = 16$ or $32$).
2. Store the first string of every block uncompressed ($p = 0$) as a **restart point**, keeping an index of byte offsets to each restart point.
3. To look up a key, binary-search the restart-point keys in $O(\log(n / B))$ comparisons, then linearly decode at most $B$ entries within the target block.

## Complexity and Trade-offs

- **Encoding / Decoding Time**: $O(L)$ where $L = \sum_{i=0}^{n-1} \lvert s_i \rvert$ is the total character length of the input.
- **Random-Access Lookup (Blocked)**: $O(\log(n / B) + B)$ string comparisons.
- **Space Savings**: Typically reduces sorted English lexicons, URL lists, and filesystem path indexes by **40%–60%** before any secondary entropy coding.
- **Trade-offs**: Requires sorted input; unsorted strings yield $p_i \approx 0$ and gain no compression. Prefix lengths $p_i$ are usually encoded with a single byte or variable-length integer (LEB128/VByte).

## C# Implementation

The following C# implementation provides both full-stream incremental encoding/decoding and a blocked `FrontCodedBlock` representation with restart points:

```csharp
using System;
using System.Collections.Generic;

public readonly record struct FrontCodedEntry(int PrefixLength, string Suffix);

public static class IncrementalEncoding
{
    public static List<FrontCodedEntry> Encode(IReadOnlyList<string> sortedStrings)
    {
        var encoded = new List<FrontCodedEntry>(sortedStrings.Count);
        string prev = string.Empty;

        foreach (string current in sortedStrings)
        {
            int lcp = LongestCommonPrefixLength(prev, current);
            encoded.Add(new FrontCodedEntry(lcp, current[lcp..]));
            prev = current;
        }

        return encoded;
    }

    public static List<string> Decode(IReadOnlyList<FrontCodedEntry> encoded)
    {
        var decoded = new List<string>(encoded.Count);
        string prev = string.Empty;

        foreach (var entry in encoded)
        {
            string current = string.Concat(prev.AsSpan(0, entry.PrefixLength), entry.Suffix);
            decoded.Add(current);
            prev = current;
        }

        return decoded;
    }

    public static List<FrontCodedEntry> EncodeBlocked(
        IReadOnlyList<string> sortedStrings,
        int blockSize = 16)
    {
        if (blockSize <= 0) throw new ArgumentOutOfRangeException(nameof(blockSize));

        var encoded = new List<FrontCodedEntry>(sortedStrings.Count);
        string prev = string.Empty;

        for (int i = 0; i < sortedStrings.Count; i++)
        {
            string current = sortedStrings[i];
            int lcp = (i % blockSize == 0) ? 0 : LongestCommonPrefixLength(prev, current);
            encoded.Add(new FrontCodedEntry(lcp, current[lcp..]));
            prev = current;
        }

        return encoded;
    }

    private static int LongestCommonPrefixLength(string a, string b)
    {
        int limit = Math.Min(a.Length, b.Length);
        int i = 0;
        while (i < limit && a[i] == b[i])
        {
            i++;
        }
        return i;
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
