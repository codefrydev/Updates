---
title: "Entropy encoding"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Lossless data compression methods that assign shorter codes to frequent symbols to approach Shannon's source coding lower bound."
tags: ["Algorithms", "Compression"]
keywords: ["Entropy encoding", "Algorithms", "Compression", "Shannon entropy", "Huffman coding", "Arithmetic coding", "ANS"]
cover:
    image: "algorithms/covers/entropy-encoding.png"
    alt: "Entropy encoding algorithm thumbnail"
---

**Entropy encoding** is a class of lossless data compression methods that represent symbols using variable-length codes so that the average code length approaches the theoretical lower bound established by Shannon's source coding theorem. Frequent symbols receive shorter representations, while rare symbols receive longer ones.

## Shannon's Source Coding Theorem

{{< algo-sim algo="entropy-encoding" family="compression" gif="../../algorithms/gifs/entropy-encoding.gif" alt="Step-by-step visualization of Entropy encoding" >}}

For a discrete memoryless source $X$ emitting symbols with probability distribution $P(x)$, the **Shannon entropy** in base $b$ (typically $b = 2$ for bits) is:

$$
H_b(X) = \mathbb{E}_{x \sim P}\!\left[-\log_b P(x)\right] = -\sum_{x} P(x) \log_b P(x)
$$

Any uniquely decodable lossless code $d$ with codeword lengths $\ell(d(x))$ must satisfy:

$$
\mathbb{E}_{x \sim P}\!\left[\ell(d(x))\right] \ge H_b(X)
$$

- **Incompressible sources**: Independent uniform coin flips ($P(0) = P(1) = 0.5$) have $H_2(X) = 1$ bit/symbol, leaving zero redundancy to exploit.
- **Compressible sources**: A biased binary source with $P(1) = 0.9$ and $P(0) = 0.1$ has $H_2(X) \approx 0.469$ bits/symbol, allowing an entropy coder to achieve roughly a $2.1:1$ compression ratio.

## Major Entropy Coding Families

| Method | Granularity | Optimality | Speed / Complexity |
| :--- | :--- | :--- | :--- |
| **Huffman coding** | Integer bits per symbol | Optimal among prefix codes ($< H + 1$) | Very fast table lookup |
| **Arithmetic / Range coding** | Fractional bits across stream | Arbitrarily close to $H(X)$ | Moderate; requires renormalization |
| **Asymmetric Numeral Systems (ANS)** | Fractional bits in a single state | Arbitrarily close to $H(X)$ | Fast; used in Zstandard, LZFSE, Draco |
| **Universal / Static codes** | Parameterized integer codes | Near-optimal for geometric/power-law priors | Stateless; minimal memory |

### Entropy as a Similarity Metric

Beyond storage, entropy coders can approximate **normalized compression distance (NCD)** to measure similarity between data streams. Training or adapting a compressor on class $A$ and measuring how well it compresses an unknown sample $y$ estimates how closely $y$'s statistical structure matches $A$.

## C# Implementation

The following C# program builds an optimal Huffman prefix code from symbol frequencies, encodes and decodes a message, and compares the achieved average bits per symbol against the theoretical Shannon entropy.

```csharp
using System;
using System.Collections.Generic;
using System.Text;

public static class EntropyCodingDemo
{
    private sealed class Node
    {
        public char? Symbol { get; init; }
        public int Frequency { get; init; }
        public Node? Left { get; init; }
        public Node? Right { get; init; }
    }

    public static double ComputeShannonEntropy(string input)
    {
        if (string.IsNullOrEmpty(input)) return 0.0;

        var counts = new Dictionary<char, int>();
        foreach (char c in input)
        {
            counts[c] = counts.GetValueOrDefault(c) + 1;
        }

        double entropy = 0.0;
        double n = input.Length;
        foreach (int count in counts.Values)
        {
            double p = count / n;
            entropy -= p * Math.Log2(p);
        }
        return entropy;
    }

    public static Dictionary<char, string> BuildHuffmanTable(string input)
    {
        var counts = new Dictionary<char, int>();
        foreach (char c in input)
        {
            counts[c] = counts.GetValueOrDefault(c) + 1;
        }

        var pq = new PriorityQueue<Node, int>();
        foreach (var (symbol, freq) in counts)
        {
            pq.Enqueue(new Node { Symbol = symbol, Frequency = freq }, freq);
        }

        if (pq.Count == 1)
        {
            var single = pq.Dequeue();
            return new Dictionary<char, string> { [single.Symbol!.Value] = "0" };
        }

        while (pq.Count > 1)
        {
            var left = pq.Dequeue();
            var right = pq.Dequeue();
            var parent = new Node
            {
                Frequency = left.Frequency + right.Frequency,
                Left = left,
                Right = right
            };
            pq.Enqueue(parent, parent.Frequency);
        }

        var table = new Dictionary<char, string>();
        AssignCodes(pq.Dequeue(), "", table);
        return table;
    }

    private static void AssignCodes(Node node, string prefix, Dictionary<char, string> table)
    {
        if (node.Symbol.HasValue)
        {
            table[node.Symbol.Value] = prefix;
            return;
        }
        if (node.Left is not null) AssignCodes(node.Left, prefix + "0", table);
        if (node.Right is not null) AssignCodes(node.Right, prefix + "1", table);
    }

    public static string Encode(string input, Dictionary<char, string> table)
    {
        var sb = new StringBuilder();
        foreach (char c in input)
        {
            sb.Append(table[c]);
        }
        return sb.ToString();
    }

    public static string Decode(string bitString, Dictionary<char, string> table)
    {
        var reverse = new Dictionary<string, char>();
        foreach (var (symbol, code) in table)
        {
            reverse[code] = symbol;
        }

        var result = new StringBuilder();
        var current = new StringBuilder();
        foreach (char bit in bitString)
        {
            current.Append(bit);
            if (reverse.TryGetValue(current.ToString(), out char symbol))
            {
                result.Append(symbol);
                current.Clear();
            }
        }
        return result.ToString();
    }

    public static void Main()
    {
        string text = "abracadabra_abracadabra_aaa";
        double entropy = ComputeShannonEntropy(text);
        var table = BuildHuffmanTable(text);
        string encoded = Encode(text, table);
        string decoded = Decode(encoded, table);

        double avgBitsPerSymbol = (double)encoded.Length / text.Length;
        Console.WriteLine($"Shannon entropy : {entropy:F3} bits/symbol");
        Console.WriteLine($"Huffman average : {avgBitsPerSymbol:F3} bits/symbol");
        Console.WriteLine($"Round-trip match: {decoded == text}");
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
