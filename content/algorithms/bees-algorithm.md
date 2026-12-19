---
title: "Bees algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "The Bees Algorithm is a population-based metaheuristic inspired by honey bee foraging that balances global exploration by scout bees with intensive local neighborhood search around elite sites."
tags: ["Algorithms", "Optimization"]
keywords: ["Bees algorithm", "Swarm Intelligence", "Metaheuristic", "Global Optimization"]
cover:
    image: "algorithms/covers/bees-algorithm.png"
    alt: "Bees algorithm algorithm thumbnail"
---

The **Bees Algorithm** (Pham et al., 2005) is a population-based metaheuristic inspired by the natural foraging behavior of honey bee colonies. It solves continuous and combinatorial optimization problems by combining **global exploration** (random scouting across the search space) with **local exploitation** (recruiting more foragers to search the neighborhoods of the highest-fitness solutions).

## How It Works

{{< algo-sim algo="bees-algorithm" family="optimization" gif="../../algorithms/gifs/bees-algorithm.gif" alt="Step-by-step visualization of Bees algorithm" >}}

Each candidate solution is modeled as a *flower patch* (food source) with an associated neighborhood radius $ngh$. The colony maintains $n_s$ scout bees and iterates through five phases each generation:

1. **Initialization**: Randomly place $n_s$ scout bees in the search domain and evaluate their fitness.
2. **Site selection & recruitment**: Rank the $n_s$ sites by fitness:
   - The top $n_e$ **elite sites** each recruit $n_{re}$ forager bees.
   - The next $n_b - n_e$ **best sites** each recruit $n_{rb} \le n_{re}$ forager bees.
   - The remaining $n_s - n_b$ sites are discarded and replaced by global random scouting.
3. **Local search (exploitation)**: For each selected site, scatter its recruited foragers uniformly within the patch radius $ngh$. If any forager achieves better fitness than the current scout, it replaces the scout.
4. **Neighborhood shrinking & site abandonment**:
   - If local search fails to improve a site, shrink its patch radius: $ngh \leftarrow \alpha \cdot ngh$ (e.g., $\alpha = 0.8$) to focus the search around the local optimum.
   - If a site fails to improve for `stlim` consecutive cycles (*stagnation limit*), abandon it and re-initialize the scout randomly elsewhere in the domain.
5. **Global search (exploration)**: Randomly re-initialize the $n_s - n_b$ non-selected scout positions to discover new regions of the search space.

The total number of function evaluations per iteration is:

$$N_{\text{eval}} = n_e \cdot n_{re} + (n_b - n_e) \cdot n_{rb} + (n_s - n_b)$$

## Complexity and Trade-offs

| Metric | Bound | Notes |
| --- | --- | --- |
| Time per generation | $O(N_{\text{eval}} \cdot (D + C_f))$ | $D$ is problem dimension; $C_f$ is fitness evaluation cost |
| Space complexity | $O(n_s \cdot D)$ | Stores only the $n_s$ active scout sites and their patch radii |

### Strengths and Limitations

- **Balanced exploration/exploitation**: Elite recruitment concentrates evaluations on promising basins while global scouts prevent premature convergence.
- **Derivative-free**: Requires only a fitness function and a neighborhood distance metric—applicable to non-differentiable, discontinuous, or multimodal landscapes.
- **Hyperparameter tuning**: Performance depends on tuning $n_s, n_b, n_e, n_{rb}, n_{re}$, initial $ngh$, shrink factor, and `stlim`.

## C# Implementation

The following C# implementation minimizes a continuous $D$-dimensional objective function (demonstrated on the 2D Rastrigin benchmark) using the standard Bees Algorithm with neighborhood shrinking and site abandonment.

```csharp
using System;
using System.Linq;

public sealed class BeesOptimizer
{
    private readonly Random _rng = new(42);

    public (double[] BestSolution, double BestFitness) Minimize(
        Func<double[], double> objective,
        double[] lowerBounds,
        double[] upperBounds,
        int iterations = 300,
        int numScouts = 20,
        int bestSites = 6,
        int eliteSites = 2,
        int eliteBees = 10,
        int otherBees = 5,
        double shrinkFactor = 0.85,
        int stagnationLimit = 10)
    {
        int dim = lowerBounds.Length;
        var sites = new double[numScouts][];
        var fitness = new double[numScouts];
        var patchRadius = new double[numScouts];
        var stagnation = new int[numScouts];

        double[] RandomPoint()
        {
            var x = new double[dim];
            for (int d = 0; d < dim; d++)
                x[d] = lowerBounds[d] + _rng.NextDouble() * (upperBounds[d] - lowerBounds[d]);
            return x;
        }

        double InitialRadius(int d) => 0.2 * (upperBounds[d] - lowerBounds[d]);

        for (int i = 0; i < numScouts; i++)
        {
            sites[i] = RandomPoint();
            fitness[i] = objective(sites[i]);
            patchRadius[i] = 1.0; // Normalized scale factor applied to per-dimension range
        }

        for (int iter = 0; iter < iterations; iter++)
        {
            // Sort site indices by ascending fitness (minimization)
            int[] order = Enumerable.Range(0, numScouts)
                .OrderBy(i => fitness[i])
                .ToArray();

            // Local search on elite and best sites
            for (int rank = 0; rank < bestSites; rank++)
            {
                int idx = order[rank];
                int numForagers = rank < eliteSites ? eliteBees : otherBees;
                bool improved = false;

                for (int f = 0; f < numForagers; f++)
                {
                    var candidate = new double[dim];
                    for (int d = 0; d < dim; d++)
                    {
                        double delta = (2.0 * _rng.NextDouble() - 1.0) * patchRadius[idx] * InitialRadius(d);
                        candidate[d] = Math.Clamp(sites[idx][d] + delta, lowerBounds[d], upperBounds[d]);
                    }

                    double candFit = objective(candidate);
                    if (candFit < fitness[idx])
                    {
                        sites[idx] = candidate;
                        fitness[idx] = candFit;
                        improved = true;
                    }
                }

                if (improved)
                {
                    stagnation[idx] = 0;
                }
                else
                {
                    stagnation[idx]++;
                    patchRadius[idx] *= shrinkFactor;

                    if (stagnation[idx] >= stagnationLimit)
                    {
                        sites[idx] = RandomPoint();
                        fitness[idx] = objective(sites[idx]);
                        patchRadius[idx] = 1.0;
                        stagnation[idx] = 0;
                    }
                }
            }

            // Global search on remaining scout sites
            for (int rank = bestSites; rank < numScouts; rank++)
            {
                int idx = order[rank];
                sites[idx] = RandomPoint();
                fitness[idx] = objective(sites[idx]);
                patchRadius[idx] = 1.0;
                stagnation[idx] = 0;
            }
        }

        int bestIdx = Enumerable.Range(0, numScouts).OrderBy(i => fitness[i]).First();
        return (sites[bestIdx], fitness[bestIdx]);
    }

    public static void Main()
    {
        // Minimize 2D Rastrigin function (global minimum 0 at (0, 0))
        double Rastrigin(double[] x)
        {
            double sum = 10.0 * x.Length;
            foreach (double xi in x)
                sum += xi * xi - 10.0 * Math.Cos(2.0 * Math.PI * xi);
            return sum;
        }

        var optimizer = new BeesOptimizer();
        var (best, fit) = optimizer.Minimize(
            Rastrigin,
            new[] { -5.12, -5.12 },
            new[] { 5.12, 5.12 });

        Console.WriteLine($"Best: ({best[0]:F5}, {best[1]:F5}), Fitness: {fit:F6}");
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})
