---
title: "Optimality criterion"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "An optimality criterion is a quantitative objective function used in statistics, phylogenetics, and experimental design to rank candidate models or hypotheses."
tags: ["Algorithms", "Optimization"]
keywords: ["Optimality criterion", "Model selection", "AIC", "BIC", "Maximum likelihood", "Algorithms"]
cover:
    image: "algorithms/covers/optimality-criterion.png"
    alt: "Optimality criterion algorithm thumbnail"
---

In statistics, machine learning, and operations research, an **optimality criterion** is a formal objective function $C(M \mid D)$ that scores how well a candidate model or hypothesis $M$ explains observed data $D$. Given a set of candidate models $\mathcal{M}$, model selection chooses the candidate that optimizes the criterion (minimizing loss or maximizing likelihood/posterior probability).

Because different criteria weight fit, robustness, and complexity differently, two valid criteria can select different models on the same dataset.

## Common Optimality Criteria

{{< algo-sim algo="optimality-criterion" family="optimization" gif="../../algorithms/gifs/optimality-criterion.gif" alt="Step-by-step visualization of Optimality criterion" >}}

| Criterion | Formula / Definition | Purpose & Trade-offs |
| :--- | :--- | :--- |
| **Residual Sum of Squares (RSS)** | $\sum_{i=1}^n (y_i - \hat{y}_i)^2$ | Penalizes large errors quadratically; sensitive to outliers |
| **Least Absolute Deviations (LAD)** | $\sum_{i=1}^n \lvert y_i - \hat{y}_i \rvert$ | Robust to outliers; non-differentiable at zero |
| **Maximum Likelihood (MLE)** | $\arg\max_\theta \ln L(\theta \mid D)$ | Asymptotically efficient; can overfit without complexity penalties |
| **Akaike Information Criterion (AIC)** | $2k - 2\ln(\hat{L})$ | Balances fit and parameter count $k$; favors predictive accuracy |
| **Bayesian Information Criterion (BIC)** | $k\ln(n) - 2\ln(\hat{L})$ | Stronger complexity penalty for $n \ge 8$; favors parsimonious true models |
| **Maximum Parsimony** | Minimum evolutionary state changes | Used in phylogenetics; ignores branch-length likelihoods |

In **optimal experimental design**, criteria are also defined on the Fisher information matrix $\mathbf{I}(\theta)$:
- **D-optimality** maximizes $\det(\mathbf{I})$, minimizing the volume of the parameter confidence ellipsoid.
- **A-optimality** minimizes $\operatorname{tr}(\mathbf{I}^{-1})$, minimizing the average variance of parameter estimates.
- **E-optimality** maximizes $\lambda_{\min}(\mathbf{I})$, minimizing the worst-case variance.

## C# Implementation (Model Selection via RSS, AIC, and BIC)

```csharp
using System;
using System.Collections.Generic;

public static class OptimalityCriteria
{
    public readonly record struct ModelScore(string Name, int Parameters, double Rss, double Aic, double Bic);

    /// <summary>
    /// Computes Gaussian-error AIC and BIC from residual sum of squares (RSS).
    /// </summary>
    public static ModelScore EvaluateGaussianModel(string name, double[] observed, double[] predicted, int parameterCount)
    {
        if (observed.Length != predicted.Length || observed.Length == 0)
            throw new ArgumentException("Observed and predicted arrays must have the same nonzero length.");

        int n = observed.Length;
        double rss = 0.0;
        for (int i = 0; i < n; i++)
        {
            double err = observed[i] - predicted[i];
            rss += err * err;
        }

        // Under Gaussian i.i.d. errors, -2 ln(L_hat) = n * ln(RSS / n) + const.
        double sigmaSq = Math.Max(rss / n, 1e-15);
        double negTwoLogL = n * Math.Log(sigmaSq);

        double aic = negTwoLogL + 2.0 * parameterCount;
        double bic = negTwoLogL + parameterCount * Math.Log(n);

        return new ModelScore(name, parameterCount, rss, aic, bic);
    }

    public static ModelScore SelectBestByBic(IEnumerable<ModelScore> candidates)
    {
        ModelScore best = default;
        bool hasBest = false;

        foreach (ModelScore candidate in candidates)
        {
            if (!hasBest || candidate.Bic < best.Bic)
            {
                best = candidate;
                hasBest = true;
            }
        }

        if (!hasBest)
            throw new ArgumentException("Candidate list cannot be empty.", nameof(candidates));

        return best;
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})
