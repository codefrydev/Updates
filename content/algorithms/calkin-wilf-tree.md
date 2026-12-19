---
title: "Calkin–Wilf tree"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "The Calkin–Wilf tree is an infinite binary tree in which every positive rational number appears exactly once in lowest terms."
tags: ["Algorithms", "Data Structures"]
keywords: ["Calkin–Wilf tree", "Stern diatomic series", "fusc", "Rational Numbers", "Continued Fractions"]
cover:
    image: "algorithms/covers/calkin-wilf-tree.png"
    alt: "Calkin–Wilf tree algorithm thumbnail"
---

The **Calkin–Wilf tree** is an infinite binary tree whose vertices are in one-to-one correspondence with the positive rational numbers $\mathbb{Q}_{>0}$, with every fraction automatically appearing in lowest terms. It provides a simple enumeration of all positive rationals and a direct $O(\log n)$ indexing scheme via **Stern's diatomic series**.

## Tree Structure

{{< algo-sim algo="calkin-wilf-tree" family="numerical" gif="../../algorithms/gifs/calkin-wilf-tree.gif" alt="Step-by-step visualization of Calkin–Wilf tree" >}}

The tree is rooted at $\frac{1}{1}$. Every vertex $\frac{a}{b}$ (with $\gcd(a, b) = 1$) has two children:

- **Left child** ($< 1$): $\dfrac{a}{a + b}$
- **Right child** ($> 1$): $\dfrac{a + b}{b}$

Conversely, the parent of any vertex $\frac{a}{b} \ne \frac{1}{1}$ is:

$$\operatorname{parent}\!\left(\frac{a}{b}\right) = \begin{cases} \dfrac{a}{b - a}, & \text{if } a < b \cr \dfrac{a - b}{b}, & \text{if } a > b \end{cases}$$

This parent rule is identical to the subtraction-based Euclidean algorithm. Because $\gcd(a, b) = \gcd(a, b - a) = \gcd(a - b, b)$, every generated fraction remains reduced, and every positive rational $\frac{a}{b}$ reaches $\frac{1}{1}$ in finitely many steps, proving that every positive rational appears **exactly once**.

## Breadth-First Sequence & `fusc`

A breadth-first traversal of the Calkin–Wilf tree yields the **Calkin–Wilf sequence**:

$$\frac{1}{1},\; \frac{1}{2},\; \frac{2}{1},\; \frac{1}{3},\; \frac{3}{2},\; \frac{2}{3},\; \frac{3}{1},\; \frac{1}{4},\; \frac{4}{3},\; \frac{3}{5},\; \dots$$

Notice that the denominator of each term equals the numerator of the next. The sequence satisfies the $O(1)$-step recurrence ($q_1 = 1$):

$$q_{i+1} = \frac{1}{2\lfloor q_i \rfloor - q_i + 1}$$

In integer form, if $q_i = \frac{a_i}{b_i}$ and $k = \lfloor a_i / b_i \rfloor$, then $q_{i+1} = \frac{b_i}{(2k + 1)b_i - a_i}$.

### Stern's Diatomic Series (`fusc`)

The $n$-th rational ($n \ge 1$) in the breadth-first traversal is also given by:

$$q_n = \frac{\operatorname{fusc}(n)}{\operatorname{fusc}(n + 1)}$$

where Stern's diatomic function $\operatorname{fusc}$ is defined by $\operatorname{fusc}(0) = 0$, $\operatorname{fusc}(1) = 1$, and:

$$\begin{aligned}
\operatorname{fusc}(2n) &= \operatorname{fusc}(n) \cr
\operatorname{fusc}(2n + 1) &= \operatorname{fusc}(n) + \operatorname{fusc}(n + 1)
\end{aligned}$$

Following the binary representation of $n$ from the most significant bit (after the leading `1`) down to the least significant bit—moving left on `0` and right on `1`—locates $q_n$ in $O(\log n)$ steps. Equivalently, the run-length encoding of the binary bits of $n$ (from LSB to MSB) gives the continued fraction of $q_n$.

## Complexity & Comparison with Stern–Brocot

| Property | Calkin–Wilf Tree | Stern–Brocot Tree |
| --- | --- | --- |
| Vertices per level | Identical set of rationals | Identical set of rationals (bit-reversed order) |
| Ordering | Heap-like (not a BST) | Binary Search Tree (inorder is sorted) |
| Next in BFS | $O(1)$ arithmetic recurrence | Requires tree traversal or mediants |
| $n$-th BFS element | $O(\log n)$ time, $O(1)$ space | $O(\log n)$ via bit-reversal of $n$ |

## C# Implementation

```csharp
using System;
using System.Collections.Generic;
using System.Numerics;

public static class CalkinWilfTree
{
    public readonly record struct Rational(long Numerator, long Denominator)
    {
        public override string ToString() => $"{Numerator}/{Denominator}";
    }

    public static (Rational Left, Rational Right) GetChildren(Rational node) =>
        (new Rational(node.Numerator, node.Numerator + node.Denominator),
         new Rational(node.Numerator + node.Denominator, node.Denominator));

    public static Rational GetParent(Rational node)
    {
        if (node.Numerator == 1 && node.Denominator == 1)
            throw new InvalidOperationException("Root 1/1 has no parent.");

        return node.Numerator < node.Denominator
            ? new Rational(node.Numerator, node.Denominator - node.Numerator)
            : new Rational(node.Numerator - node.Denominator, node.Denominator);
    }

    // Computes the 1-based n-th Calkin-Wilf rational in O(log n) time.
    public static Rational GetNth(long n)
    {
        if (n < 1)
            throw new ArgumentOutOfRangeException(nameof(n), "Index must be >= 1.");

        long a = 1;
        long b = 1;
        int highestBit = 63 - BitOperations.LeadingZeroCount((ulong)n);

        for (int bit = highestBit - 1; bit >= 0; bit--)
        {
            if (((n >> bit) & 1) == 0)
                b += a; // Go left: a / (a + b)
            else
                a += b; // Go right: (a + b) / b
        }

        return new Rational(a, b);
    }

    // Generates the first `count` terms of the Calkin-Wilf sequence in O(1) per term.
    public static IEnumerable<Rational> GenerateSequence(int count)
    {
        long a = 1;
        long b = 1;
        for (int i = 0; i < count; i++)
        {
            yield return new Rational(a, b);
            long k = a / b;
            long nextB = (2 * k + 1) * b - a;
            a = b;
            b = nextB;
        }
    }
}
```

## Related Guide

- [Data Structures Algorithms]({{< relref "searching-trees-and-data-structures" >}})
