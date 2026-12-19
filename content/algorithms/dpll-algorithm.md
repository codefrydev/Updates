---
title: "DPLL algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "The Davis–Putnam–Logemann–Loveland (DPLL) algorithm is a complete, backtracking-based SAT solver for propositional formulas in conjunctive normal form."
tags: ["Algorithms", "Foundations"]
keywords: ["DPLL algorithm", "Algorithms", "Foundations"]
cover:
    image: "algorithms/covers/dpll-algorithm.png"
    alt: "DPLL algorithm algorithm thumbnail"
---

The **Davis–Putnam–Logemann–Loveland (DPLL)** algorithm (1961) is a complete, backtracking-based search algorithm for deciding the Boolean satisfiability problem (**CNF-SAT**): given a propositional formula $\Phi$ in conjunctive normal form (a conjunction of clauses, where each clause is a disjunction of literals), determine whether there exists a truth assignment to all variables that makes $\Phi$ true.

## How It Works

{{< algo-sim algo="dpll-algorithm" family="numerical" gif="../../algorithms/gifs/dpll-algorithm.gif" alt="Step-by-step visualization of DPLL algorithm" >}}

A naive backtracking solver picks an unassigned variable, tries `true`, and if that leads to a contradiction, backtracks and tries `false`. DPLL improves dramatically on naive backtracking by eagerly applying two simplification rules at every node of the search tree:

1. **Unit Propagation**: If a clause contains only one unassigned literal $l$ (and all other literals in that clause are already `false`), then $l$ *must* be `true` for the formula to be satisfied. Assigning $l = \text{true}$ removes all clauses containing $l$ and strips $\neg l$ from all remaining clauses, often triggering a cascade of further unit clauses.
2. **Pure Literal Elimination**: If a variable $x$ appears with only one polarity across all remaining clauses (only $x$ or only $\neg x$), assigning it to satisfy those occurrences can never falsify any other clause, so all clauses containing it can be satisfied and removed immediately.
3. **Branching (Splitting)**: If neither rule applies and $\Phi$ is still non-empty, pick an unassigned literal $l$ using a branching heuristic, and recursively test $\Phi \land \{l\}$; if unsatisfiable, backtrack and test $\Phi \land \{\neg l\}$.

### Termination Conditions

- **Satisfiable**: $\Phi$ contains no remaining clauses (all clauses are satisfied).
- **Unsatisfiable (Conflict)**: $\Phi$ contains an empty clause (all literals in that clause evaluated to `false`), forcing the current branch to backtrack.

## Complexity & Trade-offs

- **Completeness**: DPLL is both sound and complete—it always terminates and returns a satisfying assignment if and only if one exists.
- **Worst-Case Complexity**: $O(2^n)$ time in the worst case for $n$ variables (since CNF-SAT is NP-complete), and $O(n + m)$ space for chronological backtracking over $n$ variables and $m$ clauses.
- **Branching Sensitivity**: Performance depends heavily on the variable-selection heuristic. Modern **Conflict-Driven Clause Learning (CDCL)** solvers extend DPLL with *non-chronological backtracking* (backjumping), *watched literals* for fast unit propagation, and *clause learning* from conflicts.

## C# Implementation

Below is a clean, self-contained C# DPLL solver using positive integers (`1..n`) for positive literals and negative integers (`-1..-n`) for negated literals.

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

public static class DpllSolver
{
    public static bool TrySolve(
        IReadOnlyList<int[]> clauses,
        out Dictionary<int, bool> assignment)
    {
        assignment = new Dictionary<int, bool>();
        var formula = clauses.Select(c => c.ToList()).ToList();
        return SolveRecursive(formula, assignment);
    }

    private static bool SolveRecursive(
        List<List<int>> formula,
        Dictionary<int, bool> assignment)
    {
        // 1. Unit propagation
        while (true)
        {
            var unitClause = formula.FirstOrDefault(c => c.Count == 1);
            if (unitClause is null)
            {
                break;
            }

            int unitLiteral = unitClause[0];
            AssignLiteral(unitLiteral, assignment);
            formula = Simplify(formula, unitLiteral);

            if (formula.Any(c => c.Count == 0))
            {
                return false;
            }
        }

        if (formula.Count == 0)
        {
            return true;
        }

        // 2. Pure literal elimination
        var pureLiteral = FindPureLiteral(formula);
        if (pureLiteral != 0)
        {
            AssignLiteral(pureLiteral, assignment);
            return SolveRecursive(Simplify(formula, pureLiteral), assignment);
        }

        // 3. Branch on an unassigned literal
        int chosen = formula[0][0];

        var trueBranch = new Dictionary<int, bool>(assignment);
        AssignLiteral(chosen, trueBranch);
        if (SolveRecursive(Simplify(formula, chosen), trueBranch))
        {
            CopyAssignment(trueBranch, assignment);
            return true;
        }

        var falseBranch = new Dictionary<int, bool>(assignment);
        AssignLiteral(-chosen, falseBranch);
        if (SolveRecursive(Simplify(formula, -chosen), falseBranch))
        {
            CopyAssignment(falseBranch, assignment);
            return true;
        }

        return false;
    }

    private static List<List<int>> Simplify(List<List<int>> formula, int trueLiteral)
    {
        var simplified = new List<List<int>>();
        foreach (var clause in formula)
        {
            if (clause.Contains(trueLiteral))
            {
                continue; // Clause is satisfied.
            }

            var reduced = clause.Where(lit => lit != -trueLiteral).ToList();
            simplified.Add(reduced);
        }
        return simplified;
    }

    private static int FindPureLiteral(List<List<int>> formula)
    {
        var literals = new HashSet<int>();
        foreach (var clause in formula)
        {
            foreach (int lit in clause)
            {
                literals.Add(lit);
            }
        }

        foreach (int lit in literals)
        {
            if (!literals.Contains(-lit))
            {
                return lit;
            }
        }

        return 0;
    }

    private static void AssignLiteral(int literal, Dictionary<int, bool> assignment)
    {
        assignment[Math.Abs(literal)] = literal > 0;
    }

    private static void CopyAssignment(
        Dictionary<int, bool> source,
        Dictionary<int, bool> target)
    {
        target.Clear();
        foreach (var kvp in source)
        {
            target[kvp.Key] = kvp.Value;
        }
    }
}
```

## Related Guide

- [Foundations Algorithms]({{< relref "paradigms-and-foundations" >}})
