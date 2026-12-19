---
title: "Affinity analysis"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Affinity analysis is a data mining technique that discovers co-occurrence relationships and association rules among items in transactional datasets."
tags: ["Algorithms", "Numerical"]
keywords: ["Affinity analysis", "Algorithms", "Numerical"]
cover:
    image: "algorithms/covers/affinity-analysis.png"
    alt: "Affinity analysis algorithm thumbnail"
---

**Affinity analysis** (often called **market basket analysis**) is a data mining technique that uncovers co-occurrence patterns among items in transactional datasets. Given a collection of transactions, it produces **association rules** of the form $X \Rightarrow Y$, indicating that whenever itemset $X$ (the *antecedent*) appears in a transaction, itemset $Y$ (the *consequent*) is likely to appear as well.

## Formal Definition and Metrics

{{< algo-sim algo="affinity-analysis" family="numerical" gif="../../algorithms/gifs/affinity-analysis.gif" alt="Step-by-step visualization of Affinity analysis" >}}

Let $I = \{i_1, i_2, \dots, i_m\}$ be a universe of items and $T = \{t_1, t_2, \dots, t_N\}$ be a multiset of transactions, where each transaction $t_k \subseteq I$. An association rule is an implication $X \Rightarrow Y$ where $X, Y \subseteq I$ and $X \cap Y = \emptyset$.

Three core metrics evaluate the strength and statistical significance of a rule:

| Metric | Formula | Interpretation |
| :--- | :--- | :--- |
| **Support** | $\text{supp}(X) = \frac{\lvert \{t \in T : X \subseteq t\} \rvert}{\lvert T \rvert}$ | Fraction of transactions containing $X$. |
| **Confidence** | $\text{conf}(X \Rightarrow Y) = \frac{\text{supp}(X \cup Y)}{\text{supp}(X)}$ | Empirical conditional probability $P(Y \mid X)$. |
| **Lift** | $\text{lift}(X \Rightarrow Y) = \frac{\text{supp}(X \cup Y)}{\text{supp}(X)\,\text{supp}(Y)}$ | Ratio of observed co-occurrence to independence. |

- **Lift $> 1$** means $X$ and $Y$ co-occur more often than expected by chance (positive affinity).
- **Lift $= 1$** means $X$ and $Y$ are statistically independent.
- **Lift $< 1$** means $X$ and $Y$ are negatively correlated (substitutes).

A complementary metric, **conviction**, measures how often the rule would fail if $X$ and $Y$ were independent:

$$
\text{conv}(X \Rightarrow Y) = \frac{1 - \text{supp}(Y)}{1 - \text{conf}(X \Rightarrow Y)}
$$

## Two-Stage Mining Pipeline

1. **Frequent itemset generation**: Find all itemsets $S \subseteq I$ with $\text{supp}(S) \ge \sigma_{\min}$ (minimum support). Algorithms such as **Apriori**, **FP-Growth**, or **Eclat** exploit the *downward closure* (anti-monotonicity) property: every subset of a frequent itemset must also be frequent.
2. **Rule extraction**: For each frequent itemset $S$ with $\lvert S \rvert \ge 2$, partition $S$ into non-empty disjoint subsets $X$ and $Y = S \setminus X$. Retain rules satisfying $\text{conf}(X \Rightarrow Y) \ge c_{\min}$ and typically $\text{lift}(X \Rightarrow Y) > 1$.

## Complexity and Trade-offs

- **Combinatorial explosion**: A universe of $m$ items has $2^m - 1$ non-empty itemsets. Setting $\sigma_{\min}$ too low causes exponential blowup in both candidate count and memory.
- **Confidence trap**: A rule $X \Rightarrow Y$ can have high confidence solely because $Y$ is ubiquitous (e.g., milk or bread). Always pair confidence with **lift** to filter out coincidental co-occurrences.
- **Applications**: Retail cross-selling and product placement, e-commerce recommendation engines, clinical co-morbidity and symptom-pair discovery, and web clickstream analysis.

## C# Implementation

The following C# implementation computes frequent itemsets up to pairwise/subset combinations and extracts association rules ranked by lift and confidence.

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

public sealed class AffinityAnalyzer
{
    public sealed record AssociationRule(
        IReadOnlyList<string> Antecedent,
        IReadOnlyList<string> Consequent,
        double Support,
        double Confidence,
        double Lift);

