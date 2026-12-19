---
title: "Genetic algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Evolutionary metaheuristic using selection, crossover, and mutation over candidate populations, with a C# implementation."
tags: ["Algorithms", "Optimization", "AI"]
keywords: ["Genetic algorithm", "Evolutionary computation", "Crossover", "Mutation", "C#"]
cover:
    image: "algorithms/covers/genetic-algorithm.png"
    alt: "Genetic algorithm algorithm thumbnail"
---

A **genetic algorithm (GA)** is a population-based metaheuristic inspired by natural selection, used to find high-quality solutions to optimization and search problems where gradients are unavailable or the search space is non-convex.

## Core Loop

{{< algo-sim algo="genetic-algorithm" family="optimization" gif="../../algorithms/gifs/genetic-algorithm.gif" alt="Step-by-step visualization of Genetic algorithm" >}}

1. **Initialization**: Generate a random population of candidate chromosomes.
2. **Evaluation**: Score each individual with a fitness function $f(x)$.
3. **Selection**: Preferentially select fitter individuals (e.g., tournament selection or roulette-wheel selection), optionally keeping the top **elites** unchanged.
4. **Crossover**: Recombine pairs of parents to produce offspring.
5. **Mutation**: Apply small random perturbations to maintain genetic diversity and avoid premature convergence.
6. **Termination**: Stop after a fixed number of generations or fitness convergence.

## C# Implementation (Bit-String Optimizer)

```csharp
using System;
using System.Linq;

public static class GeneticAlgorithmSolver
{
    public static bool[] Maximize(
        int geneLength,
        Func<bool[], double> fitness,
        int populationSize = 60,
        int generations = 200,
        double crossoverRate = 0.8,
        double mutationRate = 0.02,
        int seed = 42)
    {
        var rng = new Random(seed);
        var pop = Enumerable.Range(0, populationSize)
            .Select(_ => Enumerable.Range(0, geneLength).Select(_ => rng.NextDouble() < 0.5).ToArray())
            .ToArray();

        bool[] TournamentSelect(double[] scores)
        {
            int a = rng.Next(populationSize);
            int b = rng.Next(populationSize);
            return scores[a] >= scores[b] ? pop[a] : pop[b];
        }

        for (int gen = 0; gen < generations; gen++)
        {
            double[] scores = pop.Select(fitness).ToArray();
            int bestIdx = Array.IndexOf(scores, scores.Max());

            var nextPop = new bool[populationSize][];
            nextPop[0] = (bool[])pop[bestIdx].Clone(); // Elitism

            for (int i = 1; i < populationSize; i++)
            {
                var p1 = TournamentSelect(scores);
                var p2 = TournamentSelect(scores);
                var child = new bool[geneLength];

                int cut = rng.NextDouble() < crossoverRate ? rng.Next(1, geneLength) : geneLength;
                for (int g = 0; g < geneLength; g++)
                {
                    bool bit = g < cut ? p1[g] : p2[g];
                    if (rng.NextDouble() < mutationRate) bit = !bit;
                    child[g] = bit;
                }

                nextPop[i] = child;
            }

            pop = nextPop;
        }

        return pop.OrderByDescending(fitness).First();
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})
