---
title: "Brute-force search"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A general generate-and-test problem-solving paradigm that systematically enumerates and validates every candidate solution in the search space."
tags: ["Algorithms", "Optimization"]
keywords: ["Brute-force search", "Exhaustive search", "Generate and test", "Algorithms", "Optimization"]
cover:
    image: "algorithms/covers/brute-force-search.png"
    alt: "Brute-force search algorithm thumbnail"
---

**Brute-force search** (also called **exhaustive search** or **generate and test**) is a general algorithmic paradigm that solves a problem by systematically enumerating every candidate in the search space and checking whether each candidate satisfies the problem constraints.

Unlike **backtracking** or **branch and bound**, which discard entire subspaces early using partial-solution constraints or objective bounds, pure brute-force search evaluates every candidate in its defined domain.

## Abstract Structure

{{< algo-sim algo="brute-force-search" family="optimization" gif="../../algorithms/gifs/brute-force-search.gif" alt="Step-by-step visualization of Brute-force search" >}}

Any brute-force search over an instance $P$ can be expressed using four domain-specific operations and a sentinel $\Lambda$ indicating exhaustion:

1. $\text{first}(P)$: produces the first candidate (or $\Lambda$ if none exist).
2. $\text{next}(P, c)$: produces the successor of candidate $c$ (or $\Lambda$ if $c$ was the last).
3. $\text{valid}(P, c)$: returns `true` if $c$ is a valid solution.
4. $\text{output}(P, c)$: records or returns $c$ (and optionally halts if only one solution is needed).

## Complexity & Combinatorial Explosion

| Property | Characteristic | Notes |
| --- | --- | --- |
| Time complexity | $\Theta(\lvert S \rvert \cdot T_{\text{valid}})$ | Proportional to search space size $\lvert S \rvert$ and validation cost |
| Space complexity | $O(1)$ to $O(k)$ | Only the current candidate of size $k$ needs to be stored |
| Completeness | Guaranteed | Always finds a solution if one exists in finite $S$ |

**Combinatorial explosion:** As problem dimension $n$ grows, $\lvert S \rvert$ typically grows exponentially ($2^n$, $k^n$) or factorially ($n!$). For example, checking all $8$-queen placements on $64$ squares naively yields $64^8 \approx 2.8 \times 10^{14}$ states, whereas restricting to one queen per column reduces the space to $8! = 40{,}320$ permutations, and backtracking reduces it further to just $2{,}057$ partial-board checks.

## When Brute-Force Search Is Appropriate

- **Small input sizes:** Where $\lvert S \rvert$ is small enough that implementation simplicity outweighs asymptotic speed.
- **Verification & benchmarking:** Generating ground-truth answers on small instances to test faster heuristic or dynamic-programming algorithms.
- **Cryptography & security:** Assessing key-space resistance ($2^b$ trials for an $b$-bit symmetric key).
- **Candidate-space reduction:** Combining simple mathematical invariants (e.g., testing divisors only up to $\sqrt{n}$) to shrink $\lvert S \rvert$ to a tractable size.

## C# Implementation

```csharp
using System;
using System.Collections.Generic;

public static class BruteForceSearch
{
    /// <summary>
    /// Generic generate-and-test enumerator over an arbitrary candidate sequence.
    /// </summary>
    public static IEnumerable<T> FindAll<T>(IEnumerable<T> candidates, Func<T, bool> isValid)
    {
        ArgumentNullException.ThrowIfNull(candidates);
        ArgumentNullException.ThrowIfNull(isValid);

        foreach (T candidate in candidates)
        {
            if (isValid(candidate))
                yield return candidate;
        }
    }

    /// <summary>
    /// Example: Exhaustively finds all subsets of items whose sum equals target.
    /// </summary>
    public static List<int[]> SubsetSum(int[] numbers, int target)
    {
        int n = numbers.Length;
        int totalSubsets = 1 << n;
        var results = new List<int[]>();

        for (int mask = 0; mask < totalSubsets; mask++)
        {
            int sum = 0;
            for (int i = 0; i < n; i++)
            {
                if ((mask & (1 << i)) != 0)
                    sum += numbers[i];
            }

            if (sum == target)
            {
                var subset = new List<int>();
                for (int i = 0; i < n; i++)
                {
                    if ((mask & (1 << i)) != 0)
                        subset.Add(numbers[i]);
                }
                results.Add(subset.ToArray());
            }
        }

        return results;
    }

    public static void Main()
    {
        int[] nums = { 3, 5, 2, 7, 8 };
        foreach (int[] subset in SubsetSum(nums, 10))
        {
            Console.WriteLine($"[{string.Join(", ", subset)}]");
        }
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})
