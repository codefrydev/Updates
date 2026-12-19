---
title: "Quantum annealing"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Combinatorial optimization metaheuristic using quantum fluctuations and adiabatic evolution to find low-energy ground states."
tags: ["Algorithms", "Optimization"]
keywords: ["Quantum annealing", "Algorithms", "Optimization"]
cover:
    image: "algorithms/covers/quantum-annealing.png"
    alt: "Quantum annealing algorithm thumbnail"
---

**Quantum annealing (QA)** is a metaheuristic optimization process for finding the global minimum of a discrete objective function—typically formulated as an **Ising spin glass** or **Quadratic Unconstrained Binary Optimization (QUBO)** problem—by exploiting quantum fluctuations. It is widely applied to NP-hard combinatorial problems such as Max-Cut, graph coloring, SAT, and scheduling.

## Mathematical Formulation

{{< algo-sim algo="quantum-annealing" family="optimization" gif="../../algorithms/gifs/quantum-annealing.gif" alt="Step-by-step visualization of Quantum annealing" >}}

A target optimization problem over spins $s_i \in \{-1, +1\}$ is encoded in a diagonal problem Hamiltonian:

$$H_P = -\sum_{i < j} J_{ij} \sigma_i^z \sigma_j^z - \sum_i h_i \sigma_i^z.$$

Quantum annealing embeds $H_P$ into a time-dependent Hamiltonian with a non-commuting transverse-field driver $H_D = -\sum_i \sigma_i^x$:

$$H(t) = A(t)\, H_D + B(t)\, H_P, \qquad t \in [0, T].$$

At $t = 0$, $A(0) \gg B(0)$ so the system starts in the uniform ground state of $H_D$—an equal superposition of all $2^n$ candidate bitstrings. As $t \to T$, $A(t)$ decreases to $0$ while $B(t)$ grows, smoothly deforming the energy landscape toward $H_P$. By the adiabatic theorem, if the evolution is slow relative to the inverse square of the minimum spectral gap $\Delta_{\min}$, the system remains in the instantaneous ground state and yields the optimal solution upon measurement.

## Quantum Tunneling vs. Simulated Annealing

| Property | Simulated Annealing (SA) | Quantum Annealing (QA) |
| :--- | :--- | :--- |
| **Exploration mechanism** | Thermal fluctuations ($T$) | Quantum tunneling via transverse field ($\Gamma$) |
| **Barrier crossing rate** | $\propto \exp(-\Delta / k_B T)$ (depends on height $\Delta$) | $\propto \exp(-w \sqrt{\Delta} / \Gamma)$ (depends on height $\Delta$ and width $w$) |
| **Advantageous landscapes** | Smooth or broad basins | Tall, thin energy barriers ($w \ll \Delta$) |
| **Universality** | Classical Markov chain | Non-universal (cannot run Shor's algorithm) |

When an energy landscape features tall, narrow spikes separating local minima, thermal hopping in simulated annealing stalls exponentially in barrier height $\Delta$, whereas quantum tunneling can penetrate thin barriers of width $w$ much more efficiently.

## Trade-offs and Practical Hardware

- **Hardware annealers (e.g., D-Wave):** Implement QA physically using superconducting flux qubits with sparse coupling topologies (requiring minor-embedding overhead for dense QUBO graphs).
- **Simulated Quantum Annealing (SQA):** On classical hardware, QA is emulated via **Path-Integral Monte Carlo (PIMC)**, which maps an $n$-spin quantum system at temperature $T$ to $P$ coupled classical replicas (Trotter slices) with effective inter-replica coupling $J_\perp = -\frac{T}{2} \ln \tanh\!\bigl(\frac{\Gamma}{P T}\bigr)$.

## C# Implementation (Simulated Quantum Annealing)

Below is a Path-Integral Monte Carlo (SQA) solver in C# that minimizes an Ising spin-glass objective by coupling $P$ Trotter replicas and annealing the transverse field $\Gamma \to 0$:

```csharp
using System;

public static class SimulatedQuantumAnnealing
{
    public static (int[] bestSpins, double bestEnergy) SolveIsing(
        double[,] couplings,
        double[] fields,
        int trotterSlices = 8,
        int sweeps = 200,
        double temperature = 0.25,
        double initialGamma = 3.0,
        int seed = 42)
    {
        int n = fields.Length;
        var rng = new Random(seed);
        var replicas = new int[trotterSlices, n];

        for (int p = 0; p < trotterSlices; p++)
        {
            for (int i = 0; i < n; i++)
            {
                replicas[p, i] = rng.Next(2) == 0 ? -1 : 1;
            }
        }

        int[] bestSpins = new int[n];
        double bestEnergy = double.PositiveInfinity;

        for (int sweep = 0; sweep < sweeps; sweep++)
        {
            double progress = (double)sweep / Math.Max(1, sweeps - 1);
            double gamma = Math.Max(1e-4, initialGamma * (1.0 - progress));
            double jPerp = -0.5 * temperature * Math.Log(Math.Tanh(gamma / (trotterSlices * temperature)));
            double betaSlice = 1.0 / (trotterSlices * temperature);

            for (int p = 0; p < trotterSlices; p++)
            {
                int pPrev = (p - 1 + trotterSlices) % trotterSlices;
                int pNext = (p + 1) % trotterSlices;

                for (int i = 0; i < n; i++)
                {
                    double localField = fields[i];
                    for (int j = 0; j < n; j++)
                    {
                        if (j != i)
                        {
                            localField += couplings[i, j] * replicas[p, j];
                        }
                    }

                    // Classical energy change in slice p + inter-slice kinetic coupling
                    int s = replicas[p, i];
                    double dEClassical = 2.0 * s * localField;
                    double dEKinetic = 2.0 * s * jPerp * (replicas[pPrev, i] + replicas[pNext, i]);
                    double dETotal = betaSlice * dEClassical + dEKinetic / temperature;

                    if (dETotal <= 0.0 || rng.NextDouble() < Math.Exp(-dETotal))
                    {
                        replicas[p, i] = -s;
                    }
                }

                double energy = ComputeEnergy(replicas, p, couplings, fields);
                if (energy < bestEnergy)
                {
                    bestEnergy = energy;
                    for (int i = 0; i < n; i++)
                    {
                        bestSpins[i] = replicas[p, i];
                    }
                }
            }
        }

        return (bestSpins, bestEnergy);
    }

    private static double ComputeEnergy(int[,] replicas, int slice, double[,] J, double[] h)
    {
        int n = h.Length;
        double e = 0.0;
        for (int i = 0; i < n; i++)
        {
            e -= h[i] * replicas[slice, i];
            for (int j = i + 1; j < n; j++)
            {
                e -= J[i, j] * replicas[slice, i] * replicas[slice, j];
            }
        }
        return e;
    }

    public static void Main()
    {
        // Antiferromagnetic 4-spin frustrated ring + local bias
        double[,] J =
        {
            {  0, -1,  0, -1 },
            { -1,  0, -1,  0 },
            {  0, -1,  0, -1 },
            { -1,  0, -1,  0 }
        };
        double[] h = { 0.2, -0.1, 0.2, -0.1 };

        var (spins, energy) = SolveIsing(J, h);
        Console.WriteLine($"Best energy: {energy:F3}, Spins: [{string.Join(", ", spins)}]");
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})
