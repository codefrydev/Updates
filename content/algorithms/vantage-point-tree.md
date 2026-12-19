---
title: "Vantage-point tree"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A metric space-partitioning binary tree that recursively splits points by distance to a chosen vantage point for nearest-neighbor search."
tags: ["Algorithms", "Data Structures"]
keywords: ["Vantage-point tree", "Algorithms", "Data Structures"]
cover:
    image: "algorithms/covers/vantage-point-tree.png"
    alt: "Vantage-point tree algorithm thumbnail"
---

A **vantage-point tree** (**VP-tree**) is a metric tree that organizes data in any metric space $(X, d)$ without requiring coordinate representations. At each node, it selects a **vantage point** $v$ and a distance threshold $\tau$ (typically the median distance from $v$ to the remaining points), partitioning the dataset into points inside the metric ball $\{x : d(v, x) \le \tau\}$ (left subtree) and points outside $\{x : d(v, x) > \tau\}$ (right subtree).

Because it relies solely on a distance function $d$ satisfying the **triangle inequality**, a VP-tree can index arbitrary objects—such as strings under edit distance, feature vectors, or sets under Jaccard distance—where coordinate-based trees like $k$-d trees do not apply.

## Search Algorithm and Triangle Inequality Pruning

{{< algo-sim algo="vantage-point-tree" family="numerical" gif="../../algorithms/gifs/vantage-point-tree.gif" alt="Step-by-step visualization of Vantage-point tree" >}}

Given a query point $q$ and the current best neighbor distance $r$ (for $k$-NN, the distance to the $k$-th closest candidate found so far):

1. Compute $d_q = d(v, q)$ and update the best candidate(s) with $v$.
2. **Primary branch:** If $d_q \le \tau$, search the **inside** (left) subtree first; otherwise, search the **outside** (right) subtree first.
3. **Pruning the opposite branch:** By the triangle inequality, any point $p$ in the opposite subtree satisfies
   $$d(q, p) \ge \lvert d(v, p) - d(v, q) \rvert \ge \lvert \tau - d_q \rvert.$$
   - If we searched the inside branch first ($d_q \le \tau$), we only need to search the outside branch if $d_q + r > \tau$.
   - If we searched the outside branch first ($d_q > \tau$), we only need to search the inside branch if $d_q - r \le \tau$.

More compactly, the opposite branch can be pruned whenever $\lvert \tau - d_q \rvert \ge r$ (once $k$ candidates have been collected).

## Complexity and Properties

| Operation | Average Time | Worst-Case Time | Space |
| :--- | :--- | :--- | :--- |
| Build | $O(n \log n)$ | $O(n^2)$ | $O(n)$ |
| Nearest Neighbor ($1$-NN) | $O(\log n)$ | $O(n)$ | $O(n)$ |
| Range Query | Output-dependent | $O(n)$ | $O(n)$ |

- **Median threshold ($\tau$):** Choosing $\tau$ as the median distance keeps the tree balanced with height $O(\log n)$.
- **High-dimensional curse:** In very high intrinsic dimensions, distances concentrate around the mean, reducing $\lvert \tau - d_q \rvert$ and forcing search to visit both subtrees frequently.
- **Generalizations:** Multi-vantage-point trees (**MVP-trees**) use multiple vantage points per node to reduce distance computations during queries.

## C# Implementation

```csharp
using System;
using System.Collections.Generic;

public sealed class VpTree<T>
{
    private sealed class Node
    {
        public T Point { get; }
        public double Threshold { get; }
        public Node? Left { get; set; }
        public Node? Right { get; set; }

        public Node(T point, double threshold)
        {
            Point = point;
            Threshold = threshold;
        }
    }

    private readonly Func<T, T, double> _distance;
    private readonly Node? _root;

    public VpTree(IEnumerable<T> items, Func<T, T, double> distance)
    {
        _distance = distance ?? throw new ArgumentNullException(nameof(distance));
        var list = new List<T>(items);
        _root = Build(list, 0, list.Count);
    }

    private Node? Build(List<T> items, int start, int end)
    {
        if (start >= end)
            return null;

        int count = end - start;
        if (count == 1)
            return new Node(items[start], 0.0);

        // Pick middle element as vantage point to avoid worst-case on sorted input
        int vpIndex = start + count / 2;
        (items[start], items[vpIndex]) = (items[vpIndex], items[start]);
        T vp = items[start];

        int restStart = start + 1;
        int restCount = end - restStart;
        var pairs = new (double dist, T item)[restCount];
        for (int i = 0; i < restCount; i++)
        {
            pairs[i] = (_distance(vp, items[restStart + i]), items[restStart + i]);
        }

        Array.Sort(pairs, static (a, b) => a.dist.CompareTo(b.dist));
        for (int i = 0; i < restCount; i++)
        {
            items[restStart + i] = pairs[i].item;
        }

        int midOffset = restCount / 2;
        double threshold = pairs[midOffset].dist;
        int split = restStart + midOffset;

        var node = new Node(vp, threshold)
        {
            Left = Build(items, restStart, split + 1),
            Right = Build(items, split + 1, end)
        };
        return node;
    }

    public List<(T Item, double Distance)> FindKNearest(T query, int k)
    {
        if (k <= 0)
            throw new ArgumentOutOfRangeException(nameof(k));

        // Max-heap by distance: negative priority keeps largest distance at top
        var heap = new PriorityQueue<T, double>();
        double tau = double.PositiveInfinity;

        Search(_root, query, k, heap, ref tau);

        var result = new List<(T, double)>(heap.Count);
        while (heap.TryDequeue(out T? item, out double negDist))
        {
            result.Add((item, -negDist));
        }
        result.Reverse();
        return result;
    }

    private void Search(
        Node? node,
        T query,
        int k,
        PriorityQueue<T, double> heap,
        ref double tau)
    {
        if (node is null)
            return;

        double dist = _distance(node.Point, query);
        if (dist < tau)
        {
            if (heap.Count == k)
                heap.Dequeue();
            heap.Enqueue(node.Point, -dist);
            if (heap.Count == k)
            {
                heap.TryPeek(out _, out double maxNegDist);
                tau = -maxNegDist;
            }
        }

        if (node.Left is null && node.Right is null)
            return;

        if (dist < node.Threshold)
        {
            if (dist - tau <= node.Threshold)
                Search(node.Left, query, k, heap, ref tau);
            if (dist + tau >= node.Threshold)
                Search(node.Right, query, k, heap, ref tau);
        }
        else
        {
            if (dist + tau >= node.Threshold)
                Search(node.Right, query, k, heap, ref tau);
            if (dist - tau <= node.Threshold)
                Search(node.Left, query, k, heap, ref tau);
        }
    }
}
```

## Related Guide

- [Data Structures Algorithms]({{< relref "searching-trees-and-data-structures" >}})
