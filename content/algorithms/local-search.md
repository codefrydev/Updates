---
title: "Local search"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A heuristic optimization paradigm that iteratively moves from a candidate solution to an improved neighbor until reaching a local optimum or stopping limit."
tags: ["Algorithms", "Optimization"]
keywords: ["Local search", "Hill climbing", "2-opt", "Neighborhood search", "Optimization"]
cover:
    image: "algorithms/covers/local-search.png"
    alt: "Local search algorithm thumbnail"
---

**Local search** is a heuristic optimization paradigm for computationally hard problems. Given a feasible search space $S$ and an objective function $f : S \to \mathbb{R}$, local search starts from an initial candidate solution $x_0 \in S$ and iteratively moves to a better solution within a problem-specific **neighborhood** $N(x) \subseteq S$.

## Formal Definition

{{< algo-sim algo="local-search" family="optimization" gif="../../algorithms/gifs/local-search.gif" alt="Step-by-step visualization of Local search" >}}

For a maximization problem, a solution $x^* \in S$ is a **global optimum** if $f(x^*) \ge f(u)$ for all $u \in S$. A solution $\hat{x} \in S$ is a **local optimum** with respect to neighborhood $N$ if:

$$f(\hat{x}) \ge f(u) \quad \forall u \in N(\hat{x})$$

Minimization problems are handled identically by reversing the inequality (or maximizing $-f$).

## Neighborhoods and Variants

The choice of neighborhood $N(x)$ and move-selection rule defines the algorithm:

- **Boolean satisfiability (SAT):** $N(x)$ consists of truth assignments differing from $x$ by a single variable flip.
- **Traveling Salesperson Problem (TSP):** **$k$-opt** neighborhoods replace $k$ edges of a tour with $k$ new edges (e.g., 2-opt reverses a sub-path).
- **Hill climbing / Steepest ascent:** Always picks the best neighbor in $N(x)$ (or the first improving neighbor) and stops when no neighbor improves $f(x)$.
- **Escaping local optima:** Metaheuristics extend basic local search using **random restarts**, **iterated local search** (perturbing local optima), **tabu search** (forbidding recently visited moves), or **simulated annealing** (probabilistically accepting worse moves).

## Properties and Trade-offs

| Property | Characteristics |
| :--- | :--- |
| Anytime behavior | Can be interrupted at any time after initialization and still return a valid solution |
| Optimality guarantee | None—may terminate at a suboptimal local optimum |
| Memory usage | Typically $O(1)$ or $O(\lvert S_{\text{sol}} \rvert)$, storing only the current solution |
| Best use case | Large NP-hard combinatorial problems (routing, scheduling, SAT, facility location) |

## C# Implementation

Below is a complete **2-opt local search** implementation for the Euclidean Traveling Salesperson Problem (TSP), iteratively reversing tour segments whenever doing so shortens the total tour length.

```csharp
using System;

public readonly record struct Point2D(double X, double Y)
{
    public double DistanceTo(Point2D other)
    {
        double dx = X - other.X;
        double dy = Y - other.Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }
}

public static class TspLocalSearch
{
    public static double TourLength(Point2D[] cities, int[] tour)
    {
        double total = 0;
        for (int i = 0; i < tour.Length; i++)
        {
            int next = (i + 1) % tour.Length;
            total += cities[tour[i]].DistanceTo(cities[tour[next]]);
        }
        return total;
    }

    public static int[] TwoOpt(Point2D[] cities, int[] initialTour)
    {
        int n = initialTour.Length;
        var tour = (int[])initialTour.Clone();
        bool improved = true;

        while (improved)
        {
            improved = false;
            for (int i = 0; i < n - 1; i++)
            {
                for (int k = i + 2; k < n; k++)
                {
                    if (i == 0 && k == n - 1) continue; // Adjacent edges share a vertex.

                    int a = tour[i];
                    int b = tour[i + 1];
                    int c = tour[k];
                    int d = tour[(k + 1) % n];

                    double currentEdges = cities[a].DistanceTo(cities[b]) + cities[c].DistanceTo(cities[d]);
                    double swappedEdges = cities[a].DistanceTo(cities[c]) + cities[b].DistanceTo(cities[d]);

                    if (swappedEdges + 1e-9 < currentEdges)
                    {
                        Array.Reverse(tour, i + 1, k - i);
                        improved = true;
                    }
                }
            }
        }

        return tour;
    }
}

public static class Program
{
    public static void Main()
    {
        Point2D[] cities =
        {
            new(0, 0), new(5, 5), new(0, 5), new(5, 0), new(2.5, 2.5)
        };
        int[] initialTour = { 0, 1, 2, 3, 4 };

        double before = TspLocalSearch.TourLength(cities, initialTour);
        int[] optimized = TspLocalSearch.TwoOpt(cities, initialTour);
        double after = TspLocalSearch.TourLength(cities, optimized);

        Console.WriteLine($"Initial length:   {before:F3} [{string.Join(" -> ", initialTour)}]");
        Console.WriteLine($"2-opt length:     {after:F3} [{string.Join(" -> ", optimized)}]");
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})
