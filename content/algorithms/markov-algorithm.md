---
title: "Markov algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A Markov algorithm is a deterministic string-rewriting system using ordered substitution rules that is Turing-complete."
tags: ["Algorithms", "Foundations"]
keywords: ["Markov algorithm", "Algorithms", "Foundations"]
cover:
    image: "algorithms/covers/markov-algorithm.png"
    alt: "Markov algorithm algorithm thumbnail"
---

A **Markov algorithm** (or **normal algorithm**) is a deterministic string-rewriting system introduced by Soviet mathematician Andrey Markov Jr. It operates on strings over a finite alphabet using an ordered sequence of pattern-replacement rules. Despite its simplicity, the model is **Turing-complete**, meaning it can compute any function computable by a Turing machine, and it directly inspired symbolic programming languages such as Refal.

## Formal Definition

{{< algo-sim algo="markov-algorithm" family="numerical" gif="../../algorithms/gifs/markov-algorithm.gif" alt="Step-by-step visualization of Markov algorithm" >}}

A Markov algorithm is defined by a finite alphabet $\Sigma$ and an ordered list of $m$ substitution rules:

$$R_i : L_i \to D_i \quad \text{or} \quad R_i : L_i \to \cdot D_i \qquad (1 \le i \le m)$$

where $L_i, D_i \in \Sigma^*$ are strings over the alphabet. Rules marked with a dot ($\to \cdot$) are **terminating** (final) rules; all others are **ordinary** rules.

## Execution Model

Given an input string $V \in \Sigma^*$, the algorithm proceeds in discrete steps:

1. Scan the rules $R_1, R_2, \dots, R_m$ in order from top to bottom.
2. Find the **first** rule $R_i$ whose pattern $L_i$ appears as a substring of the current string $V'$.
3. If no rule matches, **halt** and return $V'$.
4. Locate the **leftmost** occurrence of $L_i$ in $V'$ (i.e., decompose $V' = X L_i Y$ with $|X|$ minimized) and replace it with $D_i$ to form $V'' = X D_i Y$.
5. If $R_i$ is a terminating rule, **halt** and return $V''$. Otherwise, set $V' \leftarrow V''$ and return to step 1.

Because every step restarts from rule $R_1$, earlier rules always take priority over later ones whenever their patterns become available.

### Worked Example: Binary to Unary Conversion

The following three ordinary rules convert a binary number into a unary string of vertical bars (`|`):

1. `|0` $\to$ `0||`
2. `1` $\to$ `0|`
3. `0` $\to$ `""` (empty string)

Applying this scheme to `"101"` yields:

`"101"` $\to$ `"0|01"` $\to$ `"00||1"` $\to$ `"00||0|"` $\to$ `"00|0|||"` $\to$ `"000|||||"` $\to$ `"00|||||"` $\to$ `"0|||||"` $\to$ `"|||||"`

Rule 1 shifts bars rightward across zeros while doubling them; rule 2 converts ones into zero-bar pairs; and rule 3 only fires once no `"|0"` or `"1"` remains, stripping leading zeros.

## Properties and Complexity

- **Turing Completeness:** Any Turing machine can be simulated by a Markov algorithm and vice versa (the *principle of normalization*).
- **Undecidability:** Because the model is Turing-complete, halting for an arbitrary rule set and input string is undecidable.
- **Step Complexity:** If there are $R$ rules and the current string has length $n$, a naive scan takes $O(R \cdot n \cdot \bar{L})$ time per step, where $\bar{L}$ is the average pattern length. Using multi-pattern matching (e.g., Aho–Corasick) can accelerate rule selection, though the string changes at every step.

## C# Implementation

```csharp
using System;
using System.Collections.Generic;

namespace Algorithms.Foundations;

public sealed record MarkovRule(string Pattern, string Replacement, bool IsTerminating = false);

public static class MarkovAlgorithm
{
    /// <summary>
    /// Executes a Markov algorithm on the input string until it halts
    /// or reaches the specified step limit.
    /// </summary>
    public static string Execute(string input, IReadOnlyList<MarkovRule> rules, int maxSteps = 100_000)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(rules);

        string current = input;

        for (int step = 0; step < maxSteps; step++)
        {
            bool matched = false;

            foreach (var rule in rules)
            {
                int index = current.IndexOf(rule.Pattern, StringComparison.Ordinal);
                if (index < 0)
                    continue;

                current = string.Concat(
                    current.AsSpan(0, index),
                    rule.Replacement,
                    current.AsSpan(index + rule.Pattern.Length));

                matched = true;

                if (rule.IsTerminating)
                    return current;

                break; // Restart from the first rule
            }

            if (!matched)
                return current;
        }

        throw new InvalidOperationException($"Markov algorithm did not halt within {maxSteps} steps.");
    }

    public static void Main()
    {
        var binaryToUnary = new List<MarkovRule>
        {
            new("|0", "0||"),
            new("1", "0|"),
            new("0", string.Empty)
        };

        string result = Execute("101", binaryToUnary);
        Console.WriteLine($"101 -> {result} (length {result.Length})");
    }
}
```

## Related Guide

- [Foundations Algorithms]({{< relref "paradigms-and-foundations" >}})
