---
title: "Quantum algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Algorithms executed on quantum computation models that exploit superposition, interference, and entanglement to achieve speedups over classical computation."
tags: ["Algorithms", "Foundations"]
keywords: ["Quantum algorithm", "Algorithms", "Foundations"]
cover:
    image: "algorithms/covers/quantum-algorithm.png"
    alt: "Quantum algorithm algorithm thumbnail"
---

A **quantum algorithm** is a step-by-step computational procedure designed to run on a realistic model of quantum computation, most commonly the **quantum circuit model**. While any classical algorithm can be simulated on a quantum computer, quantum algorithms specifically leverage **superposition**, **quantum interference**, and **entanglement** to solve certain problems faster than known classical algorithms.

Quantum computers do not change *computability*—undecidable problems remain undecidable—but they alter *complexity* by enabling bounded-error quantum polynomial time (**BQP**) solutions for problems believed to be outside classical **P** or **BPP**.

## Core Algorithmic Paradigms

{{< algo-sim algo="quantum-algorithm" family="numerical" gif="../../algorithms/gifs/quantum-algorithm.gif" alt="Step-by-step visualization of Quantum algorithm" >}}

### 1. Quantum Fourier Transform (QFT) and Phase Estimation

The quantum Fourier transform maps computational basis states $\lvert x \rangle$ into frequency-domain superpositions using $O(n^2)$ gates on $n$ qubits (compared to $O(n 2^n)$ for a classical FFT over $2^n$ amplitudes):

$$\text{QFT}\lvert x \rangle = \frac{1}{\sqrt{N}} \sum_{k=0}^{N-1} e^{2\pi i x k / N} \lvert k \rangle, \qquad N = 2^n.$$

Key algorithms built on QFT and phase kick-back include:

- **Deutsch–Jozsa & Bernstein–Vazirani:** Establish oracle separations by extracting global function properties in a single query.
- **Simon's algorithm:** Finds a hidden XOR period $s$ in $O(n)$ queries, giving an exponential speedup over classical probabilistic algorithms.
- **Shor's algorithm:** Reduces integer factorization and discrete logarithms to period finding via Quantum Phase Estimation (QPE), running in $O\bigl((\log N)^3\bigr)$ time versus sub-exponential time for the classical general number field sieve.

### 2. Amplitude Amplification (Grover's Search)

Given an unstructured search space of size $N$ with $k$ marked solutions, **Grover's algorithm** repeatedly applies an oracle phase flip followed by reflection about the uniform superposition. Each iteration rotates the state vector toward the marked subspace, finding a solution with high probability in $O(\sqrt{N/k})$ queries—a provable quadratic speedup over the $\Omega(N)$ classical lower bound.

### 3. Quantum Walks and Variational Hybrid Methods

- **Quantum walks:** Quantum analogues of Markov chains that spread quadratically faster across graphs, enabling polynomial and exponential speedups in element distinctness and spatial search.
- **Variational Quantum Eigensolver (VQE) & QAOA:** Hybrid classical–quantum loops suited to noisy intermediate-scale quantum (NISQ) devices, where a parameterized quantum circuit prepares trial states and a classical optimizer minimizes an energy or cost expectation $\langle \psi(\theta) \lvert H \rvert \psi(\theta) \rangle$.

## Complexity Comparison

| Problem | Classical Best Known | Quantum Algorithm | Speedup |
| :--- | :--- | :--- | :--- |
| **Integer factorization** | Sub-exponential (GNFS) | Shor's algorithm: $O\bigl((\log N)^3\bigr)$ | Super-polynomial |
| **Unstructured search** | $\Theta(N)$ queries | Grover's algorithm: $O(\sqrt{N})$ queries | Quadratic |
| **Period finding (Simon)** | $\Omega(2^{n/2})$ queries | Simon's algorithm: $O(n)$ queries | Exponential |
| **Quantum simulation** | Exponential in system size | Hamiltonian simulation: $\text{poly}(n, t)$ | Exponential |

## C# Statevector Simulation (Grover's Algorithm)

On a classical machine, small quantum circuits can be simulated directly by evolving a $2^n$-element complex statevector. Below is a complete C# simulation of Grover's search on $n = 3$ qubits ($N = 8$ states) searching for a marked target state:

```csharp
using System;
using System.Numerics;

public static class GroverSimulator
{
    public static int RunGrover(int numQubits, int targetState)
    {
        int n = 1 << numQubits;
        var state = new Complex[n];
        double initAmp = 1.0 / Math.Sqrt(n);
        for (int i = 0; i < n; i++)
        {
            state[i] = new Complex(initAmp, 0.0);
        }

        int iterations = (int)Math.Floor(Math.PI / 4.0 * Math.Sqrt(n));
        for (int step = 0; step < iterations; step++)
        {
            // Oracle: flip phase of the marked state
            state[targetState] = -state[targetState];

            // Diffusion operator: reflect amplitudes about their mean
            Complex mean = Complex.Zero;
            for (int i = 0; i < n; i++)
            {
                mean += state[i];
            }
            mean /= n;

            for (int i = 0; i < n; i++)
            {
                state[i] = 2.0 * mean - state[i];
            }
        }

        // Measure the most probable computational basis state
        int bestState = 0;
        double bestProb = -1.0;
        for (int i = 0; i < n; i++)
        {
            double prob = state[i].Magnitude * state[i].Magnitude;
            if (prob > bestProb)
            {
                bestProb = prob;
                bestState = i;
            }
        }

        Console.WriteLine($"Target: {targetState}, Measured: {bestState}, Probability: {bestProb:P2}");
        return bestState;
    }

    public static void Main()
    {
        RunGrover(numQubits: 3, targetState: 5); // ~94.53% probability on state 5
    }
}
```

## Related Guide

- [Foundations Algorithms]({{< relref "paradigms-and-foundations" >}})
