---
title: "Genetic programming"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "An evolutionary computation paradigm that evolves a population of computer programs or mathematical expressions using selection, crossover, and mutation."
tags: ["Algorithms", "Optimization"]
keywords: ["Genetic programming", "Algorithms", "Optimization"]
cover:
    image: "algorithms/covers/genetic-programming.png"
    alt: "Genetic programming algorithm thumbnail"
---

**Genetic programming (GP)** is an evolutionary algorithm that searches a space of computer programs—most commonly represented as **syntax trees**—to solve a target task such as symbolic regression, control, or automated program synthesis. Unlike standard genetic algorithms, which evolve fixed-length bitstrings or parameter vectors, GP evolves variable-length hierarchical structures.

## Program Representation

{{< algo-sim algo="genetic-programming" family="optimization" gif="../../algorithms/gifs/genetic-programming.gif" alt="Step-by-step visualization of Genetic programming" >}}

In **tree-based GP** (popularized by John Koza):
- **Internal nodes** are drawn from a **function set** $\mathcal{F}$ (e.g., $\{+, -, \times, \div, \sin, \text{if}\}$), each with a fixed arity.
- **Leaf (terminal) nodes** are drawn from a **terminal set** $\mathcal{T}$ (e.g., input variables $\{x, y\}$ and random constants).

Other representations include **linear GP** (sequences of imperative instructions), **Cartesian GP** (directed acyclic graphs), and **grammatical evolution** (integer genomes mapped through a context-free grammar).

## Core Evolutionary Loop

1. **Initialization:** Generate an initial population of $P$ random trees, commonly using **ramped half-and-half** (mixing *Full* trees, where every branch reaches maximum depth $d_{\max}$, and *Grow* trees, where branches may terminate earlier, across depths $2 \dots d_{\max}$).
2. **Fitness Evaluation:** Execute each program $p_i$ on a suite of test cases and compute its fitness $f(p_i)$ (for symbolic regression, typically negative MSE or RMSE).
3. **Selection:** Choose parents probabilistically favoring higher fitness, most commonly via **tournament selection** (pick $k$ individuals at random and select the best among them). **Elitism** often copies the top individuals directly into the next generation.
4. **Genetic Operators:**
   - **Subtree Crossover:** Select a random node in each of two parent trees and swap the subtrees rooted at those nodes to produce offspring.
   - **Subtree Mutation:** Select a random node in a parent tree and replace its subtree with a newly generated random subtree.
   - **Point / Hoist Mutation:** Replace a single node with another of the same arity, or promote a subtree to the root to counter tree growth.
5. **Termination:** Repeat until a program achieves the target fitness or a maximum generation count $G$ is reached.

## Properties, Trade-offs, and Challenges

- **Bloat:** Programs tend to grow larger over generations without corresponding fitness gains, often accumulating **introns** (non-effective code). Mitigation strategies include depth/size limits, parsimony pressure (penalizing tree size in fitness), and hoist mutation.
- **Premature convergence:** A population may collapse onto a local optimum; maintaining diversity (e.g., via tournament sizing, niching, or multiple independent runs) is critical.
- **Strengths:** Requires no prior assumption about the functional form of a model (unlike linear or polynomial regression) and produces interpretable symbolic expressions.
- **Weaknesses:** Computationally expensive ($O(P \cdot G \cdot T \cdot S)$ where $T$ is test-case count and $S$ is average tree size) and stochastic.

## C# Implementation

The following C# program demonstrates tree-based genetic programming for **symbolic regression**, evolving an arithmetic expression tree to approximate $f(x) = x^2 + x + 1$.

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

public abstract class ExprNode
{
    public abstract double Evaluate(double x);
    public abstract ExprNode Clone();
    public abstract int Size { get; }
    public abstract string ToFormula();
}

public sealed class ConstNode : ExprNode
{
    public double Value { get; }
    public ConstNode(double value) => Value = value;
    public override double Evaluate(double x) => Value;
    public override ExprNode Clone() => new ConstNode(Value);
    public override int Size => 1;
    public override string ToFormula() => Value.ToString("F2");
}

public sealed class VarNode : ExprNode
{
    public override double Evaluate(double x) => x;
    public override ExprNode Clone() => new VarNode();
    public override int Size => 1;
    public override string ToFormula() => "x";
}

public sealed class BinaryNode : ExprNode
{
    public char Op { get; }
    public ExprNode Left { get; set; }
    public ExprNode Right { get; set; }

    public BinaryNode(char op, ExprNode left, ExprNode right)
    {
        Op = op;
        Left = left;
        Right = right;
    }

    public override double Evaluate(double x)
    {
        double l = Left.Evaluate(x);
        double r = Right.Evaluate(x);
        return Op switch
        {
            '+' => l + r,
            '-' => l - r,
            '*' => l * r,
            '/' => Math.Abs(r) < 1e-6 ? 1.0 : l / r, // Protected division
            _ => 0.0
        };
    }

