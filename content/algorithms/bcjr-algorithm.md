---
title: "BCJR algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "The Bahl–Cocke–Jelinek–Raviv (BCJR) algorithm performs maximum a posteriori (MAP) soft-output decoding on trellises for convolutional and linear block codes."
tags: ["Algorithms", "Data Structures"]
keywords: ["BCJR algorithm", "MAP Decoding", "Trellis", "Turbo Codes", "Forward-Backward Algorithm"]
cover:
    image: "algorithms/covers/bcjr-algorithm.png"
    alt: "BCJR algorithm algorithm thumbnail"
---

The **Bahl–Cocke–Jelinek–Raviv (BCJR) algorithm** (1974) is a **maximum a posteriori (MAP)** decoding algorithm for error-correcting codes represented on a trellis, such as convolutional codes and linear block codes. Unlike the Viterbi algorithm—which finds the single most likely *sequence* (hard decision)—BCJR computes the exact **posterior probability** (soft output, typically expressed as a log-likelihood ratio) for every individual bit or symbol. This soft-output property makes BCJR the core building block of iterative **turbo decoders**.

## How It Works

{{< algo-sim algo="bcjr-algorithm" family="numerical" gif="../../algorithms/gifs/bcjr-algorithm.gif" alt="Step-by-step visualization of BCJR algorithm" >}}

Let $S_k$ denote the encoder state at time step $k \in \{0, \dots, N\}$, and let $y_1^N = (y_1, \dots, y_N)$ be the received noisy channel sequence. BCJR is a forward–backward dynamic programming algorithm over the trellis using three metrics:

- **Forward metric**: $\alpha_k(s) = P(S_k = s,\, y_1^k)$
- **Backward metric**: $\beta_k(s) = P(y_{k+1}^N \mid S_k = s)$
- **Branch metric**: $\gamma_k(s', s) = P(S_k = s,\, y_k \mid S_{k-1} = s')$

