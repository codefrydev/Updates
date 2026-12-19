---
title: "Metaheuristic"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A metaheuristic is a high-level, problem-independent optimization strategy that balances exploration and exploitation to find near-optimal solutions."
tags: ["Algorithms", "Optimization"]
keywords: ["Metaheuristic", "Algorithms", "Optimization"]
cover:
    image: "algorithms/covers/metaheuristic.png"
    alt: "Metaheuristic algorithm thumbnail"
---

A **metaheuristic** is a high-level, problem-independent optimization framework designed to guide subordinate heuristics in finding high-quality solutions to complex optimization problems—especially NP-hard combinatorial problems or non-convex continuous landscapes where exhaustive search and exact solvers are computationally infeasible.

Coined by Fred Glover in 1986, the term reflects a procedure that sits *above* domain-specific heuristics, sampling a vast search space without guaranteeing a global optimum.

## Core Principles

{{< algo-sim algo="metaheuristic" family="optimization" gif="../../algorithms/gifs/metaheuristic.gif" alt="Step-by-step visualization of Metaheuristic" >}}

Every effective metaheuristic balances two competing forces:

- **Diversification (Exploration):** Probing unvisited regions of the search space to escape local optima.
- **Intensification (Exploitation):** Focusing search effort around promising candidate solutions to refine objective quality.

By the **No Free Lunch (NFL) theorems** (Wolpert & Macready, 1995), averaged across *all* possible optimization problems, no single metaheuristic outperforms any other. Practical performance depends on matching the search operators and neighborhood structure to the problem's landscape.

## Classification

### Single-Solution (Trajectory) Methods

Maintain and iteratively transform a single candidate solution $x \in \mathcal{S}$:

- **Simulated Annealing (SA):** Accepts worsening moves with probability controlled by a cooling temperature $T$:

$$P(\text{accept}) = \begin{cases} 1 & \text{if } \Delta f \le 0 \cr \exp\!\left(-\dfrac{\Delta f}{T}\right) & \text{if } \Delta f > 0 \end{cases}$$

- **Tabu Search:** Uses short- and long-term memory structures (tabu lists) to forbid revisiting recent moves.
- **Iterated Local Search (ILS) & Variable Neighborhood Search (VNS):** Alternate between local search and structured perturbations or neighborhood switches.

### Population-Based Methods

Maintain a collection of candidate solutions that exchange information:

- **Evolutionary Algorithms:** Genetic Algorithms (GA), Evolution Strategies (ES), and Differential Evolution (DE) apply selection, crossover, and mutation.
- **Swarm Intelligence:** Ant Colony Optimization (ACO) and Particle Swarm Optimization (PSO) coordinate decentralized agents using shared state or velocity updates.
- **Memetic Algorithms:** Hybridize population-based global search with local search refinement on individuals.

## Applications and Trade-offs

- **Strengths:** Requires minimal mathematical assumptions (no differentiability or convexity needed), scales to high-dimensional discrete/mixed-integer spaces (e.g., Traveling Salesperson, job-shop scheduling, vehicle routing, hyperparameter tuning), and parallelizes naturally.
- **Limitations:** Typically stochastic and approximate; offers no optimality certificate or tight approximation guarantee; requires tuning control parameters (e.g., cooling schedules, population sizes, mutation rates).

## C# Implementation (Generic Simulated Annealing)

The following reusable `SimulatedAnnealing<TSolution>` solver demonstrates a trajectory-based metaheuristic applied to minimizing a non-convex continuous function.

```csharp
using System;

namespace Algorithms.Optimization;

public static class SimulatedAnnealing
{
    /// <summary>
    /// Minimizes an objective function over an arbitrary solution representation.
    /// </summary>
    public static (TSolution BestSolution, double BestCost) Minimize<TSolution>(
        TSolution initialSolution,
        Func<TSolution, double> evaluate,
        Func<TSolution, Random, TSolution> neighbor,
        double initialTemperature = 100.0,
        double coolingRate = 0.995,
        int iterations = 5_000,
        int? seed = null)
    {
        ArgumentNullException.ThrowIfNull(evaluate);
        ArgumentNullException.ThrowIfNull(neighbor);

        var rng = seed.HasValue ? new Random(seed.Value) : Random.Shared;

        TSolution current = initialSolution;
        double currentCost = evaluate(current);

        TSolution best = current;
        double bestCost = currentCost;

        double temperature = initialTemperature;

        for (int i = 0; i < iterations; i++)
        {
            TSolution candidate = neighbor(current, rng);
            double candidateCost = evaluate(candidate);
            double delta = candidateCost - currentCost;

            if (delta <= 0 || rng.NextDouble() < Math.Exp(-delta / temperature))
            {
                current = candidate;
                currentCost = candidateCost;

                if (currentCost < bestCost)
                {
                    best = current;
                    bestCost = currentCost;
                }
            }

            temperature *= coolingRate;
            if (temperature < 1e-12)
                break;
        }

        return (best, bestCost);
    }

    public static void Main()
    {
        // Minimize Rastrigin-like 1D function: f(x) = x^2 - 10*cos(2*pi*x) + 10
        double Evaluate(double x) => x * x - 10.0 * Math.Cos(2.0 * Math.PI * x) + 10.0;
        double Neighbor(double x, Random rng) => x + (rng.NextDouble() * 2.0 - 1.0) * 0.5;

        var (bestX, bestVal) = Minimize(4.2, Evaluate, Neighbor, seed: 42);
        Console.WriteLine($"Best x = {bestX:F5}, f(x) = {bestVal:F5}");
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})
