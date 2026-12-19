---
title: "Context tree weighting"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Context tree weighting (CTW) is a lossless compression and sequential prediction algorithm that mixes an exponential number of variable-order Markov models in linear time."
tags: ["Algorithms", "Compression"]
keywords: ["Context tree weighting", "Algorithms", "Compression"]
cover:
    image: "algorithms/covers/context-tree-weighting.png"
    alt: "Context tree weighting algorithm thumbnail"
---

**Context tree weighting (CTW)** is a universal lossless compression and sequential prediction algorithm introduced by Willems, Shtarkov, and Tjalkens (1995). It achieves both strong theoretical redundancy guarantees and strong practical compression on binary and byte-level sources by forming a Bayesian mixture over all bounded-depth variable-order Markov models (context trees) simultaneously.

## How Context Tree Weighting Works

{{< algo-sim algo="context-tree-weighting" family="compression" gif="../../algorithms/gifs/context-tree-weighting.gif" alt="Step-by-step visualization of Context tree weighting" >}}

Given a binary sequence $x_1 x_2 \dots x_n$ and a maximum context depth $D$, CTW maintains a binary **context tree** of depth $D$. Each node $s$ corresponds to a suffix (context) of up to $D$ recent bits and stores:

1. **Symbol Counts $(a_s, b_s)$:** The number of `0`s ($a_s$) and `1`s ($b_s$) observed immediately following context $s$.
2. **KT Estimator Probability $P_e(s)$:** The Krichevsky–Trofimov (KT) sequential probability estimate for a memoryless source at node $s$. Given counts $(a_s, b_s)$, the sequential update for the next bit $x_t$ is:

$$
P_e(x_t = 0 \mid a_s, b_s) = \frac{a_s + \tfrac{1}{2}}{a_s + b_s + 1}, \qquad P_e(x_t = 1 \mid a_s, b_s) = \frac{b_s + \tfrac{1}{2}}{a_s + b_s + 1}
$$

3. **Weighted Probability $P_w(s)$:** Combines the node's own memoryless model $P_e(s)$ with the product of its two children's weighted probabilities $P_w(0s)$ and $P_w(1s)$:

$$
P_w(s) = \begin{cases}
P_e(s) & \text{if } \lvert s \rvert = D \text{ (leaf)} \cr
\tfrac{1}{2} P_e(s) + \tfrac{1}{2} P_w(0s)\, P_w(1s) & \text{if } \lvert s \rvert < D \text{ (internal node)}
\end{cases}
$$

Because there are $\approx 2^{2^D}$ possible pruned context trees of depth at most $D$, enumerating them explicitly would be intractable. By weighting recursively at each node with factor $\frac{1}{2}$, CTW implicitly averages over **every** tree model of depth $\le D$ in a single bottom-up pass along the $D + 1$ nodes on the active context path.

To avoid floating-point underflow over long sequences, practical implementations store log-probabilities $\log P_e(s)$ and $\log P_w(s)$ (or log-ratios $\log(P_w / P_e)$) and compute the mixture using log-sum-exp.

## Complexity and Properties

- **Time Complexity:** $O(D)$ per bit, or $O(nD)$ for a sequence of length $n$, since each bit only updates the $D + 1$ nodes along its context path.
- **Space Complexity:** $O(nD)$ worst case (or $O(2^D)$ bounded) when nodes are allocated lazily.
- **Optimality:** CTW achieves the Rissanen lower bound on model redundancy for any bounded-depth tree source, matching the best tree model in hindsight up to a small parameter-cost penalty.
- **Trade-offs:** Standard CTW operates on binary alphabets; multi-alphabet sources (such as ASCII bytes) are handled either by decomposing each byte into 8 bit-level contexts or by using multi-alphabet KT priors.

## C# Implementation

The following C# implementation provides a numerically stable log-domain Context Tree Weighting predictor for binary sequences, suitable for pairing with an arithmetic coder.

