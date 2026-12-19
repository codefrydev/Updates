---
title: "Differential evolution"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A population-based, gradient-free metaheuristic for global optimization over continuous multidimensional search spaces using vector differences."
tags: ["Algorithms", "Optimization"]
keywords: ["Differential evolution", "Algorithms", "Optimization"]
cover:
    image: "algorithms/covers/differential-evolution.png"
    alt: "Differential evolution algorithm thumbnail"
---

**Differential evolution (DE)** is a population-based, gradient-free metaheuristic for minimizing a real-valued objective function $f : \mathbb{R}^n \to \mathbb{R}$ over a continuous search space. Because it requires no derivatives, DE handles non-differentiable, noisy, discontinuous, and multimodal landscapes by treating $f$ as a black box.

## How DE/rand/1/bin Works

{{< algo-sim algo="differential-evolution" family="optimization" gif="../../algorithms/gifs/differential-evolution.gif" alt="Step-by-step visualization of Differential evolution" >}}

DE maintains a population of $NP \ge 4$ candidate vectors $\mathbf{x} \in \mathbb{R}^n$ and evolves them over generations using three hyperparameters:
- **Population size** $NP \ge 4$ (commonly $5n$ to $10n$).
- **Differential weight** $F \in (0, 2]$ (typically $0.5\text{--}0.9$), scaling the step size of vector differences.
- **Crossover probability** $CR \in [0, 1]$ (typically $0.7\text{--}0.9$), controlling how many coordinates are inherited from the mutant vector.

In each generation, for every target agent $\mathbf{x}$ in the population:

1. **Mutation**: Select three distinct agents $\mathbf{a}, \mathbf{b}, \mathbf{c}$ uniformly at random from the population, all distinct from $\mathbf{x}$, and form the donor vector $\mathbf{v} = \mathbf{a} + F \cdot (\mathbf{b} - \mathbf{c})$.
2. **Binomial Crossover**: Pick a guaranteed dimension $R \in \{0, \dots, n - 1\}$ at random (ensuring at least one coordinate changes), and construct the trial vector $\mathbf{y} = (y_0, \dots, y_{n-1})$:

$$y_i = \begin{cases} a_i + F \cdot (b_i - c_i) & \text{if } r_i < CR \text{ or } i = R \cr x_i & \text{otherwise} \end{cases}$$

where $r_i \sim U(0, 1)$.

3. **Greedy Selection**: Evaluate $f(\mathbf{y})$. If $f(\mathbf{y}) \le f(\mathbf{x})$, replace $\mathbf{x}$ with $\mathbf{y}$; otherwise keep $\mathbf{x}$.

## Constraint Handling, Complexity, and Trade-offs

- **Box & General Constraints**: Box bounds $[l_i, u_i]$ are enforced by clamping or reflecting out-of-bounds coordinates. General nonlinear constraints are commonly handled via an $L_1$ or $L_2$ penalty term $\tilde{f}(\mathbf{x}) = f(\mathbf{x}) + \rho \cdot CV(\mathbf{x})$.
- **Complexity**: $O(G \cdot NP \cdot n)$ vector operations across $G$ generations, plus $G \cdot NP$ objective evaluations.
- **Trade-offs**: DE naturally adapts its step scale to the population spread (contour-following without a covariance matrix) and is trivial to parallelize across agents. However, it does not guarantee global optimality and requires more function evaluations than gradient-based methods (e.g., L-BFGS) on smooth convex problems.

## C# Implementation

```csharp
using System;

public static class DifferentialEvolution
{
    public static (double[] BestVector, double BestFitness) Minimize(
        Func<double[], double> objective,
        double[] lowerBounds,
        double[] upperBounds,
        int populationSize = 40,
        int maxGenerations = 500,
        double differentialWeight = 0.8,
        double crossoverProb = 0.9,
        int seed = 42)
    {
        int dim = lowerBounds.Length;
        if (populationSize < 4)
            throw new ArgumentOutOfRangeException(nameof(populationSize), "Population size must be at least 4.");

        var rng = new Random(seed);
        var population = new double[populationSize][];
        var fitness = new double[populationSize];

        for (int i = 0; i < populationSize; i++)
        {
            population[i] = new double[dim];
            for (int d = 0; d < dim; d++)
            {
                population[i][d] = lowerBounds[d] + rng.NextDouble() * (upperBounds[d] - lowerBounds[d]);
            }
            fitness[i] = objective(population[i]);
        }

        double[] trial = new double[dim];

        for (int gen = 0; gen < maxGenerations; gen++)
        {
            for (int i = 0; i < populationSize; i++)
            {
                int a = PickDistinct(rng, populationSize, i);
                int b = PickDistinct(rng, populationSize, i, a);
                int c = PickDistinct(rng, populationSize, i, a, b);

                int guaranteedDim = rng.Next(dim);

                for (int d = 0; d < dim; d++)
                {
                    if (rng.NextDouble() < crossoverProb || d == guaranteedDim)
                    {
                        double mutated = population[a][d] + differentialWeight * (population[b][d] - population[c][d]);
                        trial[d] = Math.Clamp(mutated, lowerBounds[d], upperBounds[d]);
                    }
                    else
                    {
                        trial[d] = population[i][d];
                    }
                }

                double trialFitness = objective(trial);
                if (trialFitness <= fitness[i])
                {
                    Array.Copy(trial, population[i], dim);
                    fitness[i] = trialFitness;
                }
            }
        }

        int bestIdx = 0;
        for (int i = 1; i < populationSize; i++)
        {
            if (fitness[i] < fitness[bestIdx]) bestIdx = i;
        }

        return ((double[])population[bestIdx].Clone(), fitness[bestIdx]);
    }

    private static int PickDistinct(Random rng, int max, int ex1, int ex2 = -1, int ex3 = -1)
    {
        int pick;
        do
        {
            pick = rng.Next(max);
        } while (pick == ex1 || pick == ex2 || pick == ex3);
        return pick;
    }

    public static void Main()
    {
        // Minimize the 3D Rastrigin function (global minimum 0 at [0, 0, 0])
        static double Rastrigin(double[] x)
        {
            double sum = 10.0 * x.Length;
            foreach (double xi in x)
                sum += xi * xi - 10.0 * Math.Cos(2.0 * Math.PI * xi);
            return sum;
        }

        double[] lower = { -5.12, -5.12, -5.12 };
        double[] upper = { 5.12, 5.12, 5.12 };

        var (best, value) = Minimize(Rastrigin, lower, upper);
        Console.WriteLine($"Best fitness: {value:E3} at [{string.Join(", ", Array.ConvertAll(best, v => v.ToString("F5")))}]");
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})
