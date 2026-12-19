---
title: "State space search"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "State-space search explores an implicit graph of problem configurations from an initial state to a goal state using uninformed or heuristic-guided traversal."
tags: ["Algorithms", "Optimization"]
keywords: ["State space search", "Algorithms", "Optimization"]
cover:
    image: "algorithms/covers/state-space-search.png"
    alt: "State space search algorithm thumbnail"
---

**State-space search** is a problem-solving framework used in artificial intelligence, planning, and combinatorial optimization in which successive configurations (states) of a problem are generated and explored to reach a goal state.

Unlike standard graph algorithms where the entire graph is stored in memory, a state space is typically **implicit**: the graph is exponentially large (e.g., $8! / 2$ or $15! / 2$ states in sliding-tile puzzles, or $10^{120}$ states in chess), so vertices and edges are generated dynamically on demand via transition operators.

## Formal Representation

{{< algo-sim algo="state-space-search" family="optimization" gif="../../algorithms/gifs/state-space-search.gif" alt="Step-by-step visualization of State space search" >}}

A state-space problem is defined by the tuple $\langle S, A, \text{Actions}(s), \text{Result}(s, a), \text{Cost}(s, a), s_0, G \rangle$:

- **$S$:** The set of all valid problem states.
- **$A$:** The set of all possible actions.
- **$\text{Actions}(s) \subseteq A$:** The applicable actions in state $s$.
- **$\text{Result}(s, a) \to s'$:** The transition model producing successor state $s'$ from $s$ and $a$.
- **$\text{Cost}(s, a) \ge 0$:** The step cost of applying $a$ in $s$.
- **$s_0 \in S$ and $G \subseteq S$:** The initial state and the goal test predicate.

## Search Strategies

State-space search algorithms are divided into **uninformed** (blind) and **informed** (heuristic-guided) methods. Let $b$ be the branching factor, $d$ the depth of the shallowest goal, and $m$ the maximum path depth.

| Algorithm | Strategy | Complete? | Optimal? | Time | Space |
| :--- | :--- | :--- | :--- | :--- | :--- |
| Breadth-First Search (BFS) | Expand shallowest node | Yes | Unit cost | $O(b^d)$ | $O(b^d)$ |
| Depth-First Search (DFS) | Expand deepest node | No | No | $O(b^m)$ | $O(bm)$ |
| Iterative Deepening (IDDFS) | Depth-limited DFS | Yes | Unit cost | $O(b^d)$ | $O(bd)$ |
| Uniform-Cost Search (UCS) | Lowest path cost $g(n)$ | Yes | Yes | $O(b^{1 + \lfloor C^*/\epsilon \rfloor})$ | $O(b^{1 + \lfloor C^*/\epsilon \rfloor})$ |
| Greedy Best-First | Lowest heuristic $h(n)$ | No | No | $O(b^m)$ | $O(b^m)$ |
| $\text{A}^*$ Search | Lowest $f(n) = g(n) + h(n)$ | Yes | If $h$ admissible | Exponential | Exponential |

### Admissible and Consistent Heuristics

