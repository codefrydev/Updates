---
title: "C3 linearization"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "C3 superclass linearization computes a deterministic Method Resolution Order (MRO) in multiple-inheritance hierarchies while preserving local precedence and monotonicity."
tags: ["Algorithms", "Data Structures"]
keywords: ["C3 linearization", "Method Resolution Order", "MRO", "Multiple Inheritance", "Diamond Problem"]
cover:
    image: "algorithms/covers/c3-linearization.png"
    alt: "C3 linearization algorithm thumbnail"
---

**C3 superclass linearization** is an algorithm used in object-oriented programming languages with multiple inheritance (such as Dylan, Python, Raku, and Tcl) to compute a deterministic **Method Resolution Order (MRO)**—a linear ordering of a class and its ancestors used when looking up methods or attributes.

## Design Properties

{{< algo-sim algo="c3-linearization" family="numerical" gif="../../algorithms/gifs/c3-linearization.gif" alt="Step-by-step visualization of C3 linearization" >}}

C3 linearization guarantees three consistency properties whenever a valid linearization exists:

1. **Subclass precedence**: A child class always precedes all of its parent classes.
2. **Local precedence order**: If a class declares base classes $(B_1, B_2, \dots, B_k)$ in that order, then $B_i$ precedes $B_j$ for all $i < j$ in the linearization.
3. **Monotonicity**: If class $X$ precedes class $Y$ in the linearization of a parent $P$, then $X$ must also precede $Y$ in the linearization of every subclass of $P$.

If no ordering can satisfy all three constraints simultaneously, C3 rejects the class hierarchy as **inconsistent** rather than silently producing a surprising lookup order.

## Mathematical Definition

Let $L[C]$ denote the C3 linearization of class $C$. For a root class $O$ with no parents, $L[O] = [O]$. For a class $C$ with ordered base classes $(B_1, B_2, \dots, B_k)$:

$$L[C] = [C] + \operatorname{merge}\big(L[B_1], L[B_2], \dots, L[B_k], [B_1, B_2, \dots, B_k]\big)$$

where $+$ denotes list concatenation and $\operatorname{merge}$ operates on a sequence of lists as follows:

1. Inspect the **head** (first element) $h$ of the first non-empty list.
2. Check whether $h$ appears in the **tail** (any position other than index $0$) of *any* list.
3. If $h$ does **not** appear in any tail (it is a *good head*):
   - Append $h$ to the output.
   - Remove $h$ from all lists in which it appears.
   - Restart from the first non-empty list.
4. Otherwise, try the head of the next non-empty list.
5. If all lists are empty, the merge succeeds. If non-empty lists remain and no head is a good head, the hierarchy is inconsistent.

### Diamond Example

Consider the classic diamond where `B(A)`, `C(A)`, and `D(B, C)`:

- $L[A] = [A]$
- $L[B] = [B, A]$
- $L[C] = [C, A]$
- $L[D] = [D] + \operatorname{merge}([B, A], [C, A], [B, C])$
  1. `B` is head of `[B, A]` and not in any tail $\rightarrow$ emit `B`, leaving `([A], [C, A], [C])`.
  2. `A` is in the tail of `[C, A]`, so skip it; `C` is not in any tail $\rightarrow$ emit `C`, leaving `([A], [A])`.
  3. `A` is not in any tail $\rightarrow$ emit `A`.

Result: $L[D] = [D, B, C, A]$.

## Complexity & Trade-offs

Let $k$ be the number of direct base classes of $C$ and $n$ be the total number of ancestors in the hierarchy.

- **Time Complexity**: $O(k \cdot n^2)$ in a straightforward merge implementation (or $O(k \cdot n)$ if tail memberships are tracked with reference counts).
- **Space Complexity**: $O(k \cdot n)$ to store the lists being merged and the resulting MRO.
- **Trade-offs**: C3 prevents subtle bugs caused by naive depth-first MRO (where `A` could be visited before `C` in a diamond) and flags contradictory inheritance orders (e.g., `X(A, B)` and `Y(B, A)` with `Z(X, Y)`) at class-definition time.

## C# Implementation

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

public static class C3Linearization
{
    public static IReadOnlyList<string> ComputeMro(
        string targetClass,
        IReadOnlyDictionary<string, IReadOnlyList<string>> parentsMap)
    {
        var memo = new Dictionary<string, List<string>>();
        return Linearize(targetClass, parentsMap, memo);
    }

    private static List<string> Linearize(
        string cls,
        IReadOnlyDictionary<string, IReadOnlyList<string>> parentsMap,
        Dictionary<string, List<string>> memo)
    {
        if (memo.TryGetValue(cls, out var cached))
            return cached;

        if (!parentsMap.TryGetValue(cls, out var parents) || parents.Count == 0)
        {
            var single = new List<string> { cls };
            memo[cls] = single;
            return single;
        }

        var sequences = new List<List<string>>(parents.Count + 1);
        foreach (string parent in parents)
            sequences.Add(new List<string>(Linearize(parent, parentsMap, memo)));

        sequences.Add(new List<string>(parents));

        var result = new List<string> { cls };
        result.AddRange(Merge(sequences, cls));
        memo[cls] = result;
        return result;
    }

    private static List<string> Merge(List<List<string>> sequences, string targetClass)
    {
        var merged = new List<string>();

        while (true)
        {
            sequences.RemoveAll(seq => seq.Count == 0);
            if (sequences.Count == 0)
                return merged;

            string? candidate = null;
            foreach (var seq in sequences)
            {
                string head = seq[0];
                bool inAnyTail = sequences.Any(other =>
                    other.Count > 1 && other.IndexOf(head, 1) >= 1);

                if (!inAnyTail)
                {
                    candidate = head;
                    break;
                }
            }

            if (candidate is null)
            {
                throw new InvalidOperationException(
                    $"Cannot create a consistent method resolution order (MRO) for '{targetClass}'.");
            }

            merged.Add(candidate);
            foreach (var seq in sequences)
            {
                if (seq.Count > 0 && seq[0] == candidate)
                    seq.RemoveAt(0);
            }
        }
    }
}
```

## Related Guide

- [Data Structures Algorithms]({{< relref "searching-trees-and-data-structures" >}})
