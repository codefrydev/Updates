---
title: "Shannon coding"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A prefix-free lossless data compression technique introduced by Claude Shannon that assigns codewords from the binary expansion of cumulative symbol probabilities."
tags: ["Algorithms", "Compression"]
keywords: ["Shannon coding", "Algorithms", "Compression", "Prefix code", "Information theory"]
cover:
    image: "algorithms/covers/shannon-coding.png"
    alt: "Shannon coding algorithm thumbnail"
---

**Shannon coding** is a lossless data compression technique introduced by Claude Shannon in his 1948 paper *"A Mathematical Theory of Communication"* to prove the source coding theorem. Given a discrete memoryless source with known symbol probabilities, it constructs a **prefix-free** (instantaneous) binary code whose expected codeword length is within $1\text{ bit}$ of the source entropy.

Although suboptimal compared to Huffman coding, Shannon coding is historically foundational and straightforward to analyze theoretically.

## Algorithm

{{< algo-sim algo="shannon-coding" family="compression" gif="../../algorithms/gifs/shannon-coding.gif" alt="Step-by-step visualization of Shannon coding" >}}

Let the source alphabet consist of $n$ symbols with probabilities $p_1, p_2, \dots, p_n > 0$ such that $\sum_{i=1}^n p_i = 1$.

1. **Sort** the symbols in non-increasing order of probability:
   $$p_1 \ge p_2 \ge \dots \ge p_n$$
2. **Assign codeword lengths** using the ceiling of the self-information:
   $$l_i = \lceil -\log_2 p_i \rceil$$
3. **Compute cumulative probabilities** $c_i$:
   $$c_1 = 0, \qquad c_i = \sum_{k=1}^{i-1} p_k \quad \text{for } i \ge 2$$
4. **Extract codewords:** Represent each $c_i \in [0, 1)$ in binary and take the first $l_i$ bits after the binary point as the codeword for symbol $i$.

### Why the Code Is Prefix-Free

Because $l_i = \lceil -\log_2 p_i \rceil \ge -\log_2 p_i$, we have $2^{-l_i} \le p_i$. For any $j > i$:

$$
c_j - c_i \ge p_i \ge 2^{-l_i}
$$

Thus $c_j$ and $c_i$ must differ within the first $l_i$ bits after the binary point, guaranteeing that the codeword of symbol $i$ can never be a prefix of the codeword of any later symbol $j$.

## Example

Consider an alphabet of five symbols sorted by probability:

| Symbol | Probability $p_i$ | $l_i = \lceil -\log_2 p_i \rceil$ | Cumulative $c_i$ | Binary expansion of $c_i$ | Codeword |
| :--- | :--- | :--- | :--- | :--- | :--- |
| $a_1$ | $0.35$ | $2$ | $0.00$ | $0.0000\dots_2$ | `00` |
| $a_2$ | $0.25$ | $2$ | $0.35$ | $0.0101\dots_2$ | `01` |
| $a_3$ | $0.20$ | $3$ | $0.60$ | $0.1001\dots_2$ | `100` |
| $a_4$ | $0.12$ | $4$ | $0.80$ | $0.1100\dots_2$ | `1100` |
| $a_5$ | $0.08$ | $4$ | $0.92$ | $0.1110\dots_2$ | `1110` |

The expected codeword length is:

$$
\mathbb{E}[L] = 0.35(2) + 0.25(2) + 0.20(3) + 0.12(4) + 0.08(4) = 2.60\text{ bits/symbol}
$$

## Complexity and Optimality

- **Time Complexity:** $O(n \log n)$ to sort the $n$ symbols by probability, plus $O\left(\sum_{i=1}^n l_i\right)$ to emit the codewords.
- **Expected Length Bound:** Since $l_i = \lceil -\log_2 p_i \rceil < -\log_2 p_i + 1$, the expected length $\mathbb{E}[L] = \sum_{i=1}^n p_i l_i$ satisfies:
  $$H(X) \le \mathbb{E}[L] < H(X) + 1$$
  where $H(X) = -\sum_{i=1}^n p_i \log_2 p_i$ is the Shannon entropy.
- **Comparison:** Shannon coding is never shorter in expected length than Huffman coding and is generally outperformed by both Huffman coding and Fano's binary-splitting method.

## C# Implementation

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public static class ShannonCoding
{
    public sealed record CodeEntry<T>(T Symbol, double Probability, int Length, string Codeword);

    public static Dictionary<T, CodeEntry<T>> BuildCodeTable<T>(IReadOnlyDictionary<T, double> probabilities)
        where T : notnull
    {
        if (probabilities.Count == 0)
            throw new ArgumentException("Probability map cannot be empty.", nameof(probabilities));

        var sorted = probabilities
            .Where(kv => kv.Value > 0)
            .OrderByDescending(kv => kv.Value)
            .ToList();

        var table = new Dictionary<T, CodeEntry<T>>(sorted.Count);
        double cumulative = 0.0;

        foreach (var (symbol, prob) in sorted)
        {
            int length = Math.Max(1, (int)Math.Ceiling(-Math.Log2(prob)));
            string codeword = FractionalToBinary(cumulative, length);
            table[symbol] = new CodeEntry<T>(symbol, prob, length, codeword);
            cumulative += prob;
        }

        return table;
    }

    public static string Encode<T>(IEnumerable<T> input, IReadOnlyDictionary<T, CodeEntry<T>> table)
        where T : notnull
    {
        var sb = new StringBuilder();
        foreach (T symbol in input)
            sb.Append(table[symbol].Codeword);
        return sb.ToString();
    }

    public static List<T> Decode<T>(string bitString, IReadOnlyDictionary<T, CodeEntry<T>> table)
        where T : notnull
    {
        var reverseMap = table.Values.ToDictionary(e => e.Codeword, e => e.Symbol);
        var result = new List<T>();
        int start = 0;

        for (int end = 1; end <= bitString.Length; end++)
        {
            string slice = bitString[start..end];
            if (reverseMap.TryGetValue(slice, out T? symbol))
            {
                result.Add(symbol);
                start = end;
            }
        }

        if (start != bitString.Length)
            throw new ArgumentException("Bitstring contains an incomplete or invalid codeword.", nameof(bitString));

        return result;
    }

    private static string FractionalToBinary(double value, int bits)
    {
        var sb = new StringBuilder(bits);
        double frac = value;
        for (int i = 0; i < bits; i++)
        {
            frac *= 2.0;
            if (frac >= 1.0)
            {
                sb.Append('1');
                frac -= 1.0;
            }
            else
            {
                sb.Append('0');
            }
        }
        return sb.ToString();
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