    public override ExprNode Clone() => new BinaryNode(Op, Left.Clone(), Right.Clone());
    public override int Size => 1 + Left.Size + Right.Size;
    public override string ToFormula() => $"({Left.ToFormula()} {Op} {Right.ToFormula()})";
}

public static class GeneticProgrammer
{
    private static readonly char[] Ops = { '+', '-', '*', '/' };
    private static readonly Random Rng = new(42);

    public static ExprNode RandomTree(int maxDepth, bool full = false)
    {
        if (maxDepth <= 0 || (!full && Rng.NextDouble() < 0.35))
        {
            return Rng.NextDouble() < 0.5
                ? new VarNode()
                : new ConstNode(Math.Round(Rng.NextDouble() * 4 - 2, 1));
        }

        char op = Ops[Rng.Next(Ops.Length)];
        return new BinaryNode(op, RandomTree(maxDepth - 1, full), RandomTree(maxDepth - 1, full));
    }

    private static List<(ExprNode node, BinaryNode? parent, bool isLeft)> CollectNodes(
        ExprNode root, BinaryNode? parent = null, bool isLeft = false)
    {
        var list = new List<(ExprNode, BinaryNode?, bool)> { (root, parent, isLeft) };
        if (root is BinaryNode bin)
        {
            list.AddRange(CollectNodes(bin.Left, bin, true));
            list.AddRange(CollectNodes(bin.Right, bin, false));
        }
        return list;
    }

    public static ExprNode Crossover(ExprNode p1, ExprNode p2, int maxSize = 35)
    {
        ExprNode child = p1.Clone();
        var cNodes = CollectNodes(child);
        var p2Nodes = CollectNodes(p2);

        var (_, parent, isLeft) = cNodes[Rng.Next(cNodes.Count)];
        ExprNode donor = p2Nodes[Rng.Next(p2Nodes.Count)].node.Clone();

        if (parent is null)
            return donor.Size <= maxSize ? donor : child;

        if (isLeft) parent.Left = donor;
        else parent.Right = donor;

        return child.Size <= maxSize ? child : p1.Clone();
    }

    public static ExprNode Mutate(ExprNode parent, int maxSize = 35)
    {
        ExprNode child = parent.Clone();
        var nodes = CollectNodes(child);
        var (_, pNode, isLeft) = nodes[Rng.Next(nodes.Count)];
        ExprNode sub = RandomTree(2);

        if (pNode is null)
            return sub;

        if (isLeft) pNode.Left = sub;
        else pNode.Right = sub;

        return child.Size <= maxSize ? child : parent.Clone();
    }

    public static double MeanSquaredError(ExprNode prog, (double x, double y)[] data)
    {
        double sum = 0;
        foreach (var (x, y) in data)
        {
            double diff = prog.Evaluate(x) - y;
            sum += diff * diff;
        }
        return sum / data.Length + 0.0005 * prog.Size; // Slight parsimony pressure
    }

    public static ExprNode TournamentSelect(List<(ExprNode prog, double error)> pop, int k = 4)
    {
        var best = pop[Rng.Next(pop.Count)];
        for (int i = 1; i < k; i++)
        {
            var contender = pop[Rng.Next(pop.Count)];
            if (contender.error < best.error)
                best = contender;
        }
        return best.prog;
    }

    public static void Main()
    {
        // Target: y = x^2 + x + 1
        var data = Enumerable.Range(-5, 11)
            .Select(i => ((double)i, (double)(i * i + i + 1)))
            .ToArray();

        const int popSize = 150;
        var population = Enumerable.Range(0, popSize)
            .Select(i => RandomTree(3, full: i % 2 == 0))
            .ToList();

        ExprNode bestOverall = population[0];
        double bestError = double.MaxValue;

        for (int gen = 0; gen < 60; gen++)
        {
            var scored = population
                .Select(p => (prog: p, error: MeanSquaredError(p, data)))
                .OrderBy(item => item.error)
                .ToList();

            if (scored[0].error < bestError)
            {
                bestError = scored[0].error;
                bestOverall = scored[0].prog.Clone();
            }

            if (bestError < 0.02)
                break;

            var nextGen = new List<ExprNode> { scored[0].prog.Clone(), scored[1].prog.Clone() };
            while (nextGen.Count < popSize)
            {
                double r = Rng.NextDouble();
                if (r < 0.7)
                    nextGen.Add(Crossover(TournamentSelect(scored), TournamentSelect(scored)));
                else if (r < 0.9)
                    nextGen.Add(Mutate(TournamentSelect(scored)));
                else
                    nextGen.Add(TournamentSelect(scored).Clone());
            }
            population = nextGen;
        }

        Console.WriteLine($"Best expression: {bestOverall.ToFormula()}");
        Console.WriteLine($"Loss (MSE + parsimony): {bestError:F4}");
    }
}
```

## Related Guide

- [Optimization Algorithms]({{< relref "optimization-and-metaheuristics" >}})
