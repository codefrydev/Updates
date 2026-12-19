---
title: "Shannon–Fano coding"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A top-down prefix-free data compression algorithm that recursively partitions sorted symbols into two groups of nearly equal total probability."
tags: ["Algorithms", "Compression"]
keywords: ["Shannon–Fano coding", "Algorithms", "Compression", "Prefix code", "Information theory"]
cover:
    image: "algorithms/covers/shannon-fano-coding.png"
    alt: "Shannon–Fano coding algorithm thumbnail"
---

**Shannon–Fano coding** is a lossless data compression technique that constructs a variable-length **prefix-free** binary code from a symbol frequency or probability distribution.

The name historically refers to two closely related 1948–1949 methods: Claude Shannon's predefined-length method (often called *Shannon coding*) and Robert Fano's top-down binary-splitting method. In practice, "Shannon–Fano coding" almost always refers to **Fano's recursive splitting algorithm**, which typically produces shorter codewords than Shannon's method while remaining simple to implement.

## How Fano's Algorithm Works

{{< algo-sim algo="shannon-fano-coding" family="compression" gif="../../algorithms/gifs/shannon-fano-coding.gif" alt="Step-by-step visualization of Shannon–Fano coding" >}}

Given a set of $n$ symbols with probabilities or frequency counts:

1. **Sort** the symbols in descending order of frequency (most frequent first).
2. **Partition** the ordered list into two contiguous groups—a left group and a right group—such that the difference between the sum of frequencies in the two groups is minimized.
3. **Assign bits:** Append `0` to the codeword of every symbol in the left group and `1` to every symbol in the right group (or vice versa).
4. **Recurse** on each group that contains more than one symbol until every symbol is in a singleton group.

Because every split separates symbols at a distinct prefix bit, no codeword can ever be a prefix of another.

## Example

Suppose we observe 39 symbols with the following frequencies (source entropy $H(X) \approx 2.186\text{ bits/symbol}$):

| Symbol | Frequency | First Split | Second Split | Codeword | Length |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `A` | $15$ | Left (`0`, sum $22$) | Left (`0`) | `00` | $2$ |
| `B` | $7$ | Left (`0`, sum $22$) | Right (`1`) | `01` | $2$ |
| `C` | $6$ | Right (`1`, sum $17$) | Left (`0`) | `10` | $2$ |
| `D` | $6$ | Right (`1`, sum $17$) | Right (`1`) $\to$ `0` | `110` | $3$ |
| `E` | $5$ | Right (`1`, sum $17$) | Right (`1`) $\to$ `1` | `111` | $3$ |

The average codeword length is:

$$
\mathbb{E}[L] = \frac{2(15 + 7 + 6) + 3(6 + 5)}{39} = \frac{89}{39} \approx 2.28\text{ bits/symbol}
$$

For comparison, Shannon's cumulative-probability method yields $2.62\text{ bits/symbol}$ on the same input, whereas optimal **Huffman coding** yields $2.23\text{ bits/symbol}$ (assigning length $1$ to `A` and length $3$ to `B`, `C`, `D`, `E`).

## Properties and Complexity

- **Time Complexity:** $O(n \log n)$ to sort the $n$ symbols. Using prefix sums and binary search (or two-pointer scanning) to locate the split point at each level, building the tree takes $O(n \log n)$ worst-case time (or $O(n^2)$ if each split scans linearly on skewed distributions).
- **Expected Length Bound:** Fano's method satisfies:
  $$H(X) \le \mathbb{E}[L] \le H(X) + 1 - p_{\min}$$
  where $p_{\min} = \min_i p_i$.
- **Suboptimality:** Unlike Huffman coding (which builds bottom-up by merging the two least-frequent nodes), top-down greedy splitting is not guaranteed to produce a minimum-redundancy prefix code. For example, the distribution $\{0.35, 0.17, 0.17, 0.16, 0.15\}$ receives a suboptimal code under Shannon–Fano splitting.
- **Applications:** Used historically in the **IMPLODE** compression method of the early ZIP file format before being superseded by DEFLATE (LZ77 + Huffman coding) and arithmetic/ANS coders.

## C# Implementation

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public static class ShannonFanoCoding
{
    public static Dictionary<T, string> BuildCodeTable<T>(IReadOnlyDictionary<T, long> frequencies)
        where T : notnull
    {
        if (frequencies.Count == 0)
            throw new ArgumentException("Frequency map cannot be empty.", nameof(frequencies));

        var items = frequencies
            .Where(kv => kv.Value > 0)
            .OrderByDescending(kv => kv.Value)
            .Select(kv => (kv.Key, kv.Value))
            .ToArray();

        var codes = new Dictionary<T, string>(items.Length);
        if (items.Length == 1)
        {
            codes[items[0].Key] = "0";
            return codes;
        }

        // Precompute prefix sums for O(1) range-sum queries
        long[] prefix = new long[items.Length + 1];
        for (int i = 0; i < items.Length; i++)
            prefix[i + 1] = prefix[i] + items[i].Value;

        AssignCodes(items, prefix, 0, items.Length - 1, "", codes);
        return codes;
    }

    private static void AssignCodes<T>(
        (T Symbol, long Freq)[] items,
        long[] prefix,
        int left,
        int right,
        string currentCode,
        Dictionary<T, string> codes)
        where T : notnull
    {
        if (left == right)
        {
            codes[items[left].Symbol] = currentCode;
            return;
        }

        long total = prefix[right + 1] - prefix[left];
        int bestSplit = left;
        long bestDiff = long.MaxValue;

        // Choose split index k in [left, right - 1] minimizing |leftSum - rightSum|
        for (int k = left; k < right; k++)
        {
            long leftSum = prefix[k + 1] - prefix[left];
            long rightSum = total - leftSum;
            long diff = Math.Abs(leftSum - rightSum);
            if (diff < bestDiff)
            {
                bestDiff = diff;
                bestSplit = k;
            }
        }

        AssignCodes(items, prefix, left, bestSplit, currentCode + "0", codes);
        AssignCodes(items, prefix, bestSplit + 1, right, currentCode + "1", codes);
    }

    public static string Encode<T>(IEnumerable<T> input, IReadOnlyDictionary<T, string> table)
        where T : notnull
    {
        var sb = new StringBuilder();
        foreach (T symbol in input)
            sb.Append(table[symbol]);
        return sb.ToString();
    }

    public static List<T> Decode<T>(string bitString, IReadOnlyDictionary<T, string> table)
        where T : notnull
    {
        var reverse = table.ToDictionary(kv => kv.Value, kv => kv.Key);
        var output = new List<T>();
        int start = 0;

        for (int end = 1; end <= bitString.Length; end++)
        {
            string slice = bitString[start..end];
            if (reverse.TryGetValue(slice, out T? symbol))
            {
                output.Add(symbol);
                start = end;
            }
        }

        if (start != bitString.Length)
            throw new ArgumentException("Bitstring contains an incomplete or invalid codeword.", nameof(bitString));

        return output;
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