For $\text{A}^*$ search, the heuristic $h(n)$ estimates the remaining cost from node $n$ to a goal:
- **Admissible:** $h(n) \le h^*(n)$ (never overestimates the true cost), guaranteeing optimality in tree search.
- **Consistent (Monotone):** $h(n) \le \text{Cost}(n, a) + h(n')$, guaranteeing optimality in graph search without re-expanding closed nodes.

## Trade-offs and Applications

- **Memory vs. Time:** BFS and $\text{A}^*$ require exponential memory to store the frontier and visited set. Memory-bounded variants such as **IDA\*** (Iterative Deepening $\text{A}^*$) and **RBFS** trade extra node re-expansions for $O(bd)$ space.
- **Applications:** Automated planning (STRIPS/PDDL), puzzle solving (8-puzzle, Rubik's Cube), robot motion planning, and theorem proving.

## C# Implementation

The following C# implementation models an implicit state space generically and solves the **8-puzzle** using $\text{A}^*$ search with the Manhattan-distance heuristic.

```csharp
using System;
using System.Collections.Generic;

public interface IStateSpaceProblem<TState> where TState : notnull
{
    TState InitialState { get; }
    bool IsGoal(TState state);
    IEnumerable<(string Action, TState NextState, int StepCost)> Expand(TState state);
    int Heuristic(TState state);
}

public static class StateSpaceSearcher
{
    public static (List<string> Actions, int TotalCost)? AStar<TState>(
        IStateSpaceProblem<TState> problem) where TState : notnull
    {
        var open = new PriorityQueue<(TState State, int G), int>();
        var bestG = new Dictionary<TState, int> { [problem.InitialState] = 0 };
        var parent = new Dictionary<TState, (TState Prev, string Action)>();

        open.Enqueue((problem.InitialState, 0), problem.Heuristic(problem.InitialState));

        while (open.Count > 0)
        {
            var (current, g) = open.Dequeue();

            if (g > bestG[current])
                continue;

            if (problem.IsGoal(current))
            {
                var path = new List<string>();
                TState trace = current;
                while (parent.TryGetValue(trace, out var step))
                {
                    path.Add(step.Action);
                    trace = step.Prev;
                }
                path.Reverse();
                return (path, g);
            }

            foreach (var (action, next, cost) in problem.Expand(current))
            {
                int tentativeG = g + cost;
                if (!bestG.TryGetValue(next, out int prevG) || tentativeG < prevG)
                {
                    bestG[next] = tentativeG;
                    parent[next] = (current, action);
                    int f = tentativeG + problem.Heuristic(next);
                    open.Enqueue((next, tentativeG), f);
                }
            }
        }

        return null;
    }
}

public readonly struct EightPuzzleState : IEquatable<EightPuzzleState>
{
    public readonly int[] Board;
    private readonly int _hash;

    public EightPuzzleState(int[] board)
    {
        Board = (int[])board.Clone();
        var hc = new HashCode();
        foreach (int v in Board) hc.Add(v);
        _hash = hc.ToHashCode();
    }

    public bool Equals(EightPuzzleState other) =>
        Board.AsSpan().SequenceEqual(other.Board);

    public override bool Equals(object? obj) => obj is EightPuzzleState other && Equals(other);
    public override int GetHashCode() => _hash;
}

public sealed class EightPuzzleProblem : IStateSpaceProblem<EightPuzzleState>
{
    private static readonly int[] Goal = [1, 2, 3, 4, 5, 6, 7, 8, 0];
    private static readonly (int Dr, int Dc, string Name)[] Moves =
    [
        (-1, 0, "Up"), (1, 0, "Down"), (0, -1, "Left"), (0, 1, "Right")
    ];

    public EightPuzzleState InitialState { get; }

    public EightPuzzleProblem(int[] initialBoard) =>
        InitialState = new EightPuzzleState(initialBoard);

    public bool IsGoal(EightPuzzleState state) =>
        state.Board.AsSpan().SequenceEqual(Goal);

    public IEnumerable<(string Action, EightPuzzleState NextState, int StepCost)> Expand(EightPuzzleState state)
    {
        int zeroIdx = Array.IndexOf(state.Board, 0);
        int r = zeroIdx / 3, c = zeroIdx % 3;

        foreach (var (dr, dc, name) in Moves)
        {
            int nr = r + dr, nc = c + dc;
            if (nr is >= 0 and < 3 && nc is >= 0 and < 3)
            {
                int nextIdx = nr * 3 + nc;
                var nextBoard = (int[])state.Board.Clone();
                (nextBoard[zeroIdx], nextBoard[nextIdx]) = (nextBoard[nextIdx], nextBoard[zeroIdx]);
                yield return (name, new EightPuzzleState(nextBoard), 1);
            }
        }
    }

    public int Heuristic(EightPuzzleState state)
    {
        int dist = 0;
        for (int i = 0; i < 9; i++)
        {
            int val = state.Board[i];
            if (val == 0) continue;
            int targetIdx = val - 1;
            dist += Math.Abs(i / 3 - targetIdx / 3) + Math.Abs(i % 3 - targetIdx % 3);
        }
        return dist;
    }

    public static void Main()
    {
        var problem = new EightPuzzleProblem([1, 2, 3, 4, 0, 6, 7, 5, 8]);
        var result = StateSpaceSearcher.AStar(problem);

        if (result is { } sol)
        {
            Console.WriteLine($"Solved in {sol.TotalCost} moves: {string.Join(" -> ", sol.Actions)}");
        }
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})
