---
title: "Recursion"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Self-referential problem decomposition: base cases, call-stack trade-offs, tail recursion, and C# tree/combinatorial examples."
tags: ["Algorithms", "Foundations"]
keywords: ["Recursion", "Base case", "Tail recursion", "Divide and conquer", "C#"]
cover:
    image: "algorithms/covers/recursion.png"
    alt: "Recursion algorithm thumbnail"
---

**Recursion** solves a problem by reducing it to smaller instances of the same problem until reaching one or more **base cases** that return directly without further recursive calls.

## Key Principles

{{< algo-sim algo="recursion" family="numerical" gif="../../algorithms/gifs/recursion.gif" alt="Step-by-step visualization of Recursion" >}}

1. **Base case**: Terminates recursion; omitting or missing it causes a `StackOverflowException`.
2. **Progress toward base case**: Every recursive step must strictly reduce the problem size.
3. **Call-stack cost**: Each active call uses $O(1)$ stack frame space, so depth $d$ requires $O(d)$ stack memory (convertible to $O(1)$ space via iteration or explicit `Stack<T>`).

## C# Examples (Exponentiation by Squaring & Subset Generation)

```csharp
using System;
using System.Collections.Generic;

public static class RecursionExamples
{
    /// <summary>Computes (baseVal^exp) mod mod in O(log exp) recursive steps.</summary>
    public static long ModPow(long baseVal, long exp, long mod)
    {
        if (exp == 0) return 1;
        long half = ModPow(baseVal, exp / 2, mod);
        long sq = (half * half) % mod;
        return (exp & 1) == 1 ? (sq * (baseVal % mod)) % mod : sq;
    }

    /// <summary>Generates all subsets of nums via recursive backtracking.</summary>
    public static List<List<int>> GenerateSubsets(int[] nums)
    {
        var results = new List<List<int>>();
        var current = new List<int>();

        void Dfs(int index)
        {
            if (index == nums.Length)
            {
                results.Add(new List<int>(current));
                return;
            }

            // Exclude nums[index]
            Dfs(index + 1);

            // Include nums[index]
            current.Add(nums[index]);
            Dfs(index + 1);
            current.RemoveAt(current.Count - 1);
        }

        Dfs(0);
        return results;
    }
}
```

## Related Guide

- [Algorithm Design & Foundations]({{< relref "paradigms-and-foundations" >}})
