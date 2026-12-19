---
title: "Expectation–maximization algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Iterative maximum-likelihood estimation with latent variables: E-step, M-step, monotonicity, and a C# 1D Gaussian Mixture Model."
tags: ["Algorithms", "Numerical", "Machine Learning"]
keywords: ["Expectation-maximization", "EM algorithm", "Gaussian mixture model", "GMM", "C#"]
cover:
    image: "algorithms/covers/expectation-maximization-algorithm.png"
    alt: "Expectation–maximization algorithm algorithm thumbnail"
---

The **Expectation–Maximization (EM) algorithm** (Dempster, Laird, Rubin, 1977) finds maximum-likelihood (or MAP) parameter estimates $\boldsymbol{\theta}$ in statistical models with **unobserved latent variables** $\mathbf{Z}$.

## Two-Step Iteration

{{< algo-sim algo="expectation-maximization-algorithm" family="numerical" gif="../../algorithms/gifs/expectation-maximization-algorithm.gif" alt="Step-by-step visualization of Expectation–maximization algorithm" >}}

Starting from initial parameters $\boldsymbol{\theta}^{(0)}$, EM alternates until log-likelihood converges:

1. **E-step (Expectation)**: Compute the posterior distribution over latent variables $q(\mathbf{Z}) = p(\mathbf{Z} \mid \mathbf{X}, \boldsymbol{\theta}^{(t)})$ and form the expected complete-data log-likelihood:

$$
Q(\boldsymbol{\theta} \mid \boldsymbol{\theta}^{(t)}) = \mathbb{E}_{\mathbf{Z} \sim p(\mathbf{Z} \mid \mathbf{X}, \boldsymbol{\theta}^{(t)})} \big[ \ln p(\mathbf{X}, \mathbf{Z} \mid \boldsymbol{\theta}) \big]
$$

2. **M-step (Maximization)**: Update parameters to maximize $Q$:

$$
\boldsymbol{\theta}^{(t+1)} = \arg\max_{\boldsymbol{\theta}} Q(\boldsymbol{\theta} \mid \boldsymbol{\theta}^{(t)})
$$

Each iteration is guaranteed not to decrease the observed data log-likelihood $p(\mathbf{X} \mid \boldsymbol{\theta})$ and converges to a local optimum or saddle point.

## C# Implementation (1D 2-Component Gaussian Mixture Model)

```csharp
using System;

public static class GaussianMixtureEm1D
{
    public sealed record Model(double Pi1, double Mu1, double Sigma1, double Mu2, double Sigma2);

    public static Model Fit(double[] data, int iterations = 50)
    {
        double pi1 = 0.5, mu1 = data[0], mu2 = data[^1];
        double s1 = 1.0, s2 = 1.0;
        int n = data.Length;
        var resp = new double[n];

        static double GaussianPdf(double x, double mu, double sigma)
        {
            double z = (x - mu) / sigma;
            return Math.Exp(-0.5 * z * z) / (sigma * Math.Sqrt(2.0 * Math.PI));
        }

        for (int iter = 0; iter < iterations; iter++)
        {
            // E-step: responsibilities for component 1
            for (int i = 0; i < n; i++)
            {
                double w1 = pi1 * GaussianPdf(data[i], mu1, s1);
                double w2 = (1.0 - pi1) * GaussianPdf(data[i], mu2, s2);
                resp[i] = w1 / (w1 + w2 + 1e-15);
            }

            // M-step: update weights, means, and standard deviations
            double n1 = 0, n2 = 0, sum1 = 0, sum2 = 0;
            for (int i = 0; i < n; i++)
            {
                double r1 = resp[i], r2 = 1.0 - r1;
                n1 += r1; n2 += r2;
                sum1 += r1 * data[i];
                sum2 += r2 * data[i];
            }

            mu1 = sum1 / n1;
            mu2 = sum2 / n2;
            pi1 = n1 / n;

            double var1 = 0, var2 = 0;
            for (int i = 0; i < n; i++)
            {
                double r1 = resp[i], r2 = 1.0 - r1;
                var1 += r1 * (data[i] - mu1) * (data[i] - mu1);
                var2 += r2 * (data[i] - mu2) * (data[i] - mu2);
            }

            s1 = Math.Sqrt(Math.Max(var1 / n1, 1e-6));
            s2 = Math.Sqrt(Math.Max(var2 / n2, 1e-6));
        }

        return new Model(pi1, mu1, s1, mu2, s2);
    }
}
```

## Related Guide

- [Numerical & Inference Algorithms]({{< relref "numerical-signal-and-vision" >}})
