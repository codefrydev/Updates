---
title: "Alpha–beta pruning"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Alpha–beta pruning is an adversarial tree search optimization for minimax that eliminates branches guaranteed not to affect the final decision."
tags: ["Algorithms", "Optimization"]
keywords: ["Alpha–beta pruning", "Algorithms", "Optimization"]
cover:
    image: "algorithms/covers/alpha-beta-pruning.png"
    alt: "Alpha–beta pruning algorithm thumbnail"
---

**Alpha–beta pruning** is an exact branch-and-bound optimization of the **minimax** algorithm for two-player, zero-sum, deterministic games with perfect information (such as chess, checkers, or Connect Four). It returns the exact same move and score as full minimax while pruning subtrees that cannot possibly influence the root decision.

## How It Works

{{< algo-sim algo="alpha-beta-pruning" family="optimization" gif="../../algorithms/gifs/alpha-beta-pruning.gif" alt="Step-by-step visualization of Alpha–beta pruning" >}}

Minimax alternates between a **maximizing** player (trying to maximize the evaluation score) and a **minimizing** player (trying to minimize it). Alpha–beta pruning tracks two bounds along the current search path:

- **$\alpha$**: the best (highest) score the maximizing player is already guaranteed along the path to the root. Initially $\alpha = -\infty$.
- **$\beta$**: the best (lowest) score the minimizing player is already guaranteed along the path to the root. Initially $\beta = +\infty$.

The interval $[\alpha, \beta]$ is the *search window* of scores that can still affect the outcome:

1. **$\beta$-cutoff (at a maximizing node)**: If a child returns a value $v \ge \beta$, the minimizing ancestor above this node already has a better (lower) alternative elsewhere and will never allow play to reach this node. Remaining children are pruned.
2. **$\alpha$-cutoff (at a minimizing node)**: If a child returns a value $v \le \alpha$, the maximizing ancestor above this node already has a better (higher) alternative and will never choose this branch. Remaining children are pruned.

### Fail-Soft vs. Fail-Hard

- **Fail-hard** clamps the returned value to $[\alpha, \beta]$.
- **Fail-soft** returns the actual best value $v$ found even when $v < \alpha$ or $v > \beta$. Fail-soft is preferred in practice because the tighter out-of-window bound gives better information when combined with transposition tables or aspiration-window re-searches.

## Complexity and Move Ordering

For a uniform game tree with branching factor $b$ and search depth $d$:

| Scenario | Leaf evaluations | Effective branching factor |
| :--- | :--- | :--- |
| **Worst-case ordering** | $O(b^d)$ | $b$ (no pruning) |
| **Random ordering** | $\Theta\!\left((b/2)^d\right)$ (independent binary leaves) | $\approx b/2$ |
| **Optimal ordering** | $O(b^{\lceil d/2 \rceil} + b^{\lfloor d/2 \rfloor}) = O(b^{d/2})$ | $\sqrt{b}$ |

- **Space complexity**: $O(d)$ for depth-first traversal.
- **Doubled search depth**: Under optimal move ordering, alpha–beta evaluates roughly the square root of the nodes required by minimax, allowing the search to go twice as deep in the same time budget.

### Practical Enhancements

Because pruning efficiency depends exponentially on examining strong moves first, engines combine alpha–beta with:
- **Iterative deepening**: Search depth $1, 2, \dots, d$ sequentially, using the best move from depth $k-1$ to order depth $k$.
- **Move ordering heuristics**: Examine captures, checks, and *killer moves* (quiet moves that caused a cutoff at the same ply) first.
- **Zero-window (PVS / NegaScout) & aspiration windows**: Search with a narrow window $[\alpha, \alpha + 1]$ to prove a move is worse than the principal variation, re-searching only on a fail-high.

## C# Implementation

The following C# implementation provides a fail-soft alpha–beta search over a generic game-state interface, returning both the optimal evaluation score and the best move.

```csharp
using System;
using System.Collections.Generic;

public interface IGameState<TMove>
{
    bool IsTerminal { get; }
    bool IsMaximizingTurn { get; }
    int Evaluate();
    IEnumerable<TMove> GetMoves();
    IGameState<TMove> ApplyMove(TMove move);
}

public static class AlphaBetaSearch
{
    public readonly record struct SearchResult<TMove>(int Score, TMove? BestMove);

    public static SearchResult<TMove> Search<TMove>(IGameState<TMove> root, int depth)
    {
        return AlphaBeta(root, depth, int.MinValue / 2, int.MaxValue / 2);
    }

    private static SearchResult<TMove> AlphaBeta<TMove>(
        IGameState<TMove> state,
        int depth,
        int alpha,
        int beta)
    {
        if (depth == 0 || state.IsTerminal)
            return new SearchResult<TMove>(state.Evaluate(), default);

        TMove? bestMove = default;

        if (state.IsMaximizingTurn)
        {
            int bestScore = int.MinValue / 2;
            foreach (TMove move in state.GetMoves())
            {
                int score = AlphaBeta(state.ApplyMove(move), depth - 1, alpha, beta).Score;
                if (score > bestScore)
                {
                    bestScore = score;
                    bestMove = move;
                }
                alpha = Math.Max(alpha, bestScore);
                if (bestScore >= beta)
                    break; // Beta cutoff
            }
            return new SearchResult<TMove>(bestScore, bestMove);
        }
        else
        {
            int bestScore = int.MaxValue / 2;
            foreach (TMove move in state.GetMoves())
            {
                int score = AlphaBeta(state.ApplyMove(move), depth - 1, alpha, beta).Score;
                if (score < bestScore)
                {
                    bestScore = score;
                    bestMove = move;
                }
                beta = Math.Min(beta, bestScore);
                if (bestScore <= alpha)
                    break; // Alpha cutoff
            }
            return new SearchResult<TMove>(bestScore, bestMove);
        }
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})