The branch metric $\gamma_k(s', s)$ combines the *a priori* probability of the input symbol $u_k$ driving the transition $s' \to s$ with the channel likelihood $P(y_k \mid x_k)$ of the transmitted symbol $x_k$.

### Forward and Backward Recursions

1. **Initialization**: If the encoder starts in state $0$ and terminates in state $0$, set $\alpha_0(0) = 1$, $\alpha_0(s \ne 0) = 0$, and $\beta_N(0) = 1$, $\beta_N(s \ne 0) = 0$.
2. **Forward pass** ($k = 1, \dots, N$):
   $$\alpha_k(s) = \sum_{s'} \alpha_{k-1}(s')\,\gamma_k(s', s)$$
3. **Backward pass** ($k = N, \dots, 1$):
   $$\beta_{k-1}(s') = \sum_{s} \gamma_k(s', s)\,\beta_k(s)$$
4. **Posterior (APP) computation**: The joint probability of a transition $(s', s)$ at step $k$ given the full observation is proportional to:
   $$P(S_{k-1} = s',\, S_k = s \mid y_1^N) \propto \alpha_{k-1}(s')\,\gamma_k(s', s)\,\beta_k(s)$$

For binary input $u_k \in \{0, 1\}$, the **log-likelihood ratio (LLR)** is obtained by summing over all transitions $\mathcal{T}_1$ where $u_k = 1$ and $\mathcal{T}_0$ where $u_k = 0$:

$$L(u_k \mid y_1^N) = \ln \frac{\sum_{(s', s) \in \mathcal{T}_1} \alpha_{k-1}(s')\,\gamma_k(s', s)\,\beta_k(s)}{\sum_{(s', s) \in \mathcal{T}_0} \alpha_{k-1}(s')\,\gamma_k(s', s)\,\beta_k(s)}$$

## Log-MAP and Max-Log-MAP Variants

Multiplying many small probabilities in the probability domain causes floating-point underflow. Practical decoders operate in the **log domain** (Log-MAP), turning products into sums via the Jacobian logarithm:

$$\ln(e^x + e^y) = \max(x, y) + \ln\bigl(1 + e^{-\lvert x - y \rvert}\bigr)$$

- **Log-MAP**: Retains the correction term $\ln(1 + e^{-\lvert x - y \rvert})$ (often via a small lookup table) and is mathematically exact.
- **Max-Log-MAP**: Drops the correction term, replacing $\ln(e^x + e^y)$ with $\max(x, y)$. This is faster and insensitive to SNR scaling, at a slight cost in bit-error-rate performance.
- **Windowed BCJR**: Processes the trellis in overlapping sliding windows of length $W \ll N$ to bound memory and latency for long frames.

## Complexity and Trade-offs

Let $N$ be the frame length and $\lvert S \rvert$ the number of trellis states (each with $2^k$ outgoing edges for $k$ input bits):

| Metric | Bound | Notes |
| --- | --- | --- |
| Time complexity | $O(N \cdot \lvert S \rvert)$ | Requires one forward pass, one backward pass, and one LLR pass |
| Space complexity | $O(N \cdot \lvert S \rvert)$ | Must store $\alpha_k(s)$ across all $N$ steps (reduced to $O(W \cdot \lvert S \rvert)$ with windowing) |

Compared to Viterbi, BCJR roughly doubles the computation and requires storing forward metrics for the backward pass, but provides soft reliability information essential for iterative decoding.

## C# Implementation

The following C# implementation demonstrates the **Log-MAP BCJR** algorithm on a rate-$1/2$, 2-state convolutional code ($G = [1, 1+D]$, or $s' \xrightarrow{u} (u, u \oplus s')$) over an AWGN channel with BPSK modulation.

```csharp
using System;

public static class BcjrDecoder
{
    private const double NegInf = -1e30;

    // Jacobian logarithm: ln(exp(a) + exp(b))
    private static double LogSumExp(double a, double b)
    {
        if (a <= NegInf) return b;
        if (b <= NegInf) return a;
        double max = Math.Max(a, b);
        return max + Math.Log(1.0 + Math.Exp(-Math.Abs(a - b)));
    }

    /// <summary>
    /// Decodes BPSK-modulated noisy symbols for a terminated 2-state convolutional code (G = [1, 1+D]).
    /// Returns posterior LLR ln(P(u_k = 1) / P(u_k = 0)) for each time step.
    /// </summary>
    public static double[] DecodeLogMap(
        (double y0, double y1)[] received,
        double[] priorLlr,
        double noiseVariance)
    {
        int n = received.Length;
        const int numStates = 2;

        // Trellis transitions for state s in {0, 1}, input u in {0, 1}:
        // nextState = u, coded bits = (u, u ^ s)
        var alpha = new double[n + 1, numStates];
        var beta = new double[n + 1, numStates];

        for (int k = 0; k <= n; k++)
            for (int s = 0; s < numStates; s++)
                alpha[k, s] = beta[k, s] = NegInf;

        alpha[0, 0] = 0.0; // Known start state 0
        beta[n, 0] = 0.0;  // Known terminated state 0

        double lc = 2.0 / noiseVariance; // Channel reliability factor for BPSK (+1/-1)

        double BranchMetric(int k, int sPrev, int u)
        {
            int c0 = u;
            int c1 = u ^ sPrev;
            // Map bit 0 -> +1.0, bit 1 -> -1.0
            double x0 = c0 == 0 ? 1.0 : -1.0;
            double x1 = c1 == 0 ? 1.0 : -1.0;

            double prior = (u == 1) ? 0.5 * priorLlr[k] : -0.5 * priorLlr[k];
            double channel = 0.5 * lc * (received[k].y0 * x0 + received[k].y1 * x1);
            return prior + channel;
        }

        // Forward pass
        for (int k = 1; k <= n; k++)
        {
            for (int sPrev = 0; sPrev < numStates; sPrev++)
            {
                for (int u = 0; u <= 1; u++)
                {
                    int sNext = u;
                    double gamma = BranchMetric(k - 1, sPrev, u);
                    alpha[k, sNext] = LogSumExp(alpha[k, sNext], alpha[k - 1, sPrev] + gamma);
                }
            }
        }

        // Backward pass
        for (int k = n; k >= 1; k--)
        {
            for (int sPrev = 0; sPrev < numStates; sPrev++)
            {
                for (int u = 0; u <= 1; u++)
                {
                    int sNext = u;
                    double gamma = BranchMetric(k - 1, sPrev, u);
                    beta[k - 1, sPrev] = LogSumExp(beta[k - 1, sPrev], gamma + beta[k, sNext]);
                }
            }
        }

        // Soft LLR output
        double[] llr = new double[n];
        for (int k = 0; k < n; k++)
        {
            double logP0 = NegInf;
            double logP1 = NegInf;

            for (int sPrev = 0; sPrev < numStates; sPrev++)
            {
                for (int u = 0; u <= 1; u++)
                {
                    int sNext = u;
                    double metric = alpha[k, sPrev] + BranchMetric(k, sPrev, u) + beta[k + 1, sNext];
                    if (u == 0) logP0 = LogSumExp(logP0, metric);
                    else logP1 = LogSumExp(logP1, metric);
                }
            }

            llr[k] = logP1 - logP0;
        }

        return llr;
    }

    public static void Main()
    {
        // Encode bits [1, 0, 1, 0] (last 0 terminates state to 0)
        int[] bits = { 1, 0, 1, 0 };
        var received = new (double, double)[bits.Length];
        int state = 0;
        for (int i = 0; i < bits.Length; i++)
        {
            int u = bits[i];
            double x0 = u == 0 ? 1.0 : -1.0;
            double x1 = (u ^ state) == 0 ? 1.0 : -1.0;
            received[i] = (x0, x1);
            state = u;
        }

        // Corrupt the first systematic observation slightly
        received[0] = (0.1, received[0].Item2);

        double[] priors = new double[bits.Length];
        double[] llr = DecodeLogMap(received, priors, noiseVariance: 0.5);

        for (int i = 0; i < llr.Length; i++)
            Console.WriteLine($"Bit {i}: LLR = {llr[i]:F2} -> Decoded = {(llr[i] > 0 ? 1 : 0)}");
    }
}
```

## Related Guide

- [Data Structures Algorithms]({{< relref "searching-trees-and-data-structures" >}})
