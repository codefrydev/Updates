---
title: "Stern–Brocot tree"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "The Stern–Brocot tree is an infinite complete binary search tree containing every positive rational number in lowest terms exactly once via mediants."
tags: ["Algorithms", "Data Structures"]
keywords: ["Stern–Brocot tree", "Algorithms", "Data Structures"]
cover:
    image: "algorithms/covers/stern-brocot-tree.png"
    alt: "Stern–Brocot tree algorithm thumbnail"
---

The **Stern–Brocot tree** is an infinite complete binary search tree whose vertices are in one-to-one correspondence with all positive rational numbers $\mathbb{Q}_{>0}$ in lowest terms. Discovered independently by Moritz Stern (1858) and Achille Brocot (1861), it orders rationals from left to right and yields optimal rational approximations with bounded denominators.

## Generating Rule via Mediants

{{< algo-sim algo="stern-brocot-tree" family="numerical" gif="../../algorithms/gifs/stern-brocot-tree.gif" alt="Step-by-step visualization of Stern–Brocot tree" >}}

Every node in the tree is associated with a triple of fractions $\left(\frac{a}{b}, \frac{c}{d}, \frac{e}{f}\right)$, where $\frac{c}{d}$ is the node's value, $\frac{a}{b}$ is its closest smaller ancestor (initially $\frac{0}{1}$), and $\frac{e}{f}$ is its closest larger ancestor (initially $\frac{1}{0}$, representing $+\infty$). The node's value is always the **mediant** of its bounds:

$$\frac{a}{b} \oplus \frac{e}{f} = \frac{a + e}{b + f}$$

Starting from the root $\left(\frac{0}{1}, \frac{1}{1}, \frac{1}{0}\right)$, each node $\left(\frac{a}{b}, \frac{c}{d}, \frac{e}{f}\right)$ produces two children:

- **Left child:** $\left(\frac{a}{b}, \frac{a + c}{b + d}, \frac{c}{d}\right)$
- **Right child:** $\left(\frac{c}{d}, \frac{c + e}{d + f}, \frac{e}{f}\right)$

Because the determinant invariant $bc - ad = 1$ holds at the root ($1 \cdot 1 - 0 \cdot 1 = 1$) and is preserved by the mediant step:
$$(a + c)d - (b + d)c = ad - bc$$
every fraction generated in the tree is automatically in **lowest terms** ($\gcd(c, d) = 1$).

## Continued Fractions and Binary Search

Every positive rational $q = [a_0; a_1, \dots, a_k]$ (in canonical form with $a_k > 1$ when $k \ge 1$) has a unique path from the root $\frac{1}{1}$ encoded by $a_0$ right steps, $a_1$ left steps, $a_2$ right steps, and so on, ending with $a_k - 1$ steps. The depth of $q$ in the tree is $\left(\sum_{i=0}^k a_i\right) - 1$.

To locate any target $x \in \mathbb{R}_{>0}$ or rational $q = p/r$:
1. Initialize $L = \frac{0}{1}$ and $H = \frac{1}{0}$.
2. Compute the mediant $M = L \oplus H$.
3. If $M < x$, set $L \leftarrow M$ (go right); if $M > x$, set $H \leftarrow M$ (go left); if $M = x$, stop.

The sequence of visited mediants forms the **best rational approximations** to $x$ with denominators no larger than those encountered so far.

## Properties and Relations

- **Farey Sequences:** The left subtree of $\frac{1}{1}$ contains all rationals in $(0, 1)$. An in-order traversal pruning nodes with denominator $> n$ yields the Farey sequence $F_n$.
- **Row Sum Identity:** For all rationals $\frac{p_1}{q_1}, \dots, \frac{p_m}{q_m}$ at the same depth $d$, $\sum_{k=1}^m \frac{1}{p_k q_k} = 1$.
- **Cartesian Tree Property:** The Stern–Brocot tree is the unique binary search tree on $\mathbb{Q}_{>0}$ prioritized by denominator; the lowest common ancestor of $q$ and $r$ is the fraction in $[q, r]$ with the smallest denominator.

## C# Implementation

The following C# implementation supports encoding a positive rational $\frac{p}{q}$ as its Stern–Brocot path (`L`/`R` run-length steps), decoding a path back to a fraction, and finding the best rational approximation to a real number within a maximum denominator bound.

```csharp
using System;
using System.Collections.Generic;
using System.Text;

public readonly record struct Fraction(long Num, long Den) : IComparable<Fraction>
{
    public int CompareTo(Fraction other) =>
        ((Int128)Num * other.Den).CompareTo((Int128)other.Num * Den);

    public override string ToString() => $"{Num}/{Den}";
}

public static class SternBrocotTree
{
    /// <summary>
    /// Encodes a positive rational p/q (in lowest terms) as its L/R path from 1/1.
    /// </summary>
    public static string EncodePath(long p, long q)
    {
        if (p <= 0 || q <= 0)
            throw new ArgumentOutOfRangeException(nameof(p), "Numerator and denominator must be positive.");

        var sb = new StringBuilder();
        while (p != q)
        {
            if (p < q)
            {
                sb.Append('L');
                q -= p;
            }
            else
            {
                sb.Append('R');
                p -= q;
            }
        }
        return sb.ToString();
    }

    /// <summary>
    /// Decodes an L/R path from 1/1 back to its exact fraction.
    /// </summary>
    public static Fraction DecodePath(string path)
    {
        Fraction low = new(0, 1);
        Fraction high = new(1, 0);
        Fraction mid = new(1, 1);

        foreach (char step in path)
        {
            if (step == 'L')
            {
                high = mid;
            }
            else if (step == 'R')
            {
                low = mid;
            }
            else
            {
                throw new ArgumentException($"Invalid path character '{step}'.", nameof(path));
            }
            mid = new Fraction(low.Num + high.Num, low.Den + high.Den);
        }

        return mid;
    }

    /// <summary>
    /// Finds the closest rational approximation to target with denominator <= maxDenominator.
    /// </summary>
    public static Fraction Approximate(double target, long maxDenominator)
    {
        if (target <= 0)
            throw new ArgumentOutOfRangeException(nameof(target), "Target must be positive.");

        Fraction low = new(0, 1);
        Fraction high = new(1, 0);
        Fraction best = new(1, 1);
        double bestError = Math.Abs(target - 1.0);

        while (true)
        {
            long num = low.Num + high.Num;
            long den = low.Den + high.Den;
            if (den > maxDenominator)
                break;

            var mid = new Fraction(num, den);
            double value = (double)num / den;
            double error = Math.Abs(target - value);

            if (error < bestError)
            {
                bestError = error;
                best = mid;
            }

            if (Math.Abs(value - target) < 1e-15)
                break;

            if (value < target)
                low = mid;
            else
                high = mid;
        }

        return best;
    }

    public static void Main()
    {
        string path = EncodePath(23, 16);
        Fraction decoded = DecodePath(path);
        Fraction piApprox = Approximate(Math.PI, maxDenominator: 120);

        Console.WriteLine($"23/16 path: {path} -> decoded: {decoded}");
        Console.WriteLine($"Best approximation to pi (den <= 120): {piApprox} ({(double)piApprox.Num / piApprox.Den:F8})");
    }
}
```

## Related Guide

- [Data Structures Algorithms]({{< relref "searching-trees-and-data-structures" >}})
