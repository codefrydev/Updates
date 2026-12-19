---
title: "PQ tree"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A PQ tree is a rooted tree data structure that compactly represents all permutations of a set satisfying consecutive-ones constraints."
tags: ["Algorithms", "Data Structures"]
keywords: ["PQ tree", "Algorithms", "Data Structures"]
cover:
    image: "algorithms/covers/pq-tree.png"
    alt: "PQ tree algorithm thumbnail"
---

A **PQ tree** (Booth and Lueker, 1976) is a rooted, labeled tree that compactly represents a family of valid linear orderings (permutations) of a finite set $U$ of $n$ elements. Each element of $U$ appears as a leaf, and every internal node is labeled either **P** or **Q**:

- **P-node** (at least 2 children): Its children may be permuted in **any** order ($k!$ arrangements for $k$ children).
- **Q-node** (at least 3 children): Its children may appear in their stored order or its **exact reverse** ($2$ arrangements).

The **frontier** of a PQ tree is the sequence of leaves read from left to right. The set of all frontiers reachable by valid P-node permutations and Q-node reversals is the set of permutations represented by the tree.

## Notation and Example

{{< algo-sim algo="pq-tree" family="numerical" gif="../../algorithms/gifs/pq-tree.gif" alt="Step-by-step visualization of PQ tree" >}}

In compact parenthesized notation, `( ... )` denotes a P-node and `[ ... ]` denotes a Q-node.

For $U = \{1, 2, 3, 4, 5\}$, the tree `[1 (2 3 4) 5]` has a root Q-node with children `1`, `(2 3 4)`, and `5`. It represents $2 \times 3! = 12$ permutations:
- `1 2 3 4 5`, `1 2 4 3 5`, `1 3 2 4 5`, `1 3 4 2 5`, `1 4 2 3 5`, `1 4 3 2 5`
- and their exact reversals: `5 2 3 4 1`, `5 2 4 3 1`, `5 3 2 4 1`, `5 3 4 2 1`, `5 4 2 3 1`, `5 4 3 2 1`.

Notice that PQ trees are always closed under full reversal: if a permutation $\pi$ is represented by a PQ tree, its reverse $\pi^R$ is also represented.

## Operations, Complexity, and Applications

Given a subset $S \subseteq U$, the **reduction** operation `Reduce(S)` updates the tree so that it represents only those previously valid permutations in which all elements of $S$ appear **contiguously**. Booth and Lueker showed that a sequence of $m$ constraints $S_1, \dots, S_m$ over $n$ elements can be processed in:

$$O\left(n + \sum_{i=1}^{m} \lvert S_i \rvert\right) \text{ total time}$$

using bottom-up `EMPTY`/`FULL`/`PARTIAL` node labeling and local pattern-matching templates.

- **Applications**:
  - Testing a $(0,1)$-matrix for the **consecutive-ones property** (C1P)
  - Recognizing **interval graphs** in linear time
  - **Planarity testing** of graphs (Lempel–Even–Cederbaum algorithm)
  - Genome physical mapping (contig assembly from DNA fragments)
- **PC Trees**: An unrooted generalization using P-nodes and cyclic C-nodes, which simplifies planarity testing while simulating any $n$-element PQ tree with $n + 1$ elements.

## C# Implementation

Below is a C# representation of a PQ tree supporting construction, exact permutation counting, and frontier enumeration.

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

public enum PqNodeType { Leaf, P, Q }

public sealed class PqNode
{
    public PqNodeType Type { get; }
    public int? Value { get; }
    public List<PqNode> Children { get; } = new();

    private PqNode(PqNodeType type, int? value = null)
    {
        Type = type;
        Value = value;
    }

    public static PqNode Leaf(int value) => new(PqNodeType.Leaf, value);

    public static PqNode P(params PqNode[] children)
    {
        if (children.Length < 2)
            throw new ArgumentException("A P-node must have at least 2 children.");
        var node = new PqNode(PqNodeType.P);
        node.Children.AddRange(children);
        return node;
    }

    public static PqNode Q(params PqNode[] children)
    {
        if (children.Length < 3)
            throw new ArgumentException("A Q-node must have at least 3 children.");
        var node = new PqNode(PqNodeType.Q);
        node.Children.AddRange(children);
        return node;
    }

    public BigInteger CountPermutations()
    {
        if (Type == PqNodeType.Leaf)
            return BigInteger.One;

        BigInteger count = Type == PqNodeType.Q ? 2 : Factorial(Children.Count);
        foreach (var child in Children)
            count *= child.CountPermutations();
        return count;
    }

    public IEnumerable<int[]> EnumerateFrontiers()
    {
        if (Type == PqNodeType.Leaf)
        {
            yield return new[] { Value!.Value };
            yield break;
        }

        IEnumerable<IList<PqNode>> childOrders = Type == PqNodeType.Q
            ? new IList<PqNode>[] { Children, Children.AsEnumerable().Reverse().ToList() }
            : GetPermutations(Children);

        foreach (var order in childOrders)
        {
            foreach (var combined in CartesianProduct(order.Select(c => c.EnumerateFrontiers().ToList()).ToList()))
            {
                yield return combined.SelectMany(x => x).ToArray();
            }
        }
    }

    private static BigInteger Factorial(int n)
    {
        BigInteger res = BigInteger.One;
        for (int i = 2; i <= n; i++) res *= i;
        return res;
    }

    private static IEnumerable<IList<T>> GetPermutations<T>(IList<T> items)
    {
        if (items.Count == 1)
        {
            yield return new List<T> { items[0] };
            yield break;
        }
        for (int i = 0; i < items.Count; i++)
        {
            var rest = items.Where((_, idx) => idx != i).ToList();
            foreach (var perm in GetPermutations(rest))
            {
                perm.Insert(0, items[i]);
                yield return perm;
            }
        }
    }

    private static IEnumerable<List<int[]>> CartesianProduct(List<List<int[]>> lists, int depth = 0)
    {
        if (depth == lists.Count)
        {
            yield return new List<int[]>();
            yield break;
        }
        foreach (var item in lists[depth])
        {
            foreach (var tail in CartesianProduct(lists, depth + 1))
            {
                var next = new List<int[]>(lists.Count - depth) { item };
                next.AddRange(tail);
                yield return next;
            }
        }
    }

    public static void Main()
    {
        // Represents [1 (2 3 4) 5]
        var tree = Q(
            Leaf(1),
            P(Leaf(2), Leaf(3), Leaf(4)),
            Leaf(5)
        );

        Console.WriteLine($"Total valid permutations: {tree.CountPermutations()}");
        foreach (var frontier in tree.EnumerateFrontiers())
        {
            Console.WriteLine(string.Join(" ", frontier));
        }
    }
}
```

## Related Guide

- [Data Structures Algorithms]({{< relref "searching-trees-and-data-structures" >}})
