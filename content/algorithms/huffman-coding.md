---
title: "Huffman coding"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Optimal prefix-free entropy coding: greedy binary tree construction, complexity, and C# encoder/decoder."
tags: ["Algorithms", "Compression", "Greedy"]
keywords: ["Huffman coding", "Prefix code", "Entropy encoding", "PriorityQueue", "C#"]
cover:
    image: "algorithms/covers/huffman-coding.png"
    alt: "Huffman coding algorithm thumbnail"
---

**Huffman coding** (David A. Huffman, 1952) is an optimal **prefix-free** variable-length encoding algorithm for lossless data compression. More frequent symbols receive shorter bitstrings, and no codeword is a prefix of any other.

## How It Works

{{< algo-sim algo="huffman-coding" family="compression" gif="../../algorithms/gifs/huffman-coding.gif" alt="Step-by-step visualization of Huffman coding" >}}

1. Count symbol frequencies in the input.
2. Insert every symbol as a leaf node into a min-priority queue keyed by frequency.
3. Repeatedly pop the two lowest-frequency nodes, combine them under a new internal node with frequency `left.Freq + right.Freq`, and push the parent back.
4. When one root node remains, assign `0` to left edges and `1` to right edges to read off each symbol's codeword.

## Complexity

For $n$ input symbols and alphabet size $k$:

- **Tree construction**: $O(k \log k)$ using a binary heap (`PriorityQueue`).
- **Encoding / Decoding**: $O(n)$ (with $O(1)$ lookup per symbol when encoding).

## C# Implementation

```csharp
using System;
using System.Collections.Generic;
using System.Text;

public static class HuffmanCodec
{
    public sealed class Node
    {
        public char? Symbol { get; init; }
        public int Frequency { get; init; }
        public Node? Left { get; init; }
        public Node? Right { get; init; }
        public bool IsLeaf => Left is null && Right is null;
    }

    public static Node BuildTree(string text)
    {
        var freqs = new Dictionary<char, int>();
        foreach (char c in text)
            freqs[c] = freqs.GetValueOrDefault(c) + 1;

        var pq = new PriorityQueue<Node, int>();
        foreach (var (ch, freq) in freqs)
            pq.Enqueue(new Node { Symbol = ch, Frequency = freq }, freq);

        if (pq.Count == 1)
        {
            var only = pq.Dequeue();
            return new Node { Frequency = only.Frequency, Left = only };
        }

        while (pq.Count > 1)
        {
            var left = pq.Dequeue();
            var right = pq.Dequeue();
            int sum = left.Frequency + right.Frequency;
            pq.Enqueue(new Node { Frequency = sum, Left = left, Right = right }, sum);
        }

        return pq.Dequeue();
    }

    public static Dictionary<char, string> BuildCodebook(Node root)
    {
        var map = new Dictionary<char, string>();
        void Walk(Node? node, string prefix)
        {
            if (node is null) return;
            if (node.IsLeaf && node.Symbol.HasValue)
            {
                map[node.Symbol.Value] = prefix.Length == 0 ? "0" : prefix;
                return;
            }
            Walk(node.Left, prefix + "0");
            Walk(node.Right, prefix + "1");
        }
        Walk(root, "");
        return map;
    }

    public static string Encode(string text, IReadOnlyDictionary<char, string> codebook)
    {
        var sb = new StringBuilder();
        foreach (char c in text)
            sb.Append(codebook[c]);
        return sb.ToString();
    }

    public static string Decode(string bits, Node root)
    {
        var sb = new StringBuilder();
        var curr = root;
        foreach (char bit in bits)
        {
            curr = bit == '0' ? curr.Left! : curr.Right!;
            if (curr.IsLeaf)
            {
                sb.Append(curr.Symbol);
                curr = root;
            }
        }
        return sb.ToString();
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