```csharp
using System;
using System.Collections.Generic;

public sealed class ContextTreeWeighting
{
    private sealed class Node
    {
        public int Count0;
        public int Count1;
        public double LogPe;
        public double LogPw;
        public Node? Child0;
        public Node? Child1;
    }

    private readonly int _depth;
    private readonly Node _root = new();
    private readonly List<int> _history = new();

    public ContextTreeWeighting(int maxDepth = 8)
    {
        if (maxDepth < 1) throw new ArgumentOutOfRangeException(nameof(maxDepth));
        _depth = maxDepth;
    }

    /// <summary>
    /// Predicts the probability of bit 1 given the current context, without updating the tree.
    /// </summary>
    public double PredictProb1()
    {
        double logRootBefore = _root.LogPw;
        double logRootWith1 = SimulateUpdate(1);
        return Math.Clamp(Math.Exp(logRootWith1 - logRootBefore), 1e-9, 1.0 - 1e-9);
    }

    /// <summary>
    /// Updates the context tree with the observed bit (0 or 1) and returns its log-probability.
    /// </summary>
    public double Update(int bit)
    {
        if (bit != 0 && bit != 1) throw new ArgumentException("Bit must be 0 or 1.", nameof(bit));

        var path = CollectPath(createMissing: true);
        double logBefore = _root.LogPw;

        for (int i = path.Length - 1; i >= 0; i--)
        {
            Node node = path[i];
            int total = node.Count0 + node.Count1;
            double ktProb = (bit == 0 ? node.Count0 + 0.5 : node.Count1 + 0.5) / (total + 1.0);
            node.LogPe += Math.Log(ktProb);

            if (bit == 0) node.Count0++;
            else node.Count1++;

            if (i == path.Length - 1)
            {
                node.LogPw = node.LogPe;
            }
            else
            {
                double logChildren = (node.Child0?.LogPw ?? 0.0) + (node.Child1?.LogPw ?? 0.0);
                node.LogPw = LogHalfSum(node.LogPe, logChildren);
            }
        }

        _history.Add(bit);
        return _root.LogPw - logBefore;
    }

    private double SimulateUpdate(int bit)
    {
        var path = CollectPath(createMissing: false);
        double childLogPw = 0.0;

        for (int i = _depth; i >= 0; i--)
        {
            Node? node = i < path.Length ? path[i] : null;
            int c0 = node?.Count0 ?? 0;
            int c1 = node?.Count1 ?? 0;
            double oldLogPe = node?.LogPe ?? 0.0;
            double newLogPe = oldLogPe + Math.Log((bit == 0 ? c0 + 0.5 : c1 + 0.5) / (c0 + c1 + 1.0));

            if (i == _depth)
            {
                childLogPw = newLogPe;
            }
            else
            {
                int ctxBit = _history.Count - 1 - i >= 0 ? _history[_history.Count - 1 - i] : 0;
                double otherLogPw = 0.0;
                if (node is not null)
                    otherLogPw = ctxBit == 0 ? (node.Child1?.LogPw ?? 0.0) : (node.Child0?.LogPw ?? 0.0);

                childLogPw = LogHalfSum(newLogPe, childLogPw + otherLogPw);
            }
        }

        return childLogPw;
    }

    private Node[] CollectPath(bool createMissing)
    {
        var nodes = new List<Node>(_depth + 1) { _root };
        Node current = _root;

        for (int d = 0; d < _depth; d++)
        {
            int idx = _history.Count - 1 - d;
            int ctxBit = idx >= 0 ? _history[idx] : 0;

            Node? next = ctxBit == 0 ? current.Child0 : current.Child1;
            if (next is null)
            {
                if (!createMissing) break;
                next = new Node();
                if (ctxBit == 0) current.Child0 = next;
                else current.Child1 = next;
            }
            nodes.Add(next);
            current = next;
        }

        return nodes.ToArray();
    }

    private static double LogHalfSum(double logA, double logB)
    {
        double max = Math.Max(logA, logB);
        double min = Math.Min(logA, logB);
        return max + Math.Log(0.5 + 0.5 * Math.Exp(min - max));
    }
}
```

## Related Guide

- [Compression Algorithms]({{< relref "compression-and-encoding" >}})
