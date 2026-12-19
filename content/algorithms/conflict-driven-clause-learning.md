---
title: "Conflict-driven clause learning"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Conflict-driven clause learning (CDCL) solves Boolean satisfiability (SAT) by combining unit propagation, implication-graph conflict analysis, clause learning, and non-chronological backjumping."
tags: ["Algorithms", "Foundations"]
keywords: ["Conflict-driven clause learning", "Algorithms", "Foundations"]
cover:
    image: "algorithms/covers/conflict-driven-clause-learning.png"
    alt: "Conflict-driven clause learning algorithm thumbnail"
---

**Conflict-driven clause learning (CDCL)** is the core algorithm behind modern Boolean satisfiability (SAT) solvers. Given a Boolean formula $\Phi$ in conjunctive normal form (CNF), CDCL determines whether there exists a truth assignment to the variables that satisfies every clause, or proves that no such assignment exists.

CDCL extends the classic DPLL algorithm with two key mechanisms: **conflict analysis** via an implication graph to learn new clauses that prune future search, and **non-chronological backtracking (backjumping)** to skip irrelevant decision levels.

## Background

{{< algo-sim algo="conflict-driven-clause-learning" family="numerical" gif="../../algorithms/gifs/conflict-driven-clause-learning.gif" alt="Step-by-step visualization of Conflict-driven clause learning" >}}

A CNF formula $\Phi$ is a conjunction of clauses, where each clause is a disjunction of literals (a variable $x$ or its negation $\neg x$):

$$
\Phi = (\neg A \lor \neg C) \land (B \lor C)
$$

### Unit Propagation

If a clause has all literals except one assigned `False`, and the remaining literal $l$ is unassigned, then $l$ must be assigned `True` for the clause to be satisfied. Iteratively applying this rule is **unit propagation** (or Boolean constraint propagation, BCP).

### Resolution

Given two clauses $(A \lor B \lor C)$ and $(\neg C \lor D \lor \neg E)$ containing complementary literals $C$ and $\neg C$, their **resolvent** is:

$$
(A \lor B \lor D \lor \neg E)
$$

Resolution is sound: any assignment satisfying both premises also satisfies the resolvent. CDCL uses resolution chains during conflict analysis to derive valid learned clauses.

## How CDCL Works

Each variable assignment is tagged with a **decision level** (starting at $0$ for top-level unit clauses and incrementing on each heuristic branch) and an optional **antecedent clause** (the unit clause that forced it, or `null` if it was a decision).

1. **Unit Propagation:** Repeatedly propagate all unit clauses at the current decision level, recording each forced literal's antecedent in the implication graph.
2. **Conflict Detection:** If a clause becomes falsified (all its literals are `False`), a conflict is reached.
   - If the conflict occurs at decision level $0$, no decisions were made, so $\Phi$ is **unsatisfiable**.
   - Otherwise, perform **conflict analysis** by resolving the falsified clause with antecedent clauses of literals assigned at the current decision level until only one literal from the current decision level remains (the **First Unique Implication Point**, or 1-UIP).
3. **Clause Learning & Backjumping:** Add the derived conflict clause $C$ to $\Phi$. Let $b$ be the highest decision level among the other literals in $C$ (or $0$ if $C$ is a unit clause). Backjump directly to level $b$ and assert the 1-UIP literal as forced by $C$.
4. **Branch (Decide):** If no conflict occurs and all variables are assigned, return **satisfiable**. Otherwise, pick an unassigned variable, increment the decision level, and assign it a truth value.

Modern solvers also periodically **restart** (resetting assignments to level $0$ while keeping learned clauses) and **forget** low-utility learned clauses to bound memory usage.

## Complexity and Properties

- **Soundness and Completeness:** Every learned clause is a resolution consequence of $\Phi$, so $\Phi$ is satisfiable if and only if $\Phi \cup \{C\}$ is satisfiable. Backjumping only skips branches guaranteed to hit the same conflict, preserving completeness.
- **Worst-Case Complexity:** SAT is NP-complete, so CDCL takes $O(2^n)$ time in the worst case for $n$ variables. In practice, clause learning and heuristics (like VSIDS) allow CDCL solvers to handle industrial instances with millions of variables.

## C# Implementation

The following self-contained C# implementation demonstrates a CDCL solver with 1-UIP conflict analysis, clause learning, and non-chronological backjumping on DIMACS-style CNF clauses (positive integers for $x_i$, negative integers for $\neg x_i$).

