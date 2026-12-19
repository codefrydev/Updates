---
title: "Algorithm design"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Algorithm design is the discipline of formulating finite, unambiguous procedures to solve computational problems efficiently across time and space constraints."
tags: ["Algorithms", "Foundations"]
keywords: ["Algorithm design", "Algorithms", "Foundations"]
cover:
    image: "algorithms/covers/algorithm-design.png"
    alt: "Algorithm design algorithm thumbnail"
---

An **algorithm** is a finite, unambiguous sequence of well-defined operations that maps valid inputs to desired outputs and terminates in finite time. **Algorithm design** is the discipline of choosing data representations and control strategies to solve a problem both *correctly* and *efficiently*.

## Core Design Paradigms

{{< algo-sim algo="algorithm-design" family="numerical" gif="../../algorithms/gifs/algorithm-design.gif" alt="Step-by-step visualization of Algorithm design" >}}

Most algorithmic solutions are built from a small set of foundational paradigms:

| Paradigm | Core Idea | Key Requirement | Canonical Examples |
| :--- | :--- | :--- | :--- |
| **Divide and Conquer** | Split problem into independent subproblems, solve recursively, combine results. | Independent subproblems | Merge Sort, Quicksort, FFT |
| **Dynamic Programming** | Cache solutions to overlapping subproblems (bottom-up or memoized). | Optimal substructure + overlapping subproblems | Knapsack, Edit Distance, Floyd–Warshall |
| **Greedy** | Make the locally optimal choice at each step without backtracking. | Greedy choice property + optimal substructure | Dijkstra, Kruskal, Huffman coding |
| **Backtracking / B&B** | Explore state space incrementally; prune branches that violate constraints or bounds. | Pruning / bounding function | $N$-Queens, SAT, Alpha–Beta pruning |
| **Randomized** | Use random choices to simplify logic or avoid worst-case inputs. | Probabilistic guarantee | Randomized Quicksort, Miller–Rabin |
| **Approximation** | Guarantee a solution within a provable factor $\alpha$ of optimal for NP-hard problems. | Polynomial runtime + $\alpha$-bound | Metric TSP ($1.5\times$), Vertex Cover ($2\times$) |

### Recurrences and Divide and Conquer

Divide-and-conquer runtimes frequently follow the Master Theorem recurrence:

$$
T(n) = a\,T\!\left(\frac{n}{b}\right) + f(n)
$$

where $a \ge 1$ is the number of subproblems, $b > 1$ is the factor by which input size shrinks, and $f(n)$ is the cost of dividing and combining. Comparing $f(n)$ against $n^{\log_b a}$ determines whether work is dominated by the leaves, balanced across all $\log_b n$ levels, or dominated by the root.

## Complexity and Correctness

### Asymptotic Analysis

Algorithm efficiency is measured as a function of input size $n$:
- **Upper bound** $O(g(n))$: worst-case growth rate does not exceed $c \cdot g(n)$ for large $n$.
- **Lower bound** $\Omega(g(n))$: requires at least $c \cdot g(n)$ steps on some (or all) inputs.
- **Tight bound** $\Theta(g(n))$: both $O(g(n))$ and $\Omega(g(n))$.

Beyond worst-case analysis, **amortized analysis** bounds the average cost per operation over a worst-case sequence (e.g., dynamic array doubling is $O(1)$ amortized despite occasional $O(n)$ copies).

### Proving Correctness

To prove an iterative algorithm correct, establish a **loop invariant** across three stages:
1. **Initialization**: The invariant holds before the first iteration.
2. **Maintenance**: If it holds before an iteration, it holds before the next.
3. **Termination**: When the loop terminates, the invariant implies the desired postcondition.

Recursive algorithms are proved analogously by **mathematical (structural) induction** on input size or tree depth.

## Trade-offs: Greedy vs. Dynamic Programming

Choosing the wrong paradigm can silently produce incorrect results. Consider the **Minimum Coin Change** problem: given coin denominations $C = \{1, 3, 4\}$ and target amount $6$:
- A **greedy** strategy picks the largest coin $\le$ remaining amount: $4 + 1 + 1 = 3$ coins (suboptimal).
- **Dynamic programming** evaluates all subproblems $dp[x] = 1 + \min_{c \in C, c \le x} dp[x - c]$ and finds $3 + 3 = 2$ coins (optimal).

## C# Implementation

The following C# example contrasts a greedy heuristic with an exact dynamic programming solution for the Minimum Coin Change problem.

```csharp
using System;

public static class CoinChangeDesign
{
    // Greedy: O(k log k) if sorting coins, but only optimal for canonical coin systems (e.g., US coins).
    public static int GreedyMinCoins(int[] coinsDesc, int amount)
    {
        int count = 0;
        int remaining = amount;

        foreach (int coin in coinsDesc)
        {
            if (coin <= remaining)
            {
                int take = remaining / coin;
                count += take;
                remaining -= take * coin;
            }
        }

        return remaining == 0 ? count : -1;
    }

    // Dynamic Programming: O(amount * coins.Length) time, O(amount) space; always exact.
    public static int DynamicMinCoins(int[] coins, int amount)
    {
        int[] dp = new int[amount + 1];
        Array.Fill(dp, amount + 1);
        dp[0] = 0;

        for (int x = 1; x <= amount; x++)
        {
            foreach (int coin in coins)
            {
                if (coin <= x)
                {
                    dp[x] = Math.Min(dp[x], dp[x - coin] + 1);
                }
            }
        }

        return dp[amount] > amount ? -1 : dp[amount];
    }
}
```

## Related Guide

- [Foundations Algorithms]({{< relref "paradigms-and-foundations" >}})