    public List<AssociationRule> MineRules(
        IReadOnlyList<HashSet<string>> transactions,
        double minSupport,
        double minConfidence,
        double minLift = 1.0)
    {
        int n = transactions.Count;
        if (n == 0) return new List<AssociationRule>();

        int minCount = (int)Math.Ceiling(minSupport * n);

        // 1. Find frequent 1-itemsets
        var itemCounts = new Dictionary<string, int>();
        foreach (var tx in transactions)
        {
            foreach (string item in tx)
                itemCounts[item] = itemCounts.GetValueOrDefault(item) + 1;
        }

        var frequent = new Dictionary<string, int>();
        var currentLevel = new List<string[]>();

        foreach (var kvp in itemCounts.Where(k => k.Value >= minCount).OrderBy(k => k.Key))
        {
            var single = new[] { kvp.Key };
            frequent[KeyOf(single)] = kvp.Value;
            currentLevel.Add(single);
        }

        // 2. Level-wise candidate generation (Apriori)
        for (int k = 2; currentLevel.Count > 0; k++)
        {
            var candidates = GenerateCandidates(currentLevel, k);
            var nextLevel = new List<string[]>();

            foreach (var cand in candidates)
            {
                int count = transactions.Count(tx => cand.All(tx.Contains));
                if (count >= minCount)
                {
                    frequent[KeyOf(cand)] = count;
                    nextLevel.Add(cand);
                }
            }

            currentLevel = nextLevel;
        }

        // 3. Extract association rules from frequent itemsets of size >= 2
        var rules = new List<AssociationRule>();
        foreach (var kvp in frequent)
        {
            string[] items = kvp.Key.Split('\0');
            if (items.Length < 2) continue;

            double unionSupport = (double)kvp.Value / n;
            int subsets = 1 << items.Length;

            for (int mask = 1; mask < subsets - 1; mask++)
            {
                var antecedent = new List<string>();
                var consequent = new List<string>();

                for (int i = 0; i < items.Length; i++)
                {
                    if ((mask & (1 << i)) != 0) antecedent.Add(items[i]);
                    else consequent.Add(items[i]);
                }

                double antSupport = (double)frequent[KeyOf(antecedent)] / n;
                double conSupport = (double)frequent[KeyOf(consequent)] / n;
                double confidence = unionSupport / antSupport;
                double lift = confidence / conSupport;

                if (confidence >= minConfidence && lift >= minLift)
                {
                    rules.Add(new AssociationRule(
                        antecedent,
                        consequent,
                        unionSupport,
                        confidence,
                        lift));
                }
            }
        }

        return rules
            .OrderByDescending(r => r.Lift)
            .ThenByDescending(r => r.Confidence)
            .ToList();
    }

    private static List<string[]> GenerateCandidates(List<string[]> prevLevel, int k)
    {
        var prevSet = new HashSet<string>(prevLevel.Select(KeyOf));
        var candidates = new List<string[]>();

        for (int i = 0; i < prevLevel.Count; i++)
        {
            for (int j = i + 1; j < prevLevel.Count; j++)
            {
                // Join if first k-2 items match
                bool prefixMatch = true;
                for (int p = 0; p < k - 2; p++)
                {
                    if (prevLevel[i][p] != prevLevel[j][p])
                    {
                        prefixMatch = false;
                        break;
                    }
                }
                if (!prefixMatch) continue;

                var merged = new string[k];
                Array.Copy(prevLevel[i], merged, k - 1);
                merged[k - 1] = prevLevel[j][k - 2];

                // Prune if any (k-1)-subset is not frequent
                if (AllSubsetsFrequent(merged, prevSet))
                    candidates.Add(merged);
            }
        }

        return candidates;
    }

    private static bool AllSubsetsFrequent(string[] itemset, HashSet<string> prevSet)
    {
        var sub = new string[itemset.Length - 1];
        for (int skip = 0; skip < itemset.Length; skip++)
        {
            int idx = 0;
            for (int i = 0; i < itemset.Length; i++)
            {
                if (i != skip) sub[idx++] = itemset[i];
            }
            if (!prevSet.Contains(KeyOf(sub))) return false;
        }
        return true;
    }

    private static string KeyOf(IEnumerable<string> items) => string.Join('\0', items);
}
```

## Related Guide

- [Numerical Algorithms]({{< relref "numerical-signal-and-vision" >}})
