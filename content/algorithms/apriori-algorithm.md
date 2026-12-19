---
title: "Apriori algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "The Apriori algorithm mines frequent itemsets in transactional databases using level-wise breadth-first search and downward-closure pruning."
tags: ["Algorithms", "Numerical"]
keywords: ["Apriori algorithm", "Algorithms", "Numerical"]
cover:
    image: "algorithms/covers/apriori-algorithm.png"
    alt: "Apriori algorithm algorithm thumbnail"
---

The **Apriori algorithm**, introduced by Rakesh Agrawal and Ramakrishnan Srikant in 1994, is a classic level-wise algorithm for **frequent itemset mining** and **association rule learning** over transactional databases. Given a minimum support threshold, it discovers all itemsets that appear in at least that fraction of transactions.

## The Apriori Property (Downward Closure)

{{< algo-sim algo="apriori-algorithm" family="numerical" gif="../../algorithms/gifs/apriori-algorithm.gif" alt="Step-by-step visualization of Apriori algorithm" >}}

Apriori relies on the **anti-monotonicity** (downward closure) of support:

$$
\forall X, Y \subseteq I:\quad X \subseteq Y \implies \text{supp}(X) \ge \text{supp}(Y)
$$

Equivalently:
- Every non-empty subset of a frequent itemset must also be frequent.
- If an itemset is infrequent, all of its supersets are guaranteed to be infrequent and can be pruned without scanning the database.

## How the Algorithm Works

Let $T$ be a database of transactions and $\epsilon$ be the minimum support count threshold. Apriori proceeds iteratively by itemset size $k = 1, 2, \dots$:

1. **Initial pass ($k = 1$)**: Scan $T$ to count every single item and retain $L_1$, the frequent $1$-itemsets with $\text{count} \ge \epsilon$.
2. **Candidate generation (Join step)**: Form candidate $k$-itemsets $C_k$ by joining pairs $p, q \in L_{k-1}$ (sorted lexicographically) that share their first $k - 2$ elements and differ only in their last element.
3. **Candidate pruning (Prune step)**: Remove any candidate $c \in C_k$ that contains a $(k - 1)$-subset not present in $L_{k-1}$.
4. **Support counting**: Scan $T$ (often indexing $C_k$ in a hash tree) to count how many transactions contain each candidate $c \in C_k$. Retain $L_k = \{c \in C_k : \text{count}(c) \ge \epsilon\}$.
5. **Termination**: Stop when $L_k$ (or $C_k$) is empty and return $\bigcup_k L_k$.

## Complexity and Trade-offs

- **Worst-case time and space**: $O(2^{\lvert I \rvert} \cdot \lvert T \rvert)$, where $\lvert I \rvert$ is the number of distinct items. If the support threshold is very low or items are dense, the number of frequent itemsets grows exponentially.
- **Database scan overhead**: Apriori performs $k_{\max} + 1$ full passes over $T$ (one per itemset size). On large disk-backed datasets, this I/O cost is its primary bottleneck.
- **Modern alternatives**:
  - **FP-Growth** compresses transactions into a prefix tree (FP-tree) in just two passes and mines frequent itemsets without explicit candidate generation.
  - **Eclat** uses a vertical transaction-ID (tid-list) layout and computes support via fast set intersections.

## C# Implementation

The following C# implementation performs level-wise Apriori frequent itemset mining with lexicographic join-and-prune candidate generation.

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

public static class AprioriMiner
{
    public sealed record FrequentItemset(IReadOnlyList<int> Items, int SupportCount);

    public static List<FrequentItemset> FindFrequentItemsets(
        IReadOnlyList<HashSet<int>> transactions,
        int minSupportCount)
    {
        var results = new List<FrequentItemset>();
        if (transactions.Count == 0 || minSupportCount <= 0)
            return results;

        // Pass 1: count 1-itemsets
        var itemCounts = new Dictionary<int, int>();
        foreach (var tx in transactions)
        {
            foreach (int item in tx)
                itemCounts[item] = itemCounts.GetValueOrDefault(item) + 1;
        }

        var currentLevel = itemCounts
            .Where(kvp => kvp.Value >= minSupportCount)
            .OrderBy(kvp => kvp.Key)
            .Select(kvp =>
            {
                var arr = new[] { kvp.Key };
                results.Add(new FrequentItemset(arr, kvp.Value));
                return arr;
            })
            .ToList();

        // Subsequent passes: k = 2, 3, ...
        for (int k = 2; currentLevel.Count > 0; k++)
        {
            var candidates = GenerateCandidates(currentLevel, k);
            if (candidates.Count == 0) break;

            var counts = new int[candidates.Count];
            foreach (var tx in transactions)
            {
                for (int c = 0; c < candidates.Count; c++)
                {
                    if (IsSubset(candidates[c], tx))
                        counts[c]++;
                }
            }

            var nextLevel = new List<int[]>();
            for (int c = 0; c < candidates.Count; c++)
            {
                if (counts[c] >= minSupportCount)
                {
                    nextLevel.Add(candidates[c]);
                    results.Add(new FrequentItemset(candidates[c], counts[c]));
                }
            }

            currentLevel = nextLevel;
        }

        return results;
    }

    private static List<int[]> GenerateCandidates(List<int[]> prevLevel, int k)
    {
        var prevKeys = new HashSet<string>(prevLevel.Select(KeyOf));
        var candidates = new List<int[]>();

        for (int i = 0; i < prevLevel.Count; i++)
        {
            for (int j = i + 1; j < prevLevel.Count; j++)
            {
                // Join step: first k - 2 elements must match
                bool match = true;
                for (int p = 0; p < k - 2; p++)
                {
                    if (prevLevel[i][p] != prevLevel[j][p])
                    {
                        match = false;
                        break;
                    }
                }
                if (!match) break; // prevLevel is lexicographically sorted

                var candidate = new int[k];
                Array.Copy(prevLevel[i], candidate, k - 1);
                candidate[k - 1] = prevLevel[j][k - 2];

                // Prune step: all (k - 1)-subsets must be frequent
                if (AllSubsetsFrequent(candidate, prevKeys))
                    candidates.Add(candidate);
            }
        }

        return candidates;
    }

    private static bool AllSubsetsFrequent(int[] candidate, HashSet<string> prevKeys)
    {
        var sub = new int[candidate.Length - 1];
        for (int skip = 0; skip < candidate.Length; skip++)
        {
            int idx = 0;
            for (int i = 0; i < candidate.Length; i++)
            {
                if (i != skip) sub[idx++] = candidate[i];
            }
            if (!prevKeys.Contains(KeyOf(sub))) return false;
        }
        return true;
    }

    private static bool IsSubset(int[] candidate, HashSet<int> transaction)
    {
        foreach (int item in candidate)
        {
            if (!transaction.Contains(item)) return false;
        }
        return true;
    }

    private static string KeyOf(int[] items) => string.Join(',', items);
}
```

## Related Guide

- [Numerical Algorithms]({{< relref "numerical-signal-and-vision" >}})
