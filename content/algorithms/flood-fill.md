---
title: "Flood fill"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A region-labeling and bucket-fill algorithm on grids and bitmaps, implemented via iterative BFS or cache-friendly scanline span filling."
tags: ["Algorithms", "Numerical"]
keywords: ["Flood fill", "Seed fill", "Span fill", "Algorithms", "Numerical", "Grid traversal"]
cover:
    image: "algorithms/covers/flood-fill.png"
    alt: "Flood fill algorithm thumbnail"
---

**Flood fill** (also called **seed fill**) determines and modifies the connected component of a multi-dimensional grid or bitmap reachable from a starting cell $(x_0, y_0)$ that shares a matching attribute (such as a target color). It powers the bucket-fill tool in raster graphics editors, connected-component labeling, and region-clearing mechanics in games like Minesweeper and Go.

## Connectivity and Variants

{{< algo-sim algo="flood-fill" family="numerical" gif="../../algorithms/gifs/flood-fill.gif" alt="Step-by-step visualization of Flood fill" >}}

- **4-way connectivity**: Neighbors share an edge: $(x \pm 1, y)$ and $(x, y \pm 1)$.
- **8-way connectivity**: Neighbors also include diagonals: $(x \pm 1, y \pm 1)$.
- **Boundary fill**: Fills outward until reaching a specified border color rather than matching a single interior target color.

## Algorithmic Approaches

| Approach | Time | Auxiliary Space | Trade-offs |
| :--- | :--- | :--- | :--- |
| **Recursive DFS** | $O(W \cdot H)$ | $O(W \cdot H)$ call stack | Simple, but risks stack overflow on large grids |
| **Iterative BFS / DFS** | $O(W \cdot H)$ | $O(W \cdot H)$ queue/stack | Safe from stack overflow; tests each pixel up to 4 times |
| **Scanline (Span) Fill** | $O(W \cdot H)$ | $O(W + H)$ typically | 2–8× faster; cache-friendly horizontal runs |

### Scanline Span Filling

Instead of enqueuing individual pixels, **span filling** expands horizontally from a seed $(x, y)$ to find the maximal contiguous segment $[x_L, x_R]$ on row $y$, fills the entire span at once, and then scans rows $y + 1$ and $y - 1$ along $[x_L, x_R]$ to push only the start of each newly discovered adjacent span.

> [!NOTE]
> When filling with a **pattern** (where a filled pixel might still match the target predicate), maintain a separate `visited` boolean array so already-processed cells are never revisited.

## C# Implementation

The following C# implementation provides both a standard iterative 4-way BFS flood fill and a high-performance scanline span fill on a 2D integer grid.

```csharp
using System;
using System.Collections.Generic;

public static class FloodFill
{
    /// <summary>
    /// Iterative 4-way BFS flood fill.
    /// </summary>
    public static void FillBfs(int[,] grid, int startRow, int startCol, int replacementColor)
    {
        int rows = grid.GetLength(0);
        int cols = grid.GetLength(1);
        int targetColor = grid[startRow, startCol];
        if (targetColor == replacementColor) return;

        var queue = new Queue<(int Row, int Col)>();
        grid[startRow, startCol] = replacementColor;
        queue.Enqueue((startRow, startCol));

        int[] dr = { -1, 1, 0, 0 };
        int[] dc = { 0, 0, -1, 1 };

        while (queue.Count > 0)
        {
            var (r, c) = queue.Dequeue();
            for (int i = 0; i < 4; i++)
            {
                int nr = r + dr[i];
                int nc = c + dc[i];
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && grid[nr, nc] == targetColor)
                {
                    grid[nr, nc] = replacementColor;
                    queue.Enqueue((nr, nc));
                }
            }
        }
    }

    /// <summary>
    /// Cache-friendly scanline span fill (4-way).
    /// </summary>
    public static void FillScanline(int[,] grid, int startRow, int startCol, int replacementColor)
    {
        int rows = grid.GetLength(0);
        int cols = grid.GetLength(1);
        int targetColor = grid[startRow, startCol];
        if (targetColor == replacementColor) return;

        var stack = new Stack<(int Row, int Col)>();
        stack.Push((startRow, startCol));

        while (stack.Count > 0)
        {
            var (r, c) = stack.Pop();
            if (grid[r, c] != targetColor) continue;

            int left = c;
            while (left > 0 && grid[r, left - 1] == targetColor) left--;

            int right = c;
            while (right < cols - 1 && grid[r, right + 1] == targetColor) right++;

            for (int x = left; x <= right; x++)
            {
                grid[r, x] = replacementColor;
            }

            if (r > 0) PushSpans(grid, r - 1, left, right, targetColor, stack);
            if (r < rows - 1) PushSpans(grid, r + 1, left, right, targetColor, stack);
        }
    }

    private static void PushSpans(
        int[,] grid, int row, int left, int right, int targetColor, Stack<(int Row, int Col)> stack)
    {
        bool inSpan = false;
        for (int x = left; x <= right; x++)
        {
            if (grid[row, x] == targetColor)
            {
                if (!inSpan)
                {
                    stack.Push((row, x));
                    inSpan = true;
                }
            }
            else
            {
                inSpan = false;
            }
        }
    }

    public static void Main()
    {
        int[,] canvas =
        {
            { 1, 1, 1, 0, 0 },
            { 1, 1, 0, 0, 2 },
            { 1, 0, 0, 2, 2 },
            { 0, 0, 2, 2, 2 }
        };

        FillScanline(canvas, 0, 0, 9);

        for (int r = 0; r < canvas.GetLength(0); r++)
        {
            for (int c = 0; c < canvas.GetLength(1); c++)
            {
                Console.Write($"{canvas[r, c]} ");
            }
            Console.WriteLine();
        }
    }
}
```

## Related Guide

- [Numerical Algorithms]({{< relref "numerical-signal-and-vision" >}})
