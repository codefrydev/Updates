---
title: "Viterbi algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A dynamic programming algorithm for finding the most probable sequence of hidden states (the Viterbi path) in a Hidden Markov Model."
tags: ["Algorithms", "Numerical"]
keywords: ["Viterbi algorithm", "Algorithms", "Numerical"]
cover:
    image: "algorithms/covers/viterbi-algorithm.png"
    alt: "Viterbi algorithm algorithm thumbnail"
---

The **Viterbi algorithm**, introduced by Andrew Viterbi in 1967, is a dynamic programming algorithm that finds the most likely sequence of hidden states—called the **Viterbi path**—that explains a sequence of observed events in a **Hidden Markov Model (HMM)** or related graphical model.

## Problem Formulation

{{< algo-sim algo="viterbi-algorithm" family="numerical" gif="../../algorithms/gifs/viterbi-algorithm.gif" alt="Step-by-step visualization of Viterbi algorithm" >}}

Consider an HMM defined by:
- A set of $N$ hidden states $S = \{0, 1, \dots, N - 1\}$.
- Initial state probabilities $\pi_s = P(q_0 = s)$.
- Transition probabilities $a_{r, s} = P(q_t = s \mid q_{t-1} = r)$.
- Emission probabilities $b_s(o) = P(O_t = o \mid q_t = s)$.
- A sequence of $T$ observations $O = (o_0, o_1, \dots, o_{T-1})$.

We want to find the state sequence $q^* = \arg\max_{q_0, \dots, q_{T-1}} P(q_0, \dots, q_{T-1}, O)$.

## Dynamic Programming Recurrence

Define $V_{t, s}$ as the maximum probability of any state sequence of length $t + 1$ ending in state $s$ while emitting $(o_0, \dots, o_t)$, and $Q_{t, s}$ as the backpointer storing the optimal predecessor state:

$$V_{t, s} = \begin{cases} \pi_s \cdot b_s(o_0) & \text{if } t = 0 \cr \max_{r \in S} \bigl(V_{t-1, r} \cdot a_{r, s}\bigr) \cdot b_s(o_t) & \text{if } t > 0 \end{cases}$$

$$Q_{t, s} = \arg\max_{r \in S} \bigl(V_{t-1, r} \cdot a_{r, s}\bigr) \quad (t > 0).$$

### Log-Space Formulation

For long sequences, multiplying many probabilities causes floating-point underflow. In practice, the recurrence is evaluated in **log-probability space**, turning products into sums:

$$\log V_{t, s} = \begin{cases} \log \pi_s + \log b_s(o_0) & \text{if } t = 0 \cr \max_{r \in S} \bigl(\log V_{t-1, r} + \log a_{r, s}\bigr) + \log b_s(o_t) & \text{if } t > 0 \end{cases}$$

Once $t = T - 1$ is reached, the optimal final state is $q^*_{T-1} = \arg\max_{s \in S} \log V_{T-1, s}$, and the full path is recovered by backtracking $q^*_t = Q_{t+1, q^*_{t+1}}$ for $t = T - 2, \dots, 0$.

## Complexity and Variants

- **Time Complexity:** $O(T \cdot \lvert S \rvert^2)$ in general, or $O(T \cdot (\lvert S \rvert + \lvert E \rvert))$ when iterating only over non-zero transitions $E$.
- **Space Complexity:** $O(T \cdot \lvert S \rvert)$ to store the backpointer table (the score table only needs the current and previous columns, $O(\lvert S \rvert)$).
- **Soft-Output Viterbi Algorithm (SOVA):** Tracks the metric difference between the winning and runner-up paths at each trellis node to output per-symbol reliability scores.
- **Applications:** Convolutional code decoding (wireless/satellite communications), speech recognition, part-of-speech tagging, and biological sequence alignment.

## C# Implementation

```csharp
using System;

public static class ViterbiDecoder
{
    /// <summary>
    /// Finds the most likely hidden state sequence using log-probabilities to prevent underflow.
    /// </summary>
    /// <param name="observations">Observed symbol indices of length T.</param>
    /// <param name="initProb">Initial probabilities of length N.</param>
    /// <param name="transProb">N x N transition probability matrix.</param>
    /// <param name="emitProb">N x M emission probability matrix.</param>
    public static int[] Decode(
        int[] observations,
        double[] initProb,
        double[,] transProb,
        double[,] emitProb)
    {
        if (observations.Length == 0)
            return Array.Empty<int>();

        int tLen = observations.Length;
        int nStates = initProb.Length;

        var prevScores = new double[nStates];
        var currScores = new double[nStates];
        var backpointers = new int[tLen, nStates];

        // Initialization (t = 0)
        for (int s = 0; s < nStates; s++)
        {
            prevScores[s] = SafeLog(initProb[s]) + SafeLog(emitProb[s, observations[0]]);
        }

        // Dynamic programming forward pass
        for (int t = 1; t < tLen; t++)
        {
            int obs = observations[t];
            for (int s = 0; s < nStates; s++)
            {
                double bestScore = double.NegativeInfinity;
                int bestPrev = 0;
                double logEmit = SafeLog(emitProb[s, obs]);

                for (int r = 0; r < nStates; r++)
                {
                    double candidate = prevScores[r] + SafeLog(transProb[r, s]) + logEmit;
                    if (candidate > bestScore)
                    {
                        bestScore = candidate;
                        bestPrev = r;
                    }
                }

                currScores[s] = bestScore;
                backpointers[t, s] = bestPrev;
            }

            (prevScores, currScores) = (currScores, prevScores);
        }

        // Termination and backtracking
        int bestFinalState = 0;
        for (int s = 1; s < nStates; s++)
        {
            if (prevScores[s] > prevScores[bestFinalState])
                bestFinalState = s;
        }

        var path = new int[tLen];
        path[tLen - 1] = bestFinalState;
        for (int t = tLen - 2; t >= 0; t--)
        {
            path[t] = backpointers[t + 1, path[t + 1]];
        }

        return path;
    }

    private static double SafeLog(double p) =>
        p > 0.0 ? Math.Log(p) : double.NegativeInfinity;
}
```

## Related Guide

- [Numerical Algorithms]({{< relref "numerical-signal-and-vision" >}})