```csharp
using System;
using System.Collections.Generic;

public sealed class CdclSolver
{
    private readonly int _numVars;
    private readonly List<int[]> _clauses = new();
    private readonly int[] _value;      // 0 = unassigned, 1 = true, -1 = false
    private readonly int[] _level;      // decision level of variable
    private readonly int[]?[] _reason;  // antecedent clause forcing variable
    private readonly List<int> _trail = new();
    private readonly List<int> _trailLim = new();

    public CdclSolver(int numVars, IEnumerable<int[]> clauses)
    {
        _numVars = numVars;
        _value = new int[numVars + 1];
        _level = new int[numVars + 1];
        _reason = new int[numVars + 1][];
        foreach (var c in clauses)
            _clauses.Add((int[])c.Clone());
    }

    public bool? Solve(out bool[] assignment)
    {
        assignment = new bool[_numVars + 1];
        int qHead = 0;

        while (true)
        {
            var conflict = Propagate(ref qHead);
            if (conflict is not null)
            {
                int currentLevel = _trailLim.Count;
                if (currentLevel == 0)
                    return false; // Unsatisfiable

                var learnt = Analyze(conflict, out int backtrackLevel);
                Backtrack(backtrackLevel);
                qHead = _trail.Count;

                _clauses.Add(learnt);
                Assign(learnt[0], learnt);
            }
            else
            {
                int nextVar = PickBranchVariable();
                if (nextVar == 0)
                {
                    for (int v = 1; v <= _numVars; v++)
                        assignment[v] = _value[v] == 1;
                    return true; // Satisfiable
                }

                _trailLim.Add(_trail.Count);
                Assign(nextVar, null);
            }
        }
    }

    private int EvalLit(int lit) => lit > 0 ? _value[lit] : -_value[-lit];

    private void Assign(int lit, int[]? reason)
    {
        int v = Math.Abs(lit);
        _value[v] = lit > 0 ? 1 : -1;
        _level[v] = _trailLim.Count;
        _reason[v] = reason;
        _trail.Add(lit);
    }

    private int[]? Propagate(ref int qHead)
    {
        while (qHead < _trail.Count)
        {
            qHead++;
            foreach (var clause in _clauses)
            {
                bool satisfied = false;
                int unassignedLit = 0;
                int unassignedCount = 0;

                foreach (int lit in clause)
                {
                    int val = EvalLit(lit);
                    if (val == 1) { satisfied = true; break; }
                    if (val == 0) { unassignedLit = lit; unassignedCount++; }
                }

                if (satisfied) continue;
                if (unassignedCount == 0) return clause; // Conflict
                if (unassignedCount == 1) Assign(unassignedLit, clause);
            }
        }
        return null;
    }

    private int[] Analyze(int[] conflict, out int backtrackLevel)
    {
        int currentLevel = _trailLim.Count;
        var seen = new bool[_numVars + 1];
        var learnt = new List<int> { 0 }; // Reserve index 0 for asserting literal
        int counter = 0;
        int p = 0;
        int index = _trail.Count - 1;
        int[]? reason = conflict;

        do
        {
            foreach (int q in reason!)
            {
                if (q == p) continue;
                int v = Math.Abs(q);
                if (!seen[v] && _level[v] > 0)
                {
                    seen[v] = true;
                    if (_level[v] == currentLevel)
                        counter++;
                    else
                        learnt.Add(q);
                }
            }

            while (!seen[Math.Abs(_trail[index])])
                index--;

            p = _trail[index--];
            seen[Math.Abs(p)] = false;
            counter--;
            reason = _reason[Math.Abs(p)];
        } while (counter > 0);

        learnt[0] = -p; // 1-UIP asserting literal

        backtrackLevel = 0;
        int maxIdx = 1;
        for (int i = 1; i < learnt.Count; i++)
        {
            int lvl = _level[Math.Abs(learnt[i])];
            if (lvl > backtrackLevel)
            {
                backtrackLevel = lvl;
                maxIdx = i;
            }
        }
        if (learnt.Count > 1)
            (learnt[1], learnt[maxIdx]) = (learnt[maxIdx], learnt[1]);

        return learnt.ToArray();
    }

    private void Backtrack(int level)
    {
        while (_trailLim.Count > level)
        {
            int lim = _trailLim[^1];
            _trailLim.RemoveAt(_trailLim.Count - 1);
            while (_trail.Count > lim)
            {
                int lit = _trail[^1];
                _trail.RemoveAt(_trail.Count - 1);
                int v = Math.Abs(lit);
                _value[v] = 0;
                _reason[v] = null;
            }
        }
    }

    private int PickBranchVariable()
    {
        for (int v = 1; v <= _numVars; v++)
            if (_value[v] == 0) return v;
        return 0;
    }
}
```

## Applications

- **Hardware and Software Verification:** Bounded model checking and equivalence checking of digital circuits.
- **Automated Planning and Scheduling:** Encoding finite-horizon planning problems as SAT instances.
- **Package Management:** Resolving complex software dependency and version constraints.
- **Cryptanalysis and Combinatorics:** Finding counterexamples or proving bounds in finite algebraic structures.

## Related Guide

- [Foundations Algorithms]({{< relref "paradigms-and-foundations" >}})
