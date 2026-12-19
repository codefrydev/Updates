---
title: "Optimal solutions for Rubik's Cube"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Optimal Rubik's Cube solving finds minimum-length move sequences in the Half-Turn or Quarter-Turn Metric using group-theoretic reductions, pattern databases, and IDA*."
tags: ["Algorithms", "Optimization"]
keywords: ["Rubik's Cube", "God's number", "Kociemba's algorithm", "Korf's algorithm", "IDA*", "Algorithms"]
cover:
    image: "algorithms/covers/optimal-solutions-for-rubiks-cube.png"
    alt: "Optimal solutions for Rubik's Cube algorithm thumbnail"
---

Finding **optimal solutions for the Rubik's Cube** means computing the shortest sequence of moves that transforms a scrambled $3 \times 3 \times 3$ cube into the solved state. With $43{,}252{,}003{,}274{,}489{,}856{,}000 \approx 4.3 \times 10^{19}$ reachable states, brute-force search is impossible; practical solvers combine **group theory**, **admissible heuristics (pattern databases)**, and **Iterative Deepening A\* (IDA\*)**.

## Turn Metrics and God's Number

{{< algo-sim algo="optimal-solutions-for-rubiks-cube" family="optimization" gif="../../algorithms/gifs/optimal-solutions-for-rubiks-cube.gif" alt="Step-by-step visualization of Optimal solutions for Rubik's Cube" >}}

In Singmaster notation, $U, D, L, R, F, B$ denote $90^\circ$ clockwise turns of the Up, Down, Left, Right, Front, and Back faces; `'` denotes a $90^\circ$ counterclockwise turn; and `2` denotes a $180^\circ$ half-turn.

- **Half-Turn Metric (HTM / FTM)**: Any outer-face turn ($90^\circ$ or $180^\circ$) counts as $1$ move. In 2010, Rokicki, Kociemba, Davidson, and Dethridge proved that **God's number** (the diameter of the cube's Cayley graph in HTM) is **$20$**.
- **Quarter-Turn Metric (QTM)**: Each $90^\circ$ turn counts as $1$ move ($180^\circ$ counts as $2$). In 2014, Rokicki and Davidson proved that God's number in QTM is **$26$**.

## Key Solving Algorithms

| Algorithm | Approach | Optimality | Typical Performance |
| :--- | :--- | :--- | :--- |
| **Thistlethwaite (1981)** | 4-phase descent through nested subgroups $G_0 \supset G_1 \supset G_2 \supset G_3 \supset \{1\}$ | Suboptimal ($\le 45$ HTM) | Instantaneous via coset lookup tables |
| **4-List / Shamir (1989)** | Meet-in-the-middle bidirectional search | Optimal (if continued) | Memory-intensive |
| **Kociemba (1992)** | 2-phase IDA* via $G_1 = \langle U, D, R^2, L^2, F^2, B^2 \rangle$ | Suboptimal ($\le 20$ HTM); Optimal in 1-phase mode | Sub-second for $\le 20$ moves |
| **Korf (1997)** | IDA* with corner & 6-edge pattern databases | Guaranteed Optimal | Minutes to hours for 18+ moves |
| **Feather (2015)** | 2-phase IDA* via 3-color reduction exploiting all 48 cube symmetries | Optimal & Suboptimal | Fast optimal solving up to 20 moves |

## Move Pruning in Cube Search

Because the cube has $18$ face moves ($6$ faces $\times 3$ turn amounts), a naive search tree has branching factor $18$. Solvers reduce the effective branching factor to $\approx 13.35$ using two canonical pruning rules:
1. Never turn the **same face** twice in a row (e.g., `U` followed by `U'` or `U2`).
2. Enforce a fixed order on **commuting opposite faces** (e.g., allow `U` followed by `D`, but forbid `D` followed by `U`), eliminating duplicate states reached by swapping commuting moves.

## C# Implementation (IDA\* Search Engine with Axis Pruning)

```csharp
using System;
using System.Collections.Generic;

public interface ICubeState<TSelf> where TSelf : ICubeState<TSelf>
{
    bool IsSolved { get; }
    int HeuristicLowerBound();
    TSelf ApplyMove(int face, int power); // face: 0..5 (U,D,L,R,F,B), power: 1,2,3 (90,180,270)
}

public static class CubeIdaStarSolver
{
    private static readonly string[] FaceNames = { "U", "D", "L", "R", "F", "B" };
    private static readonly string[] PowerSuffix = { "", "", "2", "'" };

    public static List<string>? SolveOptimal<TState>(TState start, int maxDepth = 20)
        where TState : ICubeState<TState>
    {
        int bound = start.HeuristicLowerBound();
        var path = new List<(int Face, int Power)>();

        while (bound <= maxDepth)
        {
            int nextBound = Search(start, g: 0, bound, lastFace: -1, path);
            if (nextBound == 0)
            {
                var moves = new List<string>(path.Count);
                foreach (var (face, power) in path)
                    moves.Add(FaceNames[face] + PowerSuffix[power]);
                return moves;
            }
            if (nextBound == int.MaxValue)
                return null;

            bound = nextBound;
        }

        return null;
    }

    private static int Search<TState>(
        TState state,
        int g,
        int bound,
        int lastFace,
        List<(int Face, int Power)> path)
        where TState : ICubeState<TState>
    {
        int f = g + state.HeuristicLowerBound();
        if (f > bound)
            return f;
        if (state.IsSolved)
            return 0;

        int minExceeded = int.MaxValue;

        for (int face = 0; face < 6; face++)
        {
            // Prune consecutive moves on the same face.
            if (face == lastFace)
                continue;

            // Prune commuting opposite faces in reverse order: (D->U, R->L, B->F).
            // Faces are paired as (0,1), (2,3), (4,5).
            if (lastFace >= 0 && (face / 2 == lastFace / 2) && face < lastFace)
                continue;

            for (int power = 1; power <= 3; power++)
            {
                TState next = state.ApplyMove(face, power);
                path.Add((face, power));

                int result = Search(next, g + 1, bound, face, path);
                if (result == 0)
                    return 0;
                if (result < minExceeded)
                    minExceeded = result;

                path.RemoveAt(path.Count - 1);
            }
        }

        return minExceeded;
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})
