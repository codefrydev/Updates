---
title: "Jackknife resampling"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Jackknife resampling is a deterministic leave-one-out cross-validation technique for estimating the bias and variance of a statistical estimator."
tags: ["Algorithms", "Data Structures"]
keywords: ["Jackknife resampling", "Algorithms", "Data Structures"]
cover:
    image: "algorithms/covers/jackknife-resampling.png"
    alt: "Jackknife resampling algorithm thumbnail"
---

**Jackknife resampling** (introduced by Maurice Quenouille in 1949 and named by John Tukey in 1958) is a deterministic resampling technique used to estimate the **bias** and **variance** of a statistical estimator without making parametric distributional assumptions.

Given a sample $x_1, \dots, x_n$ and an estimator $\hat{\theta} = f_n(x_1, \dots, x_n)$, the jackknife systematically omits each observation one at a time, recomputes the estimator on the remaining $n - 1$ points, and aggregates the results.

## Mathematical Formulation

{{< algo-sim algo="jackknife-resampling" family="numerical" gif="../../algorithms/gifs/jackknife-resampling.gif" alt="Step-by-step visualization of Jackknife resampling" >}}

For each $i \in \{1, \dots, n\}$, define the $i$-th **jackknife replicate** by leaving out $x_i$:

$$\hat{\theta}_{(i)} = f_{n-1}(x_1, \dots, x_{i-1}, x_{i+1}, \dots, x_n)$$

Let $\hat{\theta}_{\text{jack}}$ be the mean of the $n$ replicates:

$$\hat{\theta}_{\text{jack}} = \frac{1}{n} \sum_{i=1}^{n} \hat{\theta}_{(i)}$$

From these replicates, the jackknife provides:

- **Bias estimate**:
  $$\widehat{\text{bias}}_{\text{jack}}(\hat{\theta}) = (n - 1)\left(\hat{\theta}_{\text{jack}} - \hat{\theta}\right)$$
- **Bias-corrected estimator** (eliminates $O(n^{-1})$ bias):
  $$\hat{\theta}_{\text{jack}}^* = \hat{\theta} - \widehat{\text{bias}}_{\text{jack}}(\hat{\theta}) = n\hat{\theta} - (n - 1)\hat{\theta}_{\text{jack}}$$
- **Variance estimate**:
  $$\widehat{\text{Var}}_{\text{jack}}(\hat{\theta}) = \frac{n - 1}{n} \sum_{i=1}^{n} \left(\hat{\theta}_{(i)} - \hat{\theta}_{\text{jack}}\right)^2$$

## Properties and Trade-Offs

- **Complexity**: Requires $n$ evaluations of the estimator on subsamples of size $n - 1$, giving $O(n \cdot T(n - 1))$ time where $T(m)$ is the cost of evaluating $f_m$.
- **Deterministic**: Unlike the bootstrap, the jackknife produces identical results on every run with no Monte Carlo variance.
- **Limitation**: The jackknife is a linear approximation of the bootstrap. It works well for smooth statistics (means, ratios, regression coefficients) but can fail for non-smooth statistics such as the sample median or quantiles.

## C# Implementation

```csharp
using System;

public readonly record struct JackknifeResult(
    double Estimate,
    double JackknifeMean,
    double BiasEstimate,
    double BiasCorrectedEstimate,
    double VarianceEstimate,
    double StandardError);

public static class JackknifeResampler
{
    public static JackknifeResult Analyze(double[] data, Func<double[], double> estimator)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        if (estimator is null) throw new ArgumentNullException(nameof(estimator));
        if (data.Length < 2) throw new ArgumentException("At least 2 observations are required.", nameof(data));

        int n = data.Length;
        double fullEstimate = estimator(data);

        var replicates = new double[n];
        var subsample = new double[n - 1];
        double replicateSum = 0.0;

        for (int i = 0; i < n; i++)
        {
            int idx = 0;
            for (int j = 0; j < n; j++)
            {
                if (j != i) subsample[idx++] = data[j];
            }

            replicates[i] = estimator(subsample);
            replicateSum += replicates[i];
        }

        double jackMean = replicateSum / n;
        double bias = (n - 1) * (jackMean - fullEstimate);
        double biasCorrected = fullEstimate - bias;

        double sqDiffSum = 0.0;
        for (int i = 0; i < n; i++)
        {
            double diff = replicates[i] - jackMean;
            sqDiffSum += diff * diff;
        }

        double variance = ((double)(n - 1) / n) * sqDiffSum;
        double standardError = Math.Sqrt(variance);

        return new JackknifeResult(
            fullEstimate,
            jackMean,
            bias,
            biasCorrected,
            variance,
            standardError);
    }
}
```

## Related Guide

- [Data Structures Algorithms]({{< relref "searching-trees-and-data-structures" >}})
