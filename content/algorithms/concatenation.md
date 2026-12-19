---
title: "Concatenation"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Concatenation joins sequential objects such as strings, arrays, or lists end-to-end, forming a free monoid over an alphabet."
tags: ["Algorithms", "Data Structures"]
keywords: ["Concatenation", "Algorithms", "Data Structures"]
cover:
    image: "algorithms/covers/concatenation.png"
    alt: "Concatenation algorithm thumbnail"
---

**Concatenation** is the operation of joining two or more sequential structures—such as strings, arrays, linked lists, or byte streams—end-to-end to produce a combined sequence. For example, concatenating `"snow"` and `"ball"` yields `"snowball"`.

While conceptually simple, concatenation has important algebraic properties in formal language theory and significant performance implications in algorithm design, particularly when performed repeatedly inside a loop.

## Formal Definition and Algebraic Properties

{{< algo-sim algo="concatenation" family="numerical" gif="../../algorithms/gifs/concatenation.gif" alt="Step-by-step visualization of Concatenation" >}}

Let $\Sigma$ be a finite alphabet and $\Sigma^*$ be the set of all finite strings over $\Sigma$, including the empty string $\varepsilon$. For two strings $u, v \in \Sigma^*$ with lengths $\lvert u \rvert = m$ and $\lvert v \rvert = n$, their concatenation $u \cdot v$ (often written simply as $uv$ or $u \mathbin{\Vert} v$) is the string of length $m + n$ formed by the symbols of $u$ followed by the symbols of $v$.

Under concatenation, $(\Sigma^*, \cdot, \varepsilon)$ forms a **free monoid**:

- **Closure:** $u \cdot v \in \Sigma^*$ for all $u, v \in \Sigma^*$.
- **Associativity:** $(u \cdot v) \cdot w = u \cdot (v \cdot w)$.
- **Identity:** $u \cdot \varepsilon = \varepsilon \cdot u = u$.
- **Non-commutativity:** In general, $u \cdot v \neq v \cdot u$ when $\lvert \Sigma \rvert \ge 2$.

### Concatenation of Formal Languages

For two formal languages (sets of strings) $L_1, L_2 \subseteq \Sigma^*$, language concatenation is defined as:

$$
L_1 L_2 = \{ vw : v \in L_1,\; w \in L_2 \}
$$

Together with union (alternation) as addition and concatenation as multiplication, formal languages form an idempotent semiring where $\emptyset$ is the additive identity and $\{\varepsilon\}$ is the multiplicative identity.

## Complexity and Repeated Concatenation

The cost of concatenating two sequences of lengths $m$ and $n$ depends on the underlying representation:

| Representation | Single Concatenation | $k$ Repeated Appends (Total Length $N$) | Mutates Inputs? |
| :--- | :--- | :--- | :--- |
| Immutable String / Array | $O(m + n)$ | $O(N^2)$ | No |
| Dynamic Buffer (`StringBuilder` / `List<T>`) | $O(n)$ amortized | $O(N)$ | Yes (target) |
| Singly Linked List (no tail pointer) | $O(m)$ | $O(N^2)$ | Optional |
| Rope / Finger Tree | $O(1)$ or $O(\log N)$ | $O(k \log N)$ | No |

Repeatedly concatenating immutable strings in a loop ($s \leftarrow s + x_i$) copies the entire accumulated prefix on every step, leading to quadratic time:

$$
\sum_{i=1}^{k} i = \frac{k(k+1)}{2} = O(k^2)
$$

Using a resizable buffer (doubling capacity when full) reduces the total work to $O(N)$ amortized time, while persistent tree structures like **ropes** allow $O(1)$ or $O(\log N)$ non-destructive concatenation of very large texts.

## C# Implementation

The following implementation demonstrates the difference between naive immutable concatenation, buffered concatenation via `StringBuilder`, and an $O(1)$ non-destructive **Rope** node for large string concatenation.

```csharp
using System;
using System.Collections.Generic;
using System.Text;

public static class ConcatenationExamples
{
    /// <summary>
    /// Concatenates an array of strings in O(N) total time using a pre-sized StringBuilder.
    /// </summary>
    public static string ConcatenateBuffered(IReadOnlyList<string> parts)
    {
        int totalLength = 0;
        for (int i = 0; i < parts.Count; i++)
            totalLength += parts[i].Length;

        var sb = new StringBuilder(totalLength);
        for (int i = 0; i < parts.Count; i++)
            sb.Append(parts[i]);

        return sb.ToString();
    }

    /// <summary>
    /// Concatenates two arrays into a new array in O(m + n) time without mutating inputs.
    /// </summary>
    public static T[] ConcatenateArrays<T>(T[] left, T[] right)
    {
        var result = new T[left.Length + right.Length];
        Array.Copy(left, 0, result, 0, left.Length);
        Array.Copy(right, 0, result, left.Length, right.Length);
        return result;
    }

    /// <summary>
    /// Immutable Rope node supporting O(1) non-destructive concatenation.
    /// </summary>
    public sealed class RopeNode
    {
        public string? Value { get; }
        public RopeNode? Left { get; }
        public RopeNode? Right { get; }
        public int Length { get; }

        public RopeNode(string value)
        {
            Value = value;
            Length = value.Length;
        }

        private RopeNode(RopeNode left, RopeNode right)
        {
            Left = left;
            Right = right;
            Length = left.Length + right.Length;
        }

        public static RopeNode Concat(RopeNode left, RopeNode right)
        {
            if (left.Length == 0) return right;
            if (right.Length == 0) return left;
            return new RopeNode(left, right);
        }

        public override string ToString()
        {
            var sb = new StringBuilder(Length);
            AppendTo(sb);
            return sb.ToString();
        }

        private void AppendTo(StringBuilder sb)
        {
            if (Value is not null)
            {
                sb.Append(Value);
                return;
            }
            Left?.AppendTo(sb);
            Right?.AppendTo(sb);
        }
    }
}
```

## Applications

- **Text Editors and Compilers:** Ropes and piece tables represent large documents so insertions and concatenations do not copy megabytes of text.
- **Formal Languages and Regex:** Regular expressions build complex languages from character literals using concatenation, alternation, and Kleene star.
- **Networking and I/O:** Scatter-gather I/O (`writev`) transmits multiple buffers sequentially without copying them into a single contiguous array first.

## Related Guide

- [Data Structures Algorithms]({{< relref "searching-trees-and-data-structures" >}})
