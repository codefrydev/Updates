---
title: "Gibbs sampling"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A Markov chain Monte Carlo (MCMC) algorithm for sampling from a multivariate probability distribution by iteratively sampling each variable from its full conditional distribution."
tags: ["Algorithms", "Numerical"]
keywords: ["Gibbs sampling", "Algorithms", "Numerical"]
cover:
    image: "algorithms/covers/gibbs-sampling.png"
    alt: "Gibbs sampling algorithm thumbnail"
---

**Gibbs sampling** (also known in statistical physics as the **heat bath algorithm** and introduced to statistics by Stuart and Donald Geman in 1984) is a **Markov chain Monte Carlo (MCMC)** algorithm for generating samples from a multivariate probability distribution $P(X_1, \dots, X_n)$ when direct joint sampling is intractable, but each variable's **full conditional distribution** $P(X_j \mid X_{-j})$ is known and easy to sample.

## How the Algorithm Works

{{< algo-sim algo="gibbs-sampling" family="numerical" gif="../../algorithms/gifs/gibbs-sampling.gif" alt="Step-by-step visualization of Gibbs sampling" >}}

Let $\mathbf{X} = (X_1, \dots, X_n)$ be a random vector, and let $X_{-j}$ denote all components except $X_j$. Starting from an initial state $\mathbf{x}^{(0)} = (x_1^{(0)}, \dots, x_n^{(0)})$, each iteration $t = 0, 1, \dots$ performs one full sweep across all $n$ coordinates:

1. Sample $x_1^{(t+1)} \sim P(X_1 \mid X_2 = x_2^{(t)}, \dots, X_n = x_n^{(t)})$.
2. Sample $x_2^{(t+1)} \sim P(X_2 \mid X_1 = x_1^{(t+1)}, X_3 = x_3^{(t)}, \dots, X_n = x_n^{(t)})$.
3. Continue for each $j = 1, \dots, n$:
   $$x_j^{(t+1)} \sim P\bigl(X_j \mid X_1 = x_1^{(t+1)}, \dots, X_{j-1} = x_{j-1}^{(t+1)}, X_{j+1} = x_{j+1}^{(t)}, \dots, X_n = x_n^{(t)}\bigr)$$

Because the full conditional is proportional to the joint density:

$$P(X_j = x_j \mid X_{-j} = x_{-j}) = \frac{P(x_1, \dots, x_n)}{P(x_{-j})} \propto P(x_1, \dots, x_n)$$

any factors of the joint distribution that do not depend on $x_j$ cancel into the normalization constant.

## Mathematical Properties

- **Special case of Metropolis–Hastings:** Each coordinate update in Gibbs sampling is a Metropolis–Hastings step whose proposal distribution is the exact full conditional, yielding an **acceptance probability of $1$** (zero rejections).
- **Stationary distribution:** Under mild irreducibility and aperiodicity conditions, the Markov chain $\{\mathbf{x}^{(t)}\}$ has the target joint distribution $P(\mathbf{X})$ as its unique stationary distribution.
- **Burn-in and autocorrelation:** Early samples depend on $\mathbf{x}^{(0)}$ and are discarded as **burn-in**. Consecutive samples are correlated; expectations are estimated by averaging post-burn-in samples (optionally thinned), and marginal distributions are obtained by simply projecting onto the variables of interest.

## Variants, Trade-offs, and Applications

- **Blocked Gibbs sampling:** Groups strongly correlated variables together and samples them jointly to reduce autocorrelation.
- **Collapsed Gibbs sampling:** Analytically integrates out (marginalizes) nuisance or conjugate parameters before sampling, dramatically improving mixing in models like Latent Dirichlet Allocation (LDA).
- **Limitations:** When variables are tightly correlated, axis-aligned single-variable updates move slowly along diagonal ridges (random-walk behavior). In non-conjugate models where full conditionals have no closed form, **Metropolis-within-Gibbs**, **slice sampling**, or **Hamiltonian Monte Carlo (HMC)** is used instead.
- **Applications:** Bayesian inference in hierarchical and graphical models, topic modeling (LDA), image denoising (Markov random fields), and statistical physics.

## C# Implementation

The following C# example uses Gibbs sampling to sample from a **bivariate normal distribution** $\mathcal{N}\left(\begin{pmatrix} \mu_1 \cr \mu_2 \end{pmatrix}, \begin{pmatrix} \sigma_1^2 & \rho \sigma_1 \sigma_2 \cr \rho \sigma_1 \sigma_2 & \sigma_2^2 \end{pmatrix}\right)$, whose full conditionals are univariate normals:

$$X_1 \mid X_2 = x_2 \sim \mathcal{N}\!\left(\mu_1 + \rho\frac{\sigma_1}{\sigma_2}(x_2 - \mu_2),\; (1 - \rho^2)\sigma_1^2\right)$$

```csharp
using System;

public static class GibbsSampler
{
    private static readonly Random Rng = new(123);

    // Box-Muller transform for standard normal N(0, 1)
    private static double SampleStandardNormal()
    {
        double u1 = 1.0 - Rng.NextDouble();
        double u2 = 1.0 - Rng.NextDouble();
        return Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Sin(2.0 * Math.PI * u2);
    }

    private static double SampleNormal(double mean, double stdDev) =>
        mean + stdDev * SampleStandardNormal();

    public static (double[] x1Samples, double[] x2Samples) SampleBivariateNormal(
        double mu1, double mu2, double sigma1, double sigma2, double rho,
        int numSamples, int burnIn)
    {
        int total = numSamples + burnIn;
        var x1Out = new double[numSamples];
        var x2Out = new double[numSamples];

        double x1 = 0.0;
        double x2 = 0.0;
        double condSd1 = sigma1 * Math.Sqrt(1.0 - rho * rho);
        double condSd2 = sigma2 * Math.Sqrt(1.0 - rho * rho);

        for (int t = 0; t < total; t++)
        {
            double condMean1 = mu1 + rho * (sigma1 / sigma2) * (x2 - mu2);
            x1 = SampleNormal(condMean1, condSd1);

            double condMean2 = mu2 + rho * (sigma2 / sigma1) * (x1 - mu1);
            x2 = SampleNormal(condMean2, condSd2);

            if (t >= burnIn)
            {
                int idx = t - burnIn;
                x1Out[idx] = x1;
                x2Out[idx] = x2;
            }
        }

        return (x1Out, x2Out);
    }

    public static void Main()
    {
        var (x1, x2) = SampleBivariateNormal(
            mu1: 2.0, mu2: -1.0, sigma1: 1.5, sigma2: 2.0, rho: 0.8,
            numSamples: 20_000, burnIn: 1_000);

        double mean1 = 0, mean2 = 0;
        for (int i = 0; i < x1.Length; i++)
        {
            mean1 += x1[i];
            mean2 += x2[i];
        }
        mean1 /= x1.Length;
        mean2 /= x2.Length;

        double cov = 0, var1 = 0, var2 = 0;
        for (int i = 0; i < x1.Length; i++)
        {
            double d1 = x1[i] - mean1;
            double d2 = x2[i] - mean2;
            var1 += d1 * d1;
            var2 += d2 * d2;
            cov += d1 * d2;
        }
        double estRho = cov / Math.Sqrt(var1 * var2);

        Console.WriteLine($"Estimated means: ({mean1:F3}, {mean2:F3}) [expected: (2.000, -1.000)]");
        Console.WriteLine($"Estimated correlation: {estRho:F3} [expected: 0.800]");
    }
}
```

## Related Guide

- [Numerical Algorithms]({{< relref "numerical-signal-and-vision" >}})
