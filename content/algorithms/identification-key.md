---
title: "Identification key"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Identification keys (dichotomous single-access trees and multi-access polyclaves) classify unknown specimens by sequentially partitioning candidate taxa using observable characters."
tags: ["Algorithms", "Foundations"]
keywords: ["Identification key", "Algorithms", "Foundations"]
cover:
    image: "algorithms/covers/identification-key.png"
    alt: "Identification key algorithm thumbnail"
---

An **identification key** (or *taxonomic key*) is a structured decision procedure for identifying an unknown specimen from a known set of $N$ classes (taxa) using observable features called **characters**. Algorithmically, identification keys correspond directly to **decision trees** and **interactive constraint-filtering systems**.

## Single-Access vs. Multi-Access Keys

{{< algo-sim algo="identification-key" family="numerical" gif="../../algorithms/gifs/identification-key.gif" alt="Step-by-step visualization of Identification key" >}}

| Key Type | Structure | Query Order | Worst-Case Steps |
| :--- | :--- | :--- | :--- |
| **Single-access (Dichotomous)** | Fixed binary decision tree | Predefined root-to-leaf path | $\lceil \log_2 N \rceil$ (balanced) to $N - 1$ (skewed) |
| **Single-access (Polytomous)** | Fixed $k$-way decision tree | Predefined root-to-leaf path | $\lceil \log_k N \rceil$ (balanced) to $N - 1$ |
| **Multi-access (Polyclave)** | Feature-matrix / inverted index | User chooses any character in any order | Depends on character discriminability |

### 1. Single-Access (Dichotomous) Keys
A dichotomous key presents a sequence of **couplets**—pairs of mutually exclusive leads (e.g., *leaves opposite* vs. *leaves alternate*). Each choice partitions the remaining candidate set until a single taxon leaf is reached.

Constructing a dichotomous key with minimum average or worst-case depth is equivalent to **optimal decision tree construction**, which is NP-hard in general. In practice, keys are built greedily by selecting the character that maximizes **information gain** (or minimizes worst-case split size):

$$\text{Gain}(S, c) = H(S) - \sum_{v \in \text{Values}(c)} \frac{\lvert S_v \rvert}{\lvert S \rvert} H(S_v), \quad H(S) = \log_2 \lvert S \rvert$$

### 2. Multi-Access (Polyclave) Keys
A multi-access key stores a matrix of taxa $\times$ characters. The user supplies any observable character state in any order, and the system eliminates incompatible taxa via set intersection. If a specimen is damaged and lacks a particular feature, the user simply skips that character and queries another—an advantage single-access keys cannot offer without redundant subtrees.

## Complexity and Trade-offs

- **Identification Time**: $O(d)$ character evaluations for a single-access tree of depth $d$ ($\Omega(\log N)$ in the balanced case). Multi-access filtering over $N$ taxa takes $O(N)$ per character using bitsets or hash sets.
- **Space Complexity**: $O(N)$ nodes for a non-redundant dichotomous key; $O(N \cdot C)$ for a multi-access matrix with $C$ characters.
- **Trade-offs**: Dichotomous keys are compact, printable, and easy to follow sequentially, but brittle if a single character is unobservable. Multi-access keys are fault-tolerant and flexible, at the cost of requiring computer-aided lookup or bitset intersection.

## C# Implementation

The following C# implementation supports both **multi-access candidate filtering** (with information-gain ranking of the next best character to observe) and **greedy dichotomous key construction**:

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

public sealed record Taxon(string Name, IReadOnlyDictionary<string, string> Characters);

public abstract record KeyNode;
public sealed record KeyLeaf(IReadOnlyList<string> Taxa) : KeyNode;
public sealed record KeyBranch(
    string Character,
    IReadOnlyDictionary<string, KeyNode> Children) : KeyNode;

public static class IdentificationKey
{
    public static List<Taxon> FilterMultiAccess(
        IEnumerable<Taxon> candidates,
        IReadOnlyDictionary<string, string> observedCharacters)
    {
        return candidates
            .Where(t => observedCharacters.All(kv =>
                t.Characters.TryGetValue(kv.Key, out string? val) && val == kv.Value))
            .ToList();
    }

    public static string? RecommendBestCharacter(
        IReadOnlyList<Taxon> candidates,
        IEnumerable<string> availableCharacters)
    {
        if (candidates.Count <= 1) return null;

        double baseEntropy = Math.Log2(candidates.Count);
        string? bestChar = null;
        double bestGain = -1.0;

        foreach (string ch in availableCharacters)
        {
            var groups = candidates
                .GroupBy(t => t.Characters.GetValueOrDefault(ch, "Unknown"));

            double expectedEntropy = 0.0;
            foreach (var g in groups)
            {
                int count = g.Count();
                double p = (double)count / candidates.Count;
                expectedEntropy += p * Math.Log2(count);
            }

            double gain = baseEntropy - expectedEntropy;
            if (gain > bestGain)
            {
                bestGain = gain;
                bestChar = ch;
            }
        }

        return bestGain > 0 ? bestChar : null;
    }

    public static KeyNode BuildSingleAccessKey(
        IReadOnlyList<Taxon> taxa,
        IReadOnlyCollection<string> remainingCharacters)
    {
        if (taxa.Count <= 1 || remainingCharacters.Count == 0)
        {
            return new KeyLeaf(taxa.Select(t => t.Name).ToList());
        }

        string? bestChar = RecommendBestCharacter(taxa, remainingCharacters);
        if (bestChar is null)
        {
            return new KeyLeaf(taxa.Select(t => t.Name).ToList());
        }

        var nextChars = remainingCharacters.Where(c => c != bestChar).ToList();
        var children = new Dictionary<string, KeyNode>();

        foreach (var group in taxa.GroupBy(t => t.Characters.GetValueOrDefault(bestChar, "Unknown")))
        {
            children[group.Key] = BuildSingleAccessKey(group.ToList(), nextChars);
        }

        return new KeyBranch(bestChar, children);
    }
}
```

## Related Guide

- [Foundations Algorithms]({{< relref "paradigms-and-foundations" >}})
