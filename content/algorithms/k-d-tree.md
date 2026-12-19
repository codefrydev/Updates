---
title: "K-d tree"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A k-d tree (k-dimensional tree) is a space-partitioning binary tree for organizing points in k-dimensional space to accelerate nearest-neighbor and range queries."
tags: ["Algorithms", "Data Structures"]
keywords: ["K-d tree", "Algorithms", "Data Structures"]
cover:
    image: "algorithms/covers/k-d-tree.png"
    alt: "K-d tree algorithm thumbnail"
---

A **$k$-d tree** (short for *$k$-dimensional tree*) is a space-partitioning binary search tree that organizes points in $\mathbb{R}^k$. Every internal node stores a $k$-dimensional point and implicitly defines an axis-aligned splitting hyperplane perpendicular to one of the $k$ coordinate axes.

- Points with a coordinate smaller than the node's value along the split axis go into the **left subtree**.
- Points with a coordinate greater than or equal to the node's value go into the **right subtree**.

## Construction

{{< algo-sim algo="k-d-tree" family="numerical" gif="../../algorithms/gifs/k-d-tree.gif" alt="Step-by-step visualization of K-d tree" >}}

A balanced $k$-d tree is built recursively from a static point set:

1. Select the split axis at depth $d$ as $\text{axis} = d \bmod k$ (or choose the axis with the largest spread).
2. Find the **median** point along `axis` and store it at the current node.
3. Recursively build the left subtree from points before the median and the right subtree from points after the median.

## Nearest Neighbor Search

Given a query point $q$, nearest-neighbor search finds the closest point in the tree without scanning all $n$ points:

1. **Descend**: Traverse down the tree from the root to a leaf by comparing $q[\text{axis}]$ against each node's split coordinate.
2. **Unwind and prune**: At each node on the way back up:
   - Update `best` if the current node is closer to $q$ than `bestDistSq`.
   - Check whether the hypersphere centered at $q$ with radius $\sqrt{\text{bestDistSq}}$ crosses the splitting hyperplane:
     $$(q[\text{axis}] - \text{node}[\text{axis}])^2 < \text{bestDistSq}$$
   - If it crosses, search the opposite subtree; otherwise, prune that entire branch.

## Complexity and the Curse of Dimensionality

| Operation | Average / Balanced | Worst Case |
| :--- | :--- | :--- |
| **Build (with linear median)** | $O(n \log n)$ | $O(n \log n)$ |
| **Build (sorting per level)** | $O(n \log^2 n)$ | $O(n \log^2 n)$ |
| **Nearest Neighbor Search** | $O(\log n)$ (low $k$) | $O(n)$ |
| **Orthogonal Range Search** | $O(k \cdot n^{1 - 1/k} + m)$ | $O(n)$ |

Here $m$ is the number of points reported by the range query. In high dimensions, pruning becomes ineffective because almost every hypersphere intersects most splitting planes; as a rule of thumb, $k$-d trees require $n \gg 2^k$ to outperform a linear scan. For high-dimensional data, approximate nearest-neighbor structures (such as HNSW or LSH) are preferred.

## C# Implementation

```csharp
using System;
using System.Collections.Generic;

public sealed class KdTree
{
    private sealed class Node
    {
        public required double[] Point { get; init; }
        public int Axis { get; init; }
        public Node? Left { get; set; }
        public Node? Right { get; set; }
    }

    private readonly int _dimensions;
    private readonly Node? _root;

    public KdTree(IEnumerable<double[]> points, int dimensions)
    {
        if (dimensions <= 0) throw new ArgumentOutOfRangeException(nameof(dimensions));
        _dimensions = dimensions;

        var list = new List<double[]>();
        foreach (var p in points)
        {
            if (p.Length != dimensions)
                throw new ArgumentException($"All points must have {dimensions} dimensions.");
            list.Add((double[])p.Clone());
        }

        _root = Build(list, 0, list.Count - 1, 0);
    }

    private Node? Build(List<double[]> pts, int left, int right, int depth)
    {
        if (left > right) return null;

        int axis = depth % _dimensions;
        int count = right - left + 1;
        pts.Sort(left, count, Comparer<double[]>.Create((a, b) => a[axis].CompareTo(b[axis])));

        int mid = left + (right - left) / 2;
        return new Node
        {
            Point = pts[mid],
            Axis = axis,
            Left = Build(pts, left, mid - 1, depth + 1),
            Right = Build(pts, mid + 1, right, depth + 1)
        };
    }

    public (double[]? Point, double Distance) NearestNeighbor(double[] query)
    {
        if (query.Length != _dimensions)
            throw new ArgumentException($"Query must have {_dimensions} dimensions.");
        if (_root is null) return (null, double.PositiveInfinity);

        double[]? bestPoint = null;
        double bestDistSq = double.PositiveInfinity;
        SearchNearest(_root, query, ref bestPoint, ref bestDistSq);

        return (bestPoint is null ? null : (double[])bestPoint.Clone(), Math.Sqrt(bestDistSq));
    }

    private void SearchNearest(Node? node, double[] query, ref double[]? bestPoint, ref double bestDistSq)
    {
        if (node is null) return;

        double distSq = DistanceSquared(query, node.Point);
        if (distSq < bestDistSq)
        {
            bestDistSq = distSq;
            bestPoint = node.Point;
        }

        double diff = query[node.Axis] - node.Point[node.Axis];
        Node? near = diff < 0 ? node.Left : node.Right;
        Node? far = diff < 0 ? node.Right : node.Left;

        SearchNearest(near, query, ref bestPoint, ref bestDistSq);

        if (diff * diff < bestDistSq)
        {
            SearchNearest(far, query, ref bestPoint, ref bestDistSq);
        }
    }

    private static double DistanceSquared(double[] a, double[] b)
    {
        double sum = 0.0;
        for (int i = 0; i < a.Length; i++)
        {
            double d = a[i] - b[i];
            sum += d * d;
        }
        return sum;
    }
}
```

## Related Guide

- [Data Structures Algorithms]({{< relref "searching-trees-and-data-structures" >}})
