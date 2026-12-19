---
title: "Particle swarm optimization"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Particle swarm optimization (PSO) is a derivative-free population metaheuristic that optimizes continuous functions using particle velocity and position updates."
tags: ["Algorithms", "Optimization"]
keywords: ["Particle swarm optimization", "Algorithms", "Optimization"]
cover:
    image: "algorithms/covers/particle-swarm-optimization.png"
    alt: "Particle swarm optimization algorithm thumbnail"
---

Particle swarm optimization (PSO) is a stochastic, derivative-free metaheuristic introduced by James Kennedy and Russell Eberhart in 1995. Inspired by the collective movement of bird flocks and fish schools, PSO maintains a swarm of candidate solutions (**particles**) moving through an $n$-dimensional search space $\mathbb{R}^n$ to minimize an objective function $f : \mathbb{R}^n \to \mathbb{R}$.

Because PSO uses only objective function evaluations and no gradients, it applies to non-differentiable, discontinuous, and multimodal problems—though like all metaheuristics, it offers no guarantee of finding the global optimum.

## Algorithm

{{< algo-sim algo="particle-swarm-optimization" family="optimization" gif="../../algorithms/gifs/particle-swarm-optimization.gif" alt="Step-by-step visualization of Particle swarm optimization" >}}

Let $S$ be the number of particles in the swarm. Each particle $i \in \{1, \dots, S\}$ has:
- A current position $\mathbf{x}_i \in \mathbb{R}^n$
- A velocity vector $\mathbf{v}_i \in \mathbb{R}^n$
- Its personal best position $\mathbf{p}_i$ found so far

In the global-best (`gbest`) topology, the swarm also tracks the global best position $\mathbf{g} = \arg\min_i f(\mathbf{p}_i)$.

At each iteration, for every particle $i$ and dimension $d \in \{1, \dots, n\}$, two independent uniform random numbers $r_p, r_g \sim U(0, 1)$ are drawn, and the velocity and position are updated as:

$$v_{i,d} \leftarrow w \, v_{i,d} + \varphi_p \, r_p \, (p_{i,d} - x_{i,d}) + \varphi_g \, r_g \, (g_d - x_{i,d})$$

$$\mathbf{x}_i \leftarrow \mathbf{x}_i + \mathbf{v}_i$$

where:
- $w$ is the **inertia weight** (typically $0.4 \text{ to } 0.9$), controlling momentum and the exploration–exploitation balance.
- $\varphi_p$ is the **cognitive coefficient**, pulling the particle toward its own personal best $\mathbf{p}_i$.
- $\varphi_g$ is the **social coefficient**, pulling the particle toward the swarm's best $\mathbf{g}$.

If $f(\mathbf{x}_i) < f(\mathbf{p}_i)$, then $\mathbf{p}_i \leftarrow \mathbf{x}_i$ (and $\mathbf{g} \leftarrow \mathbf{p}_i$ if $f(\mathbf{p}_i) < f(\mathbf{g})$).

## Complexity and Trade-offs

| Metric | Complexity |
| :--- | :--- |
| Time per iteration | $O(S \cdot n + S \cdot C_f)$, where $C_f$ is cost of evaluating $f$ |
| Space | $O(S \cdot n)$ |

- **Exploration vs. Exploitation**: Higher $w$ favors global exploration; lower $w$ (or linearly decaying $w$) favors local refinement. To prevent velocity explosion, $w < 1$ and $\varphi_p + \varphi_g$ are constrained (e.g., Clerc's constriction factor with $w \approx 0.7298$, $\varphi_p = \varphi_g \approx 1.49618$).
- **Topologies**: Global-best (`gbest`) converges quickly but can trap the swarm in a local minimum. Local-best (`lbest`) topologies such as a **ring** (each particle communicates only with its 2 neighbors) slow information spread and preserve diversity on multimodal landscapes.
- **Variants**: *Bare Bones PSO* replaces velocity with Gaussian sampling centered at $\frac{\mathbf{p}_i + \mathbf{g}}{2}$; *Discrete/Binary PSO* maps velocities through a sigmoid to bit-flip probabilities.

## C# Implementation

```csharp
using System;

public static class ParticleSwarmOptimizer
{
    public static (double[] BestPosition, double BestValue) Minimize(
        Func<double[], double> objective,
        double[] lowerBounds,
        double[] upperBounds,
        int swarmSize = 40,
        int maxIterations = 200,
        double inertia = 0.7298,
        double cognitive = 1.49618,
        double social = 1.49618,
        int seed = 42)
    {
        int dim = lowerBounds.Length;
        var rng = new Random(seed);

        var positions = new double[swarmSize][];
        var velocities = new double[swarmSize][];
        var pBestPos = new double[swarmSize][];
        var pBestVal = new double[swarmSize];

        var gBestPos = new double[dim];
        double gBestVal = double.PositiveInfinity;

        for (int i = 0; i < swarmSize; i++)
        {
            positions[i] = new double[dim];
            velocities[i] = new double[dim];
            pBestPos[i] = new double[dim];

            for (int d = 0; d < dim; d++)
            {
                double span = upperBounds[d] - lowerBounds[d];
                positions[i][d] = lowerBounds[d] + rng.NextDouble() * span;
                velocities[i][d] = (rng.NextDouble() * 2.0 - 1.0) * span * 0.1;
                pBestPos[i][d] = positions[i][d];
            }

            pBestVal[i] = objective(positions[i]);
            if (pBestVal[i] < gBestVal)
            {
                gBestVal = pBestVal[i];
                Array.Copy(positions[i], gBestPos, dim);
            }
        }

        for (int iter = 0; iter < maxIterations; iter++)
        {
            for (int i = 0; i < swarmSize; i++)
            {
                for (int d = 0; d < dim; d++)
                {
                    double rp = rng.NextDouble();
                    double rg = rng.NextDouble();

                    velocities[i][d] =
                        inertia * velocities[i][d] +
                        cognitive * rp * (pBestPos[i][d] - positions[i][d]) +
                        social * rg * (gBestPos[d] - positions[i][d]);

                    positions[i][d] = Math.Clamp(
                        positions[i][d] + velocities[i][d],
                        lowerBounds[d],
                        upperBounds[d]);
                }

                double val = objective(positions[i]);
                if (val < pBestVal[i])
                {
                    pBestVal[i] = val;
                    Array.Copy(positions[i], pBestPos[i], dim);

                    if (val < gBestVal)
                    {
                        gBestVal = val;
                        Array.Copy(positions[i], gBestPos, dim);
                    }
                }
            }
        }

        return (gBestPos, gBestVal);
    }

    public static void Main()
    {
        // Minimize the 2D Rosenbrock function: f(x, y) = (1 - x)^2 + 100(y - x^2)^2
        double Rosenbrock(double[] x) =>
            Math.Pow(1.0 - x[0], 2) + 100.0 * Math.Pow(x[1] - x[0] * x[0], 2);

        var (bestPos, bestVal) = Minimize(
            Rosenbrock,
            new[] { -5.0, -5.0 },
            new[] { 5.0, 5.0 });

        Console.WriteLine($"Best position: ({bestPos[0]:F5}, {bestPos[1]:F5}), f = {bestVal:E3}");
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})
