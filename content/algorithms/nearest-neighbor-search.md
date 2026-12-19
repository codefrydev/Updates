---
title: "Nearest neighbor search"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Nearest neighbor search (NNS) finds the closest point in a dataset to a query point under a distance or dissimilarity metric, using exact spatial trees or approximate high-dimensional indexes."
tags: ["Algorithms", "Data Structures"]
keywords: ["Nearest neighbor search", "k-NN", "k-d tree", "Algorithms", "Data Structures"]
cover:
    image: "algorithms/covers/nearest-neighbor-search.png"
    alt: "Nearest neighbor search algorithm thumbnail"
---

**Nearest neighbor search (NNS)** is the proximity search problem of finding the point in a dataset $S$ that is closest to a given query point $q$. Formally, given a set $S$ of $N$ points in a space $M$ with a dissimilarity function $d : M \times M \to \mathbb{R}_{\ge 0}$ and a query $q \in M$, NNS seeks:

$$p^* = \arg\min_{p \in S} d(q, p)$$

A direct generalization is **$k$-nearest neighbor ($k$-NN) search**, which returns the $k$ closest points to $q$. Most commonly, $M = \mathbb{R}^D$ and $d$ is a metric such as Euclidean ($L_2$) or Manhattan ($L_1$) distance, though non-metric dissimilarities such as cosine distance or Bregman divergences are also used.

## Exact Methods

{{< algo-sim algo="nearest-neighbor-search" family="numerical" gif="../../algorithms/gifs/nearest-neighbor-search.gif" alt="Step-by-step visualization of Nearest neighbor search" >}}

### Linear Scan

The simplest approach computes $d(q, p)$ for every $p \in S$ and tracks the best candidate. This requires $O(D N)$ time per query and $O(1)$ auxiliary space. For Euclidean distance, comparing squared distances $\sum_{i=1}^D (q_i - p_i)^2$ avoids taking square roots while preserving order. Despite its simplicity, linear scan is cache-friendly and often outperforms tree indexes in high dimensions ($D \gtrsim 20$) due to the **curse of dimensionality**.

### Space-Partitioning Trees ($k$-d Tree, VP-Tree, R-Tree)

In low-dimensional spaces, branch-and-bound spatial structures prune large subsets of $S$ without evaluating them:

- **$k$-d tree**: Recursively bisects $\mathbb{R}^D$ along axis-aligned hyperplanes. During a query, the branch containing $q$ is searched first; the sibling branch is visited only if the distance from $q$ to the splitting hyperplane is less than the current best distance. Average query time is $O(\log N)$ for fixed low $D$, with worst-case $O(D N^{1 - 1/D})$.
- **Vantage-point (VP) tree**: Partitions any general metric space using distances to chosen vantage points, relying only on the triangle inequality.
- **R-tree**: Groups nearby points into bounding boxes, supporting dynamic insertions and deletions.

## Approximate Nearest Neighbor (ANN) Search

A $c$-approximate NNS algorithm ($c > 1$) is permitted to return a point $p$ satisfying $d(q, p) \le c \cdot d(q, p^*)$. Trading exactness for speed enables sub-linear query times in high-dimensional vector spaces (e.g., embeddings for semantic search and retrieval-augmented generation):

| Method | Core Idea | Trade-off |
| :--- | :--- | :--- |
| **Proximity Graphs (HNSW, NSW)** | Greedy traversal over a multi-layer neighborhood graph | High recall and fast queries; higher memory footprint |
| **Locality-Sensitive Hashing (LSH)** | Hash functions that collide nearby points with high probability | Sub-linear theoretical bounds; needs tuning for recall |
| **Quantization (PQ, VA-file)** | Compress vectors into compact codes to filter candidates | Low RAM usage; slight accuracy loss from quantization |

## C# Implementation ($k$-d Tree)

```csharp
using System;

public static class NearestNeighborSearch
{
    private sealed class Node
    {
        public double[] Point { get; }
        public int Axis { get; }
        public Node? Left { get; set; }
        public Node? Right { get; set; }

        public Node(double[] point, int axis)
        {
            Point = point;
            Axis = axis;
        }
    }

    public sealed class KdTree
    {
        private readonly Node? _root;
        private readonly int _dimensions;

        public KdTree(double[][] points)
        {
            if (points.Length == 0)
                throw new ArgumentException("Point set cannot be empty.", nameof(points));

            _dimensions = points[0].Length;
            var copy = (double[][])points.Clone();
            _root = Build(copy, 0, copy.Length - 1, depth: 0);
        }

        private Node? Build(double[][] points, int left, int right, int depth)
        {
            if (left > right)
                return null;

            int axis = depth % _dimensions;
            int mid = left + (right - left) / 2;

            Array.Sort(points, left, right - left + 1,
                Comparer<double[]>.Create((a, b) => a[axis].CompareTo(b[axis])));

            var node = new Node(points[mid], axis)
            {
                Left = Build(points, left, mid - 1, depth + 1),
                Right = Build(points, mid + 1, right, depth + 1)
            };
            return node;
        }

        public (double[] Point, double Distance) FindNearest(double[] query)
        {
            if (_root is null)
                throw new InvalidOperationException("Tree is empty.");

            double[] bestPoint = _root.Point;
            double bestDistSq = double.PositiveInfinity;

            Search(_root, query, ref bestPoint, ref bestDistSq);
            return (bestPoint, Math.Sqrt(bestDistSq));
        }

        private static void Search(Node? node, double[] query, ref double[] bestPoint, ref double bestDistSq)
        {
            if (node is null)
                return;

            double distSq = SquaredDistance(query, node.Point);
            if (distSq < bestDistSq)
            {
                bestDistSq = distSq;
                bestPoint = node.Point;
            }

            double diff = query[node.Axis] - node.Point[node.Axis];
            Node? near = diff <= 0 ? node.Left : node.Right;
            Node? far = diff <= 0 ? node.Right : node.Left;

            Search(near, query, ref bestPoint, ref bestDistSq);

            // Prune far branch unless the splitting hyperplane is closer than bestDistSq.
            if (diff * diff < bestDistSq)
                Search(far, query, ref bestPoint, ref bestDistSq);
        }

        private static double SquaredDistance(double[] a, double[] b)
        {
            double sum = 0;
            for (int i = 0; i < a.Length; i++)
            {
                double d = a[i] - b[i];
                sum += d * d;
            }
            return sum;
        }
    }
}
```

## Related Guide

- [Data Structures Algorithms]({{< relref "searching-trees-and-data-structures" >}})
