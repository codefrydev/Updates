---
title: "Eight queens puzzle"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Classic constraint-satisfaction and backtracking problem of placing n non-attacking chess queens on an n×n chessboard."
tags: ["Algorithms", "Optimization"]
keywords: ["Eight queens puzzle", "Algorithms", "Optimization"]
cover:
    image: "algorithms/covers/eight-queens-puzzle.png"
    alt: "Eight queens puzzle algorithm thumbnail"
---

The **eight queens puzzle** asks how to place $8$ chess queens on an $8 \times 8$ chessboard so that no two queens threaten each other—meaning no two queens share the same **row**, **column**, or **diagonal**. More generally, the **$n$-queens problem** asks for $n$ non-attacking queens on an $n \times n$ board.

Solutions exist for all natural numbers $n \ge 1$ except $n = 2$ and $n = 3$. For $n = 8$, there are **$92$ distinct solutions**, which reduce to **$12$ fundamental solutions** up to board rotations and reflections.

## How Backtracking Solves It

{{< algo-sim algo="eight-queens-puzzle" family="optimization" gif="../../algorithms/gifs/eight-queens-puzzle.gif" alt="Step-by-step visualization of Eight queens puzzle" >}}

Naive enumeration of all $\binom{64}{8} \approx 4.43 \times 10^9$ placements is wasteful. Placing exactly one queen per row reduces the search space to permutations, and **depth-first backtracking** prunes invalid partial boards immediately:

1. Process the board one row $r \in \{0, \dots, n - 1\}$ at a time.
2. For each column $c \in \{0, \dots, n - 1\}$, check in $O(1)$ time whether column $c$, the main diagonal $(r - c)$, or the anti-diagonal $(r + c)$ is already occupied.
3. If safe, place the queen, mark the column and both diagonals as occupied, and recurse to row $r + 1$.
4. Upon returning (or reaching $r = n$), unmark the column and diagonals and try the next column.

### Bitmask Optimization

For $n \le 64$, the three conflict sets (columns, main diagonals, anti-diagonals) can be packed into three integer bitmasks. At row $r$, the available safe columns are given by:

$$\text{available} = \bigl(\sim(\text{cols} \mid \text{diag}_1 \mid \text{diag}_2)\bigr) \mathbin{\&} \bigl((1 \ll n) - 1\bigr)$$

and the lowest set bit $\text{bit} = \text{available} \mathbin{\&} (-\text{available})$ selects the next valid column in $O(1)$ CPU instructions. Shifting `diag1` left by $1$ and `diag2` right by $1$ when descending to row $r + 1$ propagates diagonal attacks automatically.

## Complexity & Trade-offs

| Approach | Scope | Time Complexity | Notes |
| :--- | :--- | :--- | :--- |
| **Backtracking (with pruning)** | Finds all solutions | $O(n!)$ worst-case (far fewer in practice) | Exact; bitmask version solves $n = 15$ in milliseconds |
| **Minimum-Conflicts Heuristic** | Finds a single solution | $O(n)$ empirical | Iterative repair; scales to $n = 10^6$, but incomplete |
| **Explicit Construction** | Finds a single solution | $O(n)$ | Closed-form stair-stepped pattern for all $n \ge 4$ |

Asymptotically, the total number of $n$-queens solutions grows as $\bigl((1 \pm o(1)) n e^{-\alpha}\bigr)^n \approx (0.143n)^n$, where $\alpha \in [1.939, 1.945]$.

## C# Implementation

The following C# implementation uses **bitmask backtracking** both to count all solutions rapidly and to collect explicit board placements.

```csharp
using System;
using System.Collections.Generic;

public static class NQueensSolver
{
    public static int CountSolutions(int n)
    {
        if (n <= 0 || n > 31)
        {
            throw new ArgumentOutOfRangeException(nameof(n), "Supported range for 32-bit bitmask is 1..31.");
        }

        int fullMask = (1 << n) - 1;
        return CountRecursive(0, 0, 0, fullMask);
    }

    private static int CountRecursive(int cols, int diag1, int diag2, int fullMask)
    {
        if (cols == fullMask)
        {
            return 1;
        }

        int count = 0;
        int available = ~(cols | diag1 | diag2) & fullMask;

        while (available != 0)
        {
            int bit = available & -available;
            available ^= bit;

            count += CountRecursive(
                cols | bit,
                (diag1 | bit) << 1,
                (diag2 | bit) >> 1,
                fullMask);
        }

        return count;
    }

    public static List<int[]> FindAllSolutions(int n)
    {
        var solutions = new List<int[]>();
        var board = new int[n];
        bool[] cols = new bool[n];
        bool[] diag1 = new bool[2 * n]; // r - c + n
        bool[] diag2 = new bool[2 * n]; // r + c

        Backtrack(0, n, board, cols, diag1, diag2, solutions);
        return solutions;
    }

    private static void Backtrack(
        int row,
        int n,
        int[] board,
        bool[] cols,
        bool[] diag1,
        bool[] diag2,
        List<int[]> solutions)
    {
        if (row == n)
        {
            solutions.Add((int[])board.Clone());
            return;
        }

        for (int col = 0; col < n; col++)
        {
            int d1 = row - col + n;
            int d2 = row + col;

            if (cols[col] || diag1[d1] || diag2[d2])
            {
                continue;
            }

            board[row] = col;
            cols[col] = diag1[d1] = diag2[d2] = true;

            Backtrack(row + 1, n, board, cols, diag1, diag2, solutions);

            cols[col] = diag1[d1] = diag2[d2] = false;
        }
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})
