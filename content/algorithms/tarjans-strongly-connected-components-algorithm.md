---
title: "Tarjan's strongly connected components algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Tarjan's algorithm finds all strongly connected components of a directed graph in a single Θ(|V| + |E|) depth-first search pass using low-link values."
tags: ["Algorithms", "Graphs"]
keywords: ["Tarjan's strongly connected components algorithm", "Algorithms", "Graphs"]
cover:
    image: "algorithms/covers/tarjans-strongly-connected-components-algorithm.png"
    alt: "Tarjan's strongly connected components algorithm algorithm thumbnail"
---

**Tarjan's strongly connected components algorithm** (Robert Tarjan, 1972) partitions the vertices of a directed graph $G = (V, E)$ into its strongly connected components (SCCs) in a **single depth-first search (DFS) pass**. Unlike Kosaraju's algorithm, it does not require constructing the transpose graph $G^T$ or performing two separate traversals.

## How It Works

{{< algo-sim algo="tarjans-strongly-connected-components-algorithm" family="graph" gif="../../algorithms/gifs/tarjans-strongly-connected-components-algorithm.gif" alt="Step-by-step visualization of Tarjan's strongly connected components algorithm" >}}

During DFS, vertices are visited and pushed onto an active stack $S$ (not the recursion call stack). Each vertex $v$ maintains two integers and one boolean flag:

- `index[v]`: The discovery timestamp assigned when $v$ is first visited.
- `lowlink[v]`: The smallest `index` of any vertex currently on the stack $S$ that is reachable from $v$'s DFS subtree (including $v$ itself).
- `onStack[v]`: Whether $v$ is currently in $S$ (meaning $v$ has been discovered and not yet assigned to a completed SCC).

When exploring an edge $(v, w)$:
1. If $w$ has not been visited (`index[w]` is undefined), recurse on $w$ and update:
   $$\text{lowlink}[v] \leftarrow \min(\text{lowlink}[v], \text{lowlink}[w])$$
2. Otherwise, if `onStack[w]` is true, $(v, w)$ is a back-edge or cross-edge to an ancestor/sibling in the *same* SCC; update:
   $$\text{lowlink}[v] \leftarrow \min(\text{lowlink}[v], \text{index}[w])$$
3. If `onStack[w]` is false, $(v, w)$ points to an already-completed SCC and is ignored.

### Stack Invariant and Root Detection

A vertex $v$ remains on $S$ after its DFS call finishes if and only if some vertex in $v$'s subtree can reach a node earlier on $S$. When backtracking finishes at $v$ and:
$$\text{lowlink}[v] = \text{index}[v]$$
then $v$ is the **root** of an SCC: no vertex in $v$'s subtree has a path to any vertex below $v$ on $S$. Popping vertices from $S$ down to $v$ (inclusive) extracts the complete SCC.

## Complexity and Properties

| Metric | Bound |
| :--- | :--- |
| Time complexity | $\Theta(\lvert V \rvert + \lvert E \rvert)$ |
| Auxiliary space | $O(\lvert V \rvert)$ |
| DFS passes | $1$ |
| Requires transpose graph $G^T$? | No |
| Output order | Reverse topological order of the condensation DAG |

Because an SCC is popped only after all SCCs reachable from it have already been popped, the components are naturally emitted in **reverse topological order** of the condensation DAG.

## C# Implementation

The following C# implementation is iterative-safe for moderate graphs and follows Tarjan's algorithm directly, returning all strongly connected components in reverse topological order.

```csharp
using System;
using System.Collections.Generic;

public static class TarjanScc
{
    public static List<List<int>> FindSccs(int vertexCount, IReadOnlyList<int>[] adjacency)
    {
        var indices = new int[vertexCount];
        Array.Fill(indices, -1);

        var lowlink = new int[vertexCount];
        var onStack = new bool[vertexCount];
        var stack = new Stack<int>();
        var result = new List<List<int>>();
        int currentIndex = 0;

        void StrongConnect(int v)
        {
            indices[v] = currentIndex;
            lowlink[v] = currentIndex;
            currentIndex++;
            stack.Push(v);
            onStack[v] = true;

            foreach (int w in adjacency[v])
            {
                if (indices[w] == -1)
                {
                    StrongConnect(w);
                    lowlink[v] = Math.Min(lowlink[v], lowlink[w]);
                }
                else if (onStack[w])
                {
                    lowlink[v] = Math.Min(lowlink[v], indices[w]);
                }
            }

            if (lowlink[v] == indices[v])
            {
                var component = new List<int>();
                int w;
                do
                {
                    w = stack.Pop();
                    onStack[w] = false;
                    component.Add(w);
                } while (w != v);

                result.Add(component);
            }
        }

        for (int v = 0; v < vertexCount; v++)
        {
            if (indices[v] == -1)
            {
                StrongConnect(v);
            }
        }

        return result;
    }

    public static void Main()
    {
        int n = 8;
        var graph = new List<int>[n];
        for (int i = 0; i < n; i++) graph[i] = [];

        (int u, int v)[] edges =
        [
            (0, 1), (1, 2), (2, 0),
            (2, 3), (3, 4), (4, 5), (5, 3),
            (5, 6), (6, 7)
        ];

        foreach (var (u, v) in edges)
        {
            graph[u].Add(v);
        }

        List<List<int>> sccs = FindSccs(n, graph);
        Console.WriteLine($"Found {sccs.Count} SCCs (reverse topological order):");
        foreach (var scc in sccs)
        {
            Console.WriteLine($"  [{string.Join(", ", scc)}]");
        }
    }
}
```

## Related Guide

- [Graphs Algorithms]({{< relref "graph-and-pathfinding" >}})
