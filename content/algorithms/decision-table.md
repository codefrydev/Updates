---
title: "Decision table"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A structured tabular representation mapping combinations of boolean or multi-valued conditions to actions, supporting completeness and ambiguity checks."
tags: ["Algorithms", "Data Structures"]
keywords: ["Decision table", "Algorithms", "Data Structures"]
cover:
    image: "algorithms/covers/decision-table.png"
    alt: "Decision table algorithm thumbnail"
---

A **decision table** is a tabular model for specifying which actions to execute for given combinations of input conditions. Rather than encoding complex branching logic in deeply nested `if`/`else` chains, a decision table separates *what* conditions are tested from *which* rules trigger *which* actions, making business rules and state-dispatch logic straightforward to audit, verify, and maintain.

## Structure

{{< algo-sim algo="decision-table" family="numerical" gif="../../algorithms/gifs/decision-table.gif" alt="Step-by-step visualization of Decision table" >}}

A standard decision table is divided into four quadrants:

| | Rule 1 | Rule 2 | Rule 3 | Rule 4 |
| :--- | :---: | :---: | :---: | :---: |
| **Condition 1** (`Printer powers on?`) | `T` | `T` | `F` | `-` |
| **Condition 2** (`Paper jam?`) | `F` | `T` | `-` | `T` |
| **Action 1** (`Check power cable`) | | | `X` | |
| **Action 2** (`Clear paper path`) | | `X` | | `X` |
| **Action 3** (`Print test page`) | `X` | | | |

- **Condition stubs** (top-left): The predicates or input variables evaluated by the table.
- **Condition entries** (top-right): Expected values per rule column. In a *limited-entry* table, entries are boolean (`T`, `F`) or a don't-care wildcard (`-`). *Extended-entry* tables allow multi-valued or range comparisons.
- **Action stubs** (bottom-left): The procedures or side effects available to execute.
- **Action entries** (bottom-right): Markers (`X`, or sequence numbers when order matters) indicating which actions fire when a rule matches.

## Completeness and Consistency

For a limited-entry table with $n$ boolean conditions, there are $2^n$ possible input combinations. A rule containing $k$ don't-care (`-`) entries covers $2^k$ combinations.

- **Completeness (Balance)**: Every possible input state matches at least one rule. If the sum of covered combinations across disjoint rules is less than $2^n$, the table has missing cases.
- **Consistency (Unambiguity)**: No input state matches two rules that specify conflicting actions. Overlapping rules with identical actions are redundant; overlapping rules with different actions are ambiguous.
- **Hit policy**: Tables may evaluate in *first-match* order (priority-ordered rules) or *unique-match* order (requiring mutually exclusive rules).

## Complexity and Trade-offs

- **Evaluation time**: Scanning $R$ rules across $C$ conditions takes $O(R \cdot C)$ time in the worst case. When conditions are static booleans, packing them into an $n$-bit integer enables $O(1)$ lookup via a precomputed dispatch array of size $2^n$ (feasible for small $n$).
- **Advantages**: Exposes missing or contradictory cases mathematically, allows domain experts to review rules without reading imperative code, and avoids deeply nested conditionals.
- **Limitations**: The number of explicit columns grows exponentially ($2^n$) if don't-care wildcards cannot collapse irrelevant conditions; for large continuous spaces, decision trees or Rete networks are preferred.

## C# Implementation

The following implementation models a limited-entry decision table with boolean conditions, don't-care (`null`) entries, conflict/completeness verification for small condition counts, and rule evaluation.

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

public sealed class DecisionTable<TContext>
{
    private readonly List<(string Name, Func<TContext, bool> Predicate)> _conditions = new();
    private readonly List<(string Name, Action<TContext> Execute)> _actions = new();
    private readonly List<(bool?[] Pattern, int[] ActionIndices)> _rules = new();

    public int AddCondition(string name, Func<TContext, bool> predicate)
    {
        _conditions.Add((name, predicate));
        return _conditions.Count - 1;
    }

    public int AddAction(string name, Action<TContext> execute)
    {
        _actions.Add((name, execute));
        return _actions.Count - 1;
    }

    public void AddRule(bool?[] conditionPattern, params int[] actionIndices)
    {
        if (conditionPattern.Length != _conditions.Count)
            throw new ArgumentException("Pattern length must match condition count.");

        _rules.Add(((bool?[])conditionPattern.Clone(), (int[])actionIndices.Clone()));
    }

    /// <summary>
    /// Checks whether all 2^n boolean states are covered by exactly one rule (for n <= 20).
    /// </summary>
    public (bool IsComplete, bool HasOverlaps) Validate()
    {
        int n = _conditions.Count;
        if (n > 20)
            throw new InvalidOperationException("Exhaustive validation supports up to 20 conditions.");

        int totalStates = 1 << n;
        bool isComplete = true;
        bool hasOverlaps = false;

        for (int mask = 0; mask < totalStates; mask++)
        {
            int matches = 0;
            foreach (var (pattern, _) in _rules)
            {
                bool ruleMatches = true;
                for (int c = 0; c < n; c++)
                {
                    if (pattern[c] is bool expected)
                    {
                        bool actual = ((mask >> c) & 1) == 1;
                        if (actual != expected)
                        {
                            ruleMatches = false;
                            break;
                        }
                    }
                }
                if (ruleMatches) matches++;
            }

            if (matches == 0) isComplete = false;
            if (matches > 1) hasOverlaps = true;
        }

        return (isComplete, hasOverlaps);
    }

    /// <summary>
    /// Evaluates the first matching rule and executes its actions.
    /// </summary>
    public bool EvaluateFirst(TContext context)
    {
        bool[] state = _conditions.Select(c => c.Predicate(context)).ToArray();

        foreach (var (pattern, actionIndices) in _rules)
        {
            bool matches = true;
            for (int c = 0; c < state.Length; c++)
            {
                if (pattern[c] is bool expected && state[c] != expected)
                {
                    matches = false;
                    break;
                }
            }

            if (matches)
            {
                foreach (int actionIdx in actionIndices)
                    _actions[actionIdx].Execute(context);
                return true;
            }
        }

        return false;
    }
}

public static class DecisionTableExample
{
    public record PrinterState(bool PowersOn, bool PaperJam);

    public static void Main()
    {
        var table = new DecisionTable<PrinterState>();
        table.AddCondition("PowersOn", s => s.PowersOn);
        table.AddCondition("PaperJam", s => s.PaperJam);

        int checkPower = table.AddAction("CheckPower", _ => Console.WriteLine("Check power cable."));
        int clearJam = table.AddAction("ClearJam", _ => Console.WriteLine("Clear paper path."));
        int printTest = table.AddAction("PrintTest", _ => Console.WriteLine("Print test page."));

        // Rules: (PowersOn, PaperJam) -> actions
        table.AddRule(new bool?[] { false, null }, checkPower);
        table.AddRule(new bool?[] { true, true }, clearJam);
        table.AddRule(new bool?[] { true, false }, printTest);

        var (complete, overlaps) = table.Validate();
        Console.WriteLine($"Complete: {complete}, Overlaps: {overlaps}");

        table.EvaluateFirst(new PrinterState(PowersOn: true, PaperJam: false));
    }
}
```

## Related Guide

- [Data Structures Algorithms]({{< relref "searching-trees-and-data-structures" >}})
