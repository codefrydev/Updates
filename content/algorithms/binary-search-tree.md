---
title: "Binary search tree"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Ordered binary tree supporting search, insertion, deletion, and in-order traversal, with a generic C# implementation."
tags: ["Algorithms", "Data Structures", "Trees"]
keywords: ["Binary search tree", "BST", "In-order traversal", "C#"]
cover:
    image: "algorithms/covers/binary-search-tree.png"
    alt: "Binary search tree algorithm thumbnail"
---

A **binary search tree (BST)** is a rooted binary tree where every node's key is strictly greater than all keys in its left subtree and strictly less than all keys in its right subtree.

## Complexity

{{< algo-sim algo="binary-search-tree" family="search" gif="../../algorithms/gifs/binary-search-tree.gif" alt="Step-by-step visualization of Binary search tree" >}}

| Operation | Average (Balanced) | Worst (Skewed) |
| --- | --- | --- |
| Search / Insert / Delete | $O(\log n)$ | $O(n)$ |
| In-order traversal | $O(n)$ | $O(n)$ |

An **in-order traversal** (left, node, right) yields keys in sorted ascending order. To guarantee $O(\log n)$ worst-case height, self-balancing variants such as **Red–Black trees** (`.NET SortedSet<T>` / `SortedDictionary<TKey, TValue>`), **AVL trees**, or **Treaps** are used in practice.

## C# Implementation

```csharp
using System;
using System.Collections.Generic;

public sealed class BinarySearchTree<T> where T : IComparable<T>
{
    private sealed class Node(T key)
    {
        public T Key = key;
        public Node? Left;
        public Node? Right;
    }

    private Node? _root;

    public bool Contains(T key)
    {
        var curr = _root;
        while (curr is not null)
        {
            int cmp = key.CompareTo(curr.Key);
            if (cmp == 0) return true;
            curr = cmp < 0 ? curr.Left : curr.Right;
        }
        return false;
    }

    public void Insert(T key) => _root = Insert(_root, key);

    private static Node Insert(Node? node, T key)
    {
        if (node is null) return new Node(key);
        int cmp = key.CompareTo(node.Key);
        if (cmp < 0) node.Left = Insert(node.Left, key);
        else if (cmp > 0) node.Right = Insert(node.Right, key);
        return node;
    }

    public void Remove(T key) => _root = Remove(_root, key);

    private static Node? Remove(Node? node, T key)
    {
        if (node is null) return null;
        int cmp = key.CompareTo(node.Key);
        if (cmp < 0) node.Left = Remove(node.Left, key);
        else if (cmp > 0) node.Right = Remove(node.Right, key);
        else
        {
            if (node.Left is null) return node.Right;
            if (node.Right is null) return node.Left;

            // Replace with in-order successor (minimum of right subtree)
            var min = node.Right;
            while (min.Left is not null) min = min.Left;
            node.Key = min.Key;
            node.Right = Remove(node.Right, min.Key);
        }
        return node;
    }

    public IEnumerable<T> InOrder()
    {
        var stack = new Stack<Node>();
        var curr = _root;
        while (curr is not null || stack.Count > 0)
        {
            while (curr is not null) { stack.Push(curr); curr = curr.Left; }
            curr = stack.Pop();
            yield return curr.Key;
            curr = curr.Right;
        }
    }
}
```

## Related Guide

- [Data Structures & Searching]({{< relref "searching-trees-and-data-structures" >}})
