---
title: "Tree sort"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Tree sort builds a binary search tree from the input elements and outputs them in sorted order via an in-order traversal."
tags: ["Algorithms", "Sorting"]
keywords: ["Tree sort", "Algorithms", "Sorting"]
cover:
    image: "algorithms/covers/tree-sort.png"
    alt: "Tree sort algorithm thumbnail"
---

**Tree sort** is a comparison-based sorting algorithm that inserts all elements of an input sequence into a **binary search tree (BST)** and then performs an **in-order traversal** to output the elements in ascending order.

Its primary advantage over batch sorting algorithms is **online sorting**: after each insertion, the tree maintains the sorted order of all elements seen so far, allowing incremental queries or insertions at any time.

## How It Works

{{< algo-sim algo="tree-sort" family="sorting" gif="../../algorithms/gifs/tree-sort.gif" alt="Step-by-step visualization of Tree sort" >}}

1. **Build the BST**: Starting from an empty tree, insert each element $x_i$ into the BST according to the binary search tree property (smaller elements go to the left subtree; greater or equal elements go to the right subtree to preserve stability when traversed in-order).
2. **In-Order Traversal**: Traverse the left subtree, emit the current node's value, and traverse the right subtree. Because every left descendant is $\le$ the node and every right descendant is $\ge$ the node, the emitted sequence is sorted.

## Complexity and Trade-Offs

| Variant | Best / Average Time | Worst-Case Time | Auxiliary Space |
| --- | --- | --- | --- |
| Unbalanced BST | $O(n \log n)$ | $O(n^2)$ (sorted/reverse input) | $O(n)$ |
| Self-balancing BST (AVL / Red-Black) | $O(n \log n)$ | $O(n \log n)$ | $O(n)$ |
| Splay Tree (**Splaysort**) | $O(n \log n)$ (adaptive: $O(n)$ on sorted) | $O(n \log n)$ amortized | $O(n)$ |

- **Comparison with Quicksort**: Inserting into an unbalanced BST performs the exact same element comparisons as Quicksort (each node acts as a pivot for its subtree), but Quicksort operates **in-place** with contiguous array access and $O(\log n)$ stack space.
- **Memory & Cache Overhead**: Tree sort allocates $O(n)$ heap nodes with child pointers, causing poorer cache locality than Quicksort, Heapsort, or Timsort for static one-time sorting.

## C# Implementation

Using iterative insertion and an explicit stack for the in-order traversal avoids recursion-depth limits even on degenerate (already sorted) inputs.

```csharp
using System;
using System.Collections.Generic;

public static class TreeSort
{
    private sealed class Node<T>
    {
        public T Value;
        public Node<T>? Left;
        public Node<T>? Right;

        public Node(T value) => Value = value;
    }

    public static void Sort<T>(T[] array) where T : IComparable<T>
    {
        if (array.Length < 2)
            return;

        Node<T>? root = null;
        foreach (T item in array)
            root = InsertIterative(root, item);

        // Iterative in-order traversal
        var stack = new Stack<Node<T>>();
        Node<T>? curr = root;
        int idx = 0;

        while (curr is not null || stack.Count > 0)
        {
            while (curr is not null)
            {
                stack.Push(curr);
                curr = curr.Left;
            }

            curr = stack.Pop();
            array[idx++] = curr.Value;
            curr = curr.Right;
        }
    }

    private static Node<T> InsertIterative<T>(Node<T>? root, T value)
        where T : IComparable<T>
    {
        var newNode = new Node<T>(value);
        if (root is null)
            return newNode;

        Node<T> curr = root;
        while (true)
        {
            if (value.CompareTo(curr.Value) < 0)
            {
                if (curr.Left is null)
                {
                    curr.Left = newNode;
                    return root;
                }
                curr = curr.Left;
            }
            else
            {
                if (curr.Right is null)
                {
                    curr.Right = newNode;
                    return root;
                }
                curr = curr.Right;
            }
        }
    }
}
```

## Related Guide

- [Sorting Algorithms]({{< relref "sorting-and-selection" >}})
