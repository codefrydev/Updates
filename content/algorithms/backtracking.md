---
title: "Backtracking"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Backtracking is a general depth-first search paradigm for constraint satisfaction and combinatorial enumeration that incrementally builds partial candidates and prunes invalid branches early."
tags: ["Algorithms", "Optimization"]
keywords: ["Backtracking", "Constraint Satisfaction", "Depth-First Search", "Optimization"]
cover:
    image: "algorithms/covers/backtracking.png"
    alt: "Backtracking algorithm thumbnail"
---

**Backtracking** is a systematic search paradigm for solving constraint satisfaction, combinatorial enumeration, and optimization problems. Rather than generating all complete candidates and testing them afterwards (brute force), backtracking constructs candidates incrementally—one decision at a time—and abandons (*prunes*) a partial candidate as soon as it determines that no extension of that candidate can lead to a valid solution.

## How It Works

{{< algo-sim algo="backtracking" family="optimization" gif="../../algorithms/gifs/backtracking.gif" alt="Step-by-step visualization of Backtracking" >}}

Conceptually, backtracking performs a **depth-first traversal** of an implicit *state-space tree* (or *search tree*):

1. **Root**: Start with an empty partial candidate $c_0$.
2. **Pruning (`reject`)**: Test whether the current partial candidate $c$ violates any problem constraints. If it does, immediately return and undo the most recent choice—skipping the entire subtree rooted at $c$.
3. **Acceptance (`accept`)**: If $c$ is a complete, valid solution, record or emit it. (Depending on the problem, the search may stop after the first solution or continue to enumerate all solutions.)
4. **Branching (`extend`)**: Generate each valid next choice from $c$, apply it, recurse, and then *undo* (backtrack) the state change before trying the next sibling choice.

For backtracking to outperform brute force, the pruning predicate must reject invalid partial candidates as high up in the search tree as possible.

## Complexity and Trade-offs

Let $b$ be the branching factor and $d$ be the maximum depth of the search tree:

| Metric | Bound | Notes |
| --- | --- | --- |
| Worst-case time | $O(b^d)$ | Occurs when pruning fails to eliminate branches early |
| Space complexity | $O(d)$ | Only the current recursion path (and any undo trail) is stored |
| Completeness | Guaranteed | Finds all solutions for finite search spaces |

### Advantages and Limitations

- **Memory efficiency**: Unlike breadth-first search, backtracking uses $O(d)$ stack space rather than storing the entire frontier.
- **Exactness**: Guaranteed to find a solution (or prove none exists) in finite domains.
- **Sensitivity to ordering**: Variable and value ordering heuristics (such as *Minimum Remaining Values* / fail-first) dramatically affect practical runtime.
- **Branch-and-bound**: For optimization problems, tracking the best solution found so far allows pruning any branch whose optimistic bound cannot beat the current best.

## Applications

- **Constraint Satisfaction Problems (CSPs)**: Sudoku, $N$-Queens, crossword generation, graph coloring, and scheduling.
- **Combinatorial Generation**: Generating permutations, subsets, combinations, and partitions.
- **Boolean Satisfiability (SAT)**: The DPLL and CDCL algorithms extend backtracking with unit propagation and conflict-driven clause learning.
- **Parsing and Logic Programming**: Recursive-descent parsing with backup and unification engines such as Prolog.

## C# Implementation

The following C# implementation demonstrates both the general backtracking pattern and a concrete solver for the classic $N$-Queens problem using $O(N)$ column and diagonal tracking arrays for $O(1)$ pruning checks.

```csharp
using System;
using System.Collections.Generic;

public static class BacktrackingNQueens
{
    public static List<int[]> SolveNQueens(int n)
    {
        var solutions = new List<int[]>();
        int[] queens = new int[n]; // queens[row] = col
        bool[] cols = new bool[n];
        bool[] diag1 = new bool[2 * n - 1]; // row - col + (n - 1)
        bool[] diag2 = new bool[2 * n - 1]; // row + col

        void Backtrack(int row)
        {
            if (row == n)
            {
                solutions.Add((int[])queens.Clone());
                return;
            }

            for (int col = 0; col < n; col++)
            {
                int d1 = row - col + n - 1;
                int d2 = row + col;

                // Prune partial candidate if column or either diagonal is occupied
                if (cols[col] || diag1[d1] || diag2[d2])
                    continue;

                // Choose
                queens[row] = col;
                cols[col] = diag1[d1] = diag2[d2] = true;

                // Explore
                Backtrack(row + 1);

                // Unchoose (backtrack)
                cols[col] = diag1[d1] = diag2[d2] = false;
            }
        }

        Backtrack(0);
        return solutions;
    }

    public static void Main()
    {
        var solutions = SolveNQueens(8);
        Console.WriteLine($"Total 8-Queens solutions: {solutions.Count}"); // 92
        Console.WriteLine($"First solution columns: [{string.Join(", ", solutions[0])}]");
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})
