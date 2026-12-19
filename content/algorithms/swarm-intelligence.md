---
title: "Swarm intelligence"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Swarm intelligence is the emergent collective behavior of decentralized, self-organized agents interacting locally, powering metaheuristics like PSO and ACO."
tags: ["Algorithms", "Optimization"]
keywords: ["Swarm intelligence", "Algorithms", "Optimization"]
cover:
    image: "algorithms/covers/swarm-intelligence.png"
    alt: "Swarm intelligence algorithm thumbnail"
---

**Swarm intelligence (SI)** is the emergent collective behavior of decentralized, self-organized systems—natural or artificial—composed of simple agents interacting locally with one another and their environment. Although no central controller dictates global behavior, local feedback loops (positive reinforcement, negative feedback, and stochastic exploration) produce robust global problem-solving.

## Core Models and Metaheuristics

{{< algo-sim algo="swarm-intelligence" family="optimization" gif="../../algorithms/gifs/swarm-intelligence.gif" alt="Step-by-step visualization of Swarm intelligence" >}}

### Boids (Reynolds, 1987)
A foundational simulation of flocking behavior where each agent steers according to three local rules within a neighborhood radius:
1. **Separation:** Avoid crowding nearby neighbors.
2. **Alignment:** Match the average heading of nearby neighbors.
3. **Cohesion:** Steer toward the average position (center of mass) of nearby neighbors.

### Particle Swarm Optimization (PSO)
Developed by Kennedy, Eberhart, and Shi (1995) for continuous $d$-dimensional optimization. Each particle $i$ maintains a position $\mathbf{x}_i$, velocity $\mathbf{v}_i$, and personal best $\mathbf{p}_i$, while tracking the swarm's global best $\mathbf{g}$. At each iteration:

$$\mathbf{v}_i^{(t+1)} = w\,\mathbf{v}_i^{(t)} + c_1 r_1 \left(\mathbf{p}_i - \mathbf{x}_i^{(t)}\right) + c_2 r_2 \left(\mathbf{g} - \mathbf{x}_i^{(t)}\right)$$
$$\mathbf{x}_i^{(t+1)} = \mathbf{x}_i^{(t)} + \mathbf{v}_i^{(t+1)}$$

where $w$ is the inertia weight, $c_1, c_2$ are cognitive and social acceleration coefficients, and $r_1, r_2 \sim U(0, 1)$.

### Ant Colony Optimization (ACO)
Introduced by Dorigo (1992) for discrete combinatorial problems such as the Traveling Salesperson Problem (TSP) and network routing. Artificial ants construct paths probabilistically based on pheromone trails $\tau_{ij}$ and heuristic desirability $\eta_{ij}$:

$$p_{ij} = \frac{\tau_{ij}^{\alpha}\,\eta_{ij}^{\beta}}{\sum_{k \in \mathcal{N}_i} \tau_{ik}^{\alpha}\,\eta_{ik}^{\beta}}$$

Pheromones evaporate over time ($\tau_{ij} \leftarrow (1 - \rho)\tau_{ij}$) and are reinforced proportionally to solution quality, balancing exploration and exploitation.

## Properties and Trade-offs

- **Strengths:** Derivative-free (works on non-differentiable, noisy, or multimodal objectives), inherently parallelizable, fault-tolerant to individual agent failure, and resilient to local optima.
- **Limitations:** No formal guarantee of finding the global optimum in finite time; sensitive to hyperparameter tuning ($w, c_1, c_2, \rho$); premature convergence can occur if diversity collapses too early.

## Applications

- **Continuous & Combinatorial Optimization:** Hyperparameter tuning, vehicle routing, job-shop scheduling, and antenna/circuit design.
- **Robotics & Autonomous Systems:** Multi-robot search and rescue, warehouse fleet coordination, and drone formation control.
- **Networking:** Ant-based adaptive routing in dynamic wireless sensor networks.
- **Graphics & Simulation:** Crowd, flock, and school-of-fish animation.

## C# Implementation

The following C# implementation demonstrates **Particle Swarm Optimization (PSO)** minimizing the $d$-dimensional Rastrigin function—a classic non-convex benchmark with many local minima and a global minimum of $0$ at $\mathbf{x} = \mathbf{0}$.

```csharp
using System;

public static class ParticleSwarmOptimizer
{
    public static (double[] BestPosition, double BestFitness) Minimize(
        Func<double[], double> objective,
        int dimensions,
        double lowerBound,
        double upperBound,
        int swarmSize = 40,
        int iterations = 300,
        int seed = 42)
    {
        var rng = new Random(seed);
        const double w = 0.729;   // Inertia weight
        const double c1 = 1.49445; // Cognitive coefficient
        const double c2 = 1.49445; // Social coefficient

        var positions = new double[swarmSize][];
        var velocities = new double[swarmSize][];
        var personalBestPos = new double[swarmSize][];
        var personalBestVal = new double[swarmSize];

        var globalBestPos = new double[dimensions];
        double globalBestVal = double.PositiveInfinity;

        double span = upperBound - lowerBound;

        for (int i = 0; i < swarmSize; i++)
        {
            positions[i] = new double[dimensions];
            velocities[i] = new double[dimensions];
            personalBestPos[i] = new double[dimensions];

            for (int d = 0; d < dimensions; d++)
            {
                positions[i][d] = lowerBound + rng.NextDouble() * span;
                velocities[i][d] = (rng.NextDouble() * 2.0 - 1.0) * span * 0.1;
                personalBestPos[i][d] = positions[i][d];
            }

            double val = objective(positions[i]);
            personalBestVal[i] = val;

            if (val < globalBestVal)
            {
                globalBestVal = val;
                Array.Copy(positions[i], globalBestPos, dimensions);
            }
        }

        for (int iter = 0; iter < iterations; iter++)
        {
            for (int i = 0; i < swarmSize; i++)
            {
                for (int d = 0; d < dimensions; d++)
                {
                    double r1 = rng.NextDouble();
                    double r2 = rng.NextDouble();

                    velocities[i][d] =
                        w * velocities[i][d] +
                        c1 * r1 * (personalBestPos[i][d] - positions[i][d]) +
                        c2 * r2 * (globalBestPos[d] - positions[i][d]);

                    positions[i][d] = Math.Clamp(
                        positions[i][d] + velocities[i][d],
                        lowerBound,
                        upperBound);
                }

                double val = objective(positions[i]);
                if (val < personalBestVal[i])
                {
                    personalBestVal[i] = val;
                    Array.Copy(positions[i], personalBestPos[i], dimensions);

                    if (val < globalBestVal)
                    {
                        globalBestVal = val;
                        Array.Copy(positions[i], globalBestPos, dimensions);
                    }
                }
            }
        }

        return (globalBestPos, globalBestVal);
    }

    private static double Rastrigin(double[] x)
    {
        double sum = 10.0 * x.Length;
        foreach (double xi in x)
        {
            sum += xi * xi - 10.0 * Math.Cos(2.0 * Math.PI * xi);
        }
        return sum;
    }

    public static void Main()
    {
        var (pos, fitness) = Minimize(Rastrigin, dimensions: 5, lowerBound: -5.12, upperBound: 5.12);
        Console.WriteLine($"Best fitness: {fitness:E4}");
        Console.WriteLine($"Best position: [{string.Join(", ", Array.ConvertAll(pos, v => v.ToString("F4")))}]");
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})
