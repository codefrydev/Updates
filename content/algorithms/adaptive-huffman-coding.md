---
title: "Adaptive Huffman coding"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Adaptive Huffman coding is a one-pass entropy coding method that dynamically updates the Huffman tree as symbols are encoded or decoded."
tags: ["Algorithms", "Compression"]
keywords: ["Adaptive Huffman coding", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/adaptive-huffman-coding.png"
    alt: "Adaptive Huffman coding algorithm thumbnail"
---

**Adaptive Huffman coding** (also called **Dynamic Huffman coding**) is a single-pass lossless compression technique that constructs and updates the Huffman tree incrementally as symbols are streamed. Unlike static Huffman coding, it requires no prior knowledge of symbol frequencies and does not need to transmit a frequency table or code tree in the header.

## How It Works

{{< algo-sim algo="adaptive-huffman-coding" family="compression" gif="../../algorithms/gifs/adaptive-huffman-coding.gif" alt="Step-by-step visualization of Adaptive Huffman coding" >}}

Both the encoder and decoder start with an identical initial tree containing a single special leaf node of weight $0$, called **NYT** (*Not Yet Transferred*, or the $0$-node).

1. **Encoding a symbol $s$**:
   - If $s$ is already in the tree, the encoder outputs the path from the root to the leaf for $s$.
   - If $s$ has not been seen before, the encoder outputs the path from the root to the NYT node, followed by the fixed-width binary representation of $s$. It then splits the NYT node into a new internal node whose left child is the new NYT node (weight $0$) and whose right child is the leaf for $s$.
2. **Updating the tree**:
   - After emitting the code, both encoder and decoder increment the weight of the symbol's leaf and its ancestors, rebalancing the tree if needed so it remains a valid Huffman tree.
3. **Decoding**:
   - The decoder traverses the tree bit-by-bit from the root. Reaching a symbol leaf yields that symbol; reaching the NYT leaf tells the decoder to read the next fixed-width symbol from the stream and extend the tree identically.

### Sibling Property and Vitter's Algorithm

A binary tree with non-negative weights is a Huffman tree if and only if it satisfies Gallager's **sibling property**: every node (except the root) has a sibling, and the nodes can be listed in non-decreasing order of weight such that every node is adjacent to its sibling.

Two classic algorithms maintain this invariant:
- **FGK (Faller–Gallager–Knuth)**: Numbers nodes in reverse level-order (root has the highest number). Before incrementing a node's weight, it swaps the node (and its subtree) with the highest-numbered node of the same weight (the *block leader*).
- **Vitter's algorithm**: Refines FGK by grouping nodes into *blocks* of equal weight and equal type (leaf vs. internal), enforcing that all leaves of weight $w$ precede all internal nodes of weight $w$. This guarantees a tighter upper bound on encoded length: at most $1$ extra bit per symbol compared to a static two-pass Huffman code, plus the initial raw symbol bits.

## Complexity and Trade-offs

- **Time complexity**: $O(L)$ per symbol, where $L \le \min(n, |\Sigma|)$ is the length of the symbol's codeword ($|\Sigma|$ is the alphabet size, e.g., $256$ for bytes).
- **Space complexity**: $O(|\Sigma|)$ for the tree (at most $2|\Sigma| + 1$ nodes).
- **Trade-offs**:
  - **One-pass streaming**: Ideal when buffering the entire input is impossible or latency matters.
  - **Error sensitivity**: Because tree updates depend on every decoded symbol, a single bit error desynchronizes the decoder's tree and corrupts all subsequent output unless error detection/resynchronization is added.
  - **Modern alternatives**: Adaptive arithmetic coding and Asymmetric Numeral Systems (ANS) achieve better compression on skewed distributions because they are not constrained to integer bit lengths per symbol.

## C# Implementation

The following complete C# implementation provides a byte-level Adaptive Huffman encoder and decoder using FGK-style sibling-property updates.

```csharp
using System;
using System.Collections.Generic;

public sealed class AdaptiveHuffmanCodec
{
    private sealed class Node
    {
        public int Weight;
        public int Order;
        public int Symbol = -1; // -1 for internal or NYT
        public bool IsNyt;
        public Node? Parent;
        public Node? Left;
        public Node? Right;
    }

    private const int MaxNodes = 513; // 2 * 256 + 1

    public byte[] Encode(ReadOnlySpan<byte> input)
    {
        var tree = new AdaptiveTree();
        var bits = new List<int>();

        foreach (byte b in input)
        {
            if (tree.TryGetLeaf(b, out Node? leaf))
            {
                WritePath(leaf!, bits);
                tree.Update(leaf!);
            }
            else
            {
                WritePath(tree.Nyt, bits);
                for (int i = 7; i >= 0; i--)
                    bits.Add((b >> i) & 1);
                tree.InsertNewSymbol(b);
            }
        }

        // Pack bits with a 4-byte original length header so trailing padding bits are ignored.
        int byteCount = (bits.Count + 7) / 8;
        byte[] output = new byte[4 + byteCount];
        BitConverter.TryWriteBytes(output.AsSpan(0, 4), input.Length);

        for (int i = 0; i < bits.Count; i++)
        {
            if (bits[i] == 1)
                output[4 + (i / 8)] |= (byte)(1 << (7 - (i % 8)));
        }

        return output;
    }

    public byte[] Decode(ReadOnlySpan<byte> encoded)
    {
        if (encoded.Length < 4)
            throw new ArgumentException("Invalid encoded stream.", nameof(encoded));

        int originalLength = BitConverter.ToInt32(encoded.Slice(0, 4));
        byte[] output = new byte[originalLength];
        var tree = new AdaptiveTree();

        int bitPos = 0;
        int totalBits = (encoded.Length - 4) * 8;

        int ReadBit()
        {
            if (bitPos >= totalBits)
                throw new InvalidOperationException("Unexpected end of bitstream.");
            int b = encoded[4 + (bitPos / 8)];
            int bit = (b >> (7 - (bitPos % 8))) & 1;
            bitPos++;
            return bit;
        }

        for (int i = 0; i < originalLength; i++)
        {
            Node current = tree.Root;
            while (current.Left != null && current.Right != null)
            {
                current = ReadBit() == 0 ? current.Left : current.Right;
            }

            if (current.IsNyt)
            {
                int sym = 0;
                for (int b = 0; b < 8; b++)
                    sym = (sym << 1) | ReadBit();
                output[i] = (byte)sym;
                tree.InsertNewSymbol((byte)sym);
            }
            else
            {
                output[i] = (byte)current.Symbol;
                tree.Update(current);
            }
        }

        return output;
    }

    private static void WritePath(Node node, List<int> bits)
    {
        var stack = new Stack<int>();
        Node? cur = node;
        while (cur?.Parent != null)
        {
            stack.Push(cur.Parent.Right == cur ? 1 : 0);
            cur = cur.Parent;
        }
        while (stack.Count > 0)
            bits.Add(stack.Pop());
    }

    private sealed class AdaptiveTree
    {
        private readonly Node?[] _leaves = new Node?[256];
        private readonly List<Node> _nodes = new();
        private int _nextOrder = MaxNodes;

        public Node Root { get; }
        public Node Nyt { get; private set; }

        public AdaptiveTree()
        {
            Root = new Node { Order = _nextOrder--, IsNyt = true };
            Nyt = Root;
            _nodes.Add(Root);
        }

        public bool TryGetLeaf(byte symbol, out Node? leaf)
        {
            leaf = _leaves[symbol];
            return leaf != null;
        }

        public void InsertNewSymbol(byte symbol)
        {
            Node oldNyt = Nyt;
            oldNyt.IsNyt = false;

            var newNyt = new Node { Order = _nextOrder - 1, IsNyt = true, Parent = oldNyt };
            var symLeaf = new Node { Order = _nextOrder, Symbol = symbol, Parent = oldNyt };
            _nextOrder -= 2;

            oldNyt.Left = newNyt;
            oldNyt.Right = symLeaf;

            _nodes.Add(symLeaf);
            _nodes.Add(newNyt);
            _leaves[symbol] = symLeaf;
            Nyt = newNyt;

            Update(symLeaf);
        }

        public void Update(Node node)
        {
            Node? current = node;
            while (current != null)
            {
                Node leader = FindBlockLeader(current);
                if (leader != current && leader != current.Parent)
                {
                    SwapNodes(current, leader);
                }
                current.Weight++;
                current = current.Parent;
            }
        }

        private Node FindBlockLeader(Node node)
        {
            Node best = node;
            foreach (Node candidate in _nodes)
            {
                if (candidate.Weight == node.Weight && candidate.Order > best.Order)
                {
                    best = candidate;
                }
            }
            return best;
        }

        private static void SwapNodes(Node a, Node b)
        {
            Node? pa = a.Parent;
            Node? pb = b.Parent;
            if (pa == null || pb == null) return;

            if (pa.Left == a) pa.Left = b; else pa.Right = b;
            if (pb.Left == b) pb.Left = a; else pb.Right = a;

            a.Parent = pb;
            b.Parent = pa;
            (a.Order, b.Order) = (b.Order, a.Order);
        }
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
