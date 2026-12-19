---
title: "Treap"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A treap is a randomized binary search tree that pairs each key with a random priority, maintaining both BST order on keys and heap order on priorities."
tags: ["Algorithms", "Data Structures"]
keywords: ["Treap", "Algorithms", "Data Structures"]
cover:
    image: "algorithms/covers/treap.png"
    alt: "Treap algorithm thumbnail"
---

A **treap** (a portmanteau of *tree* and *heap*), introduced by Raimund Seidel and Cecilia R. Aragon in 1989, is a randomized binary search tree that maintains a dynamic set of ordered keys. Each node stores a **key** and a randomly assigned **priority**, simultaneously satisfying:

1. **Binary Search Tree (BST) invariant** on keys: for every node $x$, all keys in $x.\text{left}$ are $< x.\text{key}$ and all keys in $x.\text{right}$ are $> x.\text{key}$.
2. **Heap invariant** on priorities (max-heap convention): for every non-root node $x$, $x.\text{priority} \le x.\text{parent}.\text{priority}$.

Because inserting nodes in decreasing order of random priority yields the exact same tree structure as inserting keys in a random permutation, a treap's shape has the same probability distribution as a **random binary search tree**. With high probability, its height is $O(\log n)$.

## Operations

{{< algo-sim algo="treap" family="numerical" gif="../../algorithms/gifs/treap.gif" alt="Step-by-step visualization of Treap" >}}

### Search, Insert, and Delete
- **Search**: Standard BST search ignoring priorities.
- **Insert**: Assign a random priority, insert as a leaf via BST order, and perform **tree rotations** upward while the node's priority exceeds its parent's priority.
- **Delete**: Locate the node and rotate it downward (always promoting the child with the higher priority) until it becomes a leaf, then remove it.

### Split and Join (Implicit & Bulk Operations)
Treaps naturally support **Split** and **Join** in $O(\log n)$ expected time, which serve as building blocks for persistent trees, parallel set **Union**, **Intersection**, and **Difference** in $O\bigl(m \log(n/m + 1)\bigr)$ time (for $m \le n$):

- **$\text{Split}(T, k)$**: Partitions treap $T$ into $(L, R)$ where $L$ contains all keys $\le k$ (or $< k$) and $R$ contains all keys $> k$.
- **$\text{Join}(L, R)$**: Merges two treaps $L$ and $R$ (where $\max(L) < \min(R)$) into a single treap by comparing root priorities recursively.

## Complexity

| Operation | Expected Time | Worst-Case Time | Space |
| --- | --- | --- | --- |
| Search / Insert / Delete | $O(\log n)$ | $O(n)$ (negligible probability) | $O(n)$ total |
| Split / Join | $O(\log n)$ | $O(n)$ | $O(\log n)$ recursion |
| Build from sorted array | $O(n)$ | $O(n)$ | $O(n)$ |
| Set Union / Intersection | $O\bigl(m \log(n/m + 1)\bigr)$ | $O(n + m)$ | $O(\log n)$ |

Unlike **randomized binary search trees** (Martínez & Roura), which store subtree sizes and make $O(\log n)$ random choices per update, a treap requires only one random number per insertion and preserves historical tree shape across insert/delete sequences.

## C# Implementation

```csharp
using System;

public sealed class Treap<TKey> where TKey : IComparable<TKey>
{
    private sealed class Node
    {
        public TKey Key;
        public int Priority;
        public Node? Left;
        public Node? Right;

        public Node(TKey key, int priority)
        {
            Key = key;
            Priority = priority;
        }
    }

    private readonly Random _rng = new();
    private Node? _root;

    public bool Contains(TKey key)
    {
        Node? curr = _root;
        while (curr is not null)
        {
            int cmp = key.CompareTo(curr.Key);
            if (cmp == 0)
                return true;
            curr = cmp < 0 ? curr.Left : curr.Right;
        }
        return false;
    }

    public void Insert(TKey key)
    {
        if (Contains(key))
            return;

        var newNode = new Node(key, _rng.Next());
        var (left, right) = Split(_root, key);
        _root = Merge(Merge(left, newNode), right);
    }

    public bool Delete(TKey key)
    {
        bool removed = false;
        _root = Delete(_root, key, ref removed);
        return removed;
    }

    private static (Node? Left, Node? Right) Split(Node? node, TKey key)
    {
        if (node is null)
            return (null, null);

        if (key.CompareTo(node.Key) < 0)
        {
            var (l, r) = Split(node.Left, key);
            node.Left = r;
            return (l, node);
        }
        else
        {
            var (l, r) = Split(node.Right, key);
            node.Right = l;
            return (node, r);
        }
    }

    private static Node? Merge(Node? left, Node? right)
    {
        if (left is null) return right;
        if (right is null) return left;

        if (left.Priority > right.Priority)
        {
            left.Right = Merge(left.Right, right);
            return left;
        }
        else
        {
            right.Left = Merge(left, right.Left);
            return right;
        }
    }

    private static Node? Delete(Node? node, TKey key, ref bool removed)
    {
        if (node is null)
            return null;

        int cmp = key.CompareTo(node.Key);
        if (cmp < 0)
        {
            node.Left = Delete(node.Left, key, ref removed);
            return node;
        }
        if (cmp > 0)
        {
            node.Right = Delete(node.Right, key, ref removed);
            return node;
        }

        removed = true;
        return Merge(node.Left, node.Right);
    }
}
```

## Related Guide

- [Data Structures Algorithms]({{< relref "searching-trees-and-data-structures" >}})
