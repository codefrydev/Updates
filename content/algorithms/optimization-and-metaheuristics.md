---
title: "Optimization and Metaheuristics"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Gradient-based optimization, linear and nonlinear programming, evolutionary computation, and state-space search."
tags: ["Algorithms", "Optimization", "AI"]
keywords: ["Gradient descent", "BFGS", "Simplex", "Genetic algorithm", "Simulated annealing"]
cover:
    image: "algorithms/covers/optimization-and-metaheuristics.png"
    alt: "Optimization and Metaheuristics algorithm thumbnail"
---

**Mathematical optimization** finds inputs minimizing or maximizing an objective function subject to constraints, guided by an **Optimality criterion**.

## Continuous & Gradient-Based Optimization

{{< algo-sim algo="optimization-and-metaheuristics" family="optimization" gif="../../algorithms/gifs/optimization-and-metaheuristics.gif" alt="Step-by-step visualization of Optimization and Metaheuristics" >}}

- **Gradient descent** / **Gradient method**: First-order iterative step along the negative gradient.
- **Nonlinear conjugate gradient method**: Improves convergence on quadratic-like landscapes without storing a Hessian.
- **Newton's method**: Second-order root-finding and optimization using the Hessian.
- **Quasi-Newton method** & **Broyden–Fletcher–Goldfarb–Shanno algorithm (BFGS)**: Approximate the inverse Hessian from gradient differences.
- **Levenberg–Marquardt algorithm**: Damped least-squares solver interpolating between Gauss–Newton and gradient descent.
- **Lagrange multiplier**: Handles equality constraints via stationary points of the Lagrangian.
- **Sequential quadratic programming (SQP)**: Solves constrained nonlinear problems via quadratic subproblems.

## Linear, Convex & Derivative-Free Methods

- **Simplex algorithm**: Traverses polytope vertices for linear programming.
- **Interior-point method**, **Karmarkar's algorithm**, and **Ellipsoid method**: Polynomial-time linear/convex optimization.
- **Cutting-plane method** & **Column generation**: Iteratively tighten relaxations or add variables in large-scale LPs/ILPs.
- **Golden-section search**: Derivative-free 1D unimodal optimization.
- **Nelder–Mead method** & **Pattern search**: Derivative-free direct search (often benchmarked on the **Rosenbrock function**).

## Metaheuristics, Swarm & Evolutionary Search

When exact derivatives or convexity are absent, **Heuristic** and **Metaheuristic** methods explore the search space:

- **Local search** & **Simulated annealing**: Perturb candidate solutions with probabilistic uphill acceptance.
- **Genetic algorithm**, **Genetic programming**, and **Holland's schema theorem**: Selection, crossover, and mutation over populations.
- **Differential evolution**: Vector-difference mutation for continuous spaces.
- **Swarm intelligence**: **Particle swarm optimization**, **Ant colony optimization algorithms**, and **Bees algorithm**.
- **Quantum annealing**: Exploits quantum tunneling to escape local minima.

## Combinatorial & State-Space Search

- **Branch and bound** & **Backtracking**: Prune infeasible or suboptimal subtrees.
- **Alpha–beta pruning**: Minimax optimization for two-player games.
- **State space search**, **Brute-force search**, and **British Museum algorithm**: Exhaustive or systematic state exploration.
- Classic benchmarks: **Eight queens puzzle**, **Optimal solutions for Rubik's Cube**, and **God's algorithm**.
