---
title: "Flow shop scheduling"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Scheduling n jobs across m ordered machines to minimize makespan, solved optimally for 2 machines via Johnson's Rule and heuristically via NEH."
tags: ["Algorithms", "Systems"]
keywords: ["Flow shop scheduling", "Makespan", "Johnson's rule", "NEH heuristic", "Algorithms", "Systems"]
cover:
    image: "algorithms/covers/flow-shop-scheduling.png"
    alt: "Flow shop scheduling algorithm thumbnail"
---

**Flow-shop scheduling** is a combinatorial optimization problem in which $n$ jobs $J_1, \dots, J_n$ must each be processed sequentially through $m$ machines $M_1, M_2, \dots, M_m$ in the same fixed machine order. Each job $j$ has a known processing time $p_{j,i}$ on machine $i$, and each machine can process at most one job at a time.

In the **permutation flow-shop scheduling problem** ($F_m \mid \text{prmu} \mid C_{\max}$), every machine processes the jobs in the same permutation $\pi = (\pi_1, \dots, \pi_n)$.

## Makespan Formulation

{{< algo-sim algo="flow-shop-scheduling" family="numerical" gif="../../algorithms/gifs/flow-shop-scheduling.gif" alt="Step-by-step visualization of Flow shop scheduling" >}}

For a job permutation $\pi$, the completion time $C(\pi_k, i)$ of the $k$-th job on machine $i$ satisfies the dynamic programming recurrence (with $C(\pi_0, i) = C(\pi_k, 0) = 0$):

$$
C(\pi_k, i) = \max\big(C(\pi_{k-1}, i),\, C(\pi_k, i-1)\big) + p_{\pi_k, i}
$$

The objective is typically to minimize the **makespan** $C_{\max} = C(\pi_n, m)$ (the total completion time of all jobs), though weighted flow time or tardiness are also studied.

## Complexity and Solution Methods

| Problem | Complexity | Algorithm |
| :--- | :--- | :--- |
| $F_2 \parallel C_{\max}$ (2 machines) | $O(n \log n)$ | **Johnson's Rule** (exact) |
| $F_3 \mid \text{prmu} \mid C_{\max}$ (3+ machines) | NP-hard | Branch and Bound (exact); **NEH** (heuristic) |

### Johnson's Rule ($m = 2$)

For two machines, an optimal schedule exists where job $a$ precedes job $b$ whenever $\min(p_{a,1}, p_{b,2}) \le \min(p_{b,1}, p_{a,2})$. This yields an $O(n \log n)$ constructive algorithm:

1. Partition jobs into $U = \{j : p_{j,1} \le p_{j,2}\}$ and $V = \{j : p_{j,1} > p_{j,2}\}$.
2. Sort $U$ in non-decreasing order of $p_{j,1}$ (Shortest Processing Time on $M_1$).
3. Sort $V$ in non-increasing order of $p_{j,2}$ (Longest Processing Time on $M_2$).
4. Concatenate $U$ followed by $V$.

### NEH Heuristic ($m \ge 3$)

For $m \ge 3$, the **Nawaz–Enscore–Ham (NEH)** constructive heuristic is a standard baseline:

1. Sort jobs in descending order of total processing time $\sum_{i=1}^{m} p_{j,i}$.
2. Take the first two jobs and order them to minimize the 2-job makespan.
3. For each subsequent job $k = 3, \dots, n$, insert it into the position $1 \dots k$ of the current partial permutation that yields the smallest partial makespan.

## C# Implementation

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

public static class FlowShopScheduler
{
    public static int ComputeMakespan(int[,] processingTimes, IReadOnlyList<int> permutation)
    {
        int n = permutation.Count;
        int m = processingTimes.GetLength(1);
        int[] machineReady = new int[m];

        for (int k = 0; k < n; k++)
        {
            int job = permutation[k];
            int prevOpEnd = 0;
            for (int i = 0; i < m; i++)
            {
                int start = Math.Max(machineReady[i], prevOpEnd);
                int finish = start + processingTimes[job, i];
                machineReady[i] = finish;
                prevOpEnd = finish;
            }
        }
        return machineReady[m - 1];
    }

    /// <summary>
    /// Optimal O(n log n) schedule for 2-machine flow shop (Johnson's Rule).
    /// </summary>
    public static List<int> JohnsonsRule(int[,] processingTimes)
    {
        if (processingTimes.GetLength(1) != 2)
        {
            throw new ArgumentException("Johnson's Rule requires exactly 2 machines.", nameof(processingTimes));
        }

        int n = processingTimes.GetLength(0);
        var u = new List<int>();
        var v = new List<int>();

        for (int j = 0; j < n; j++)
        {
            if (processingTimes[j, 0] <= processingTimes[j, 1]) u.Add(j);
            else v.Add(j);
        }

        u.Sort((a, b) => processingTimes[a, 0].CompareTo(processingTimes[b, 0]));
        v.Sort((a, b) => processingTimes[b, 1].CompareTo(processingTimes[a, 1]));

        u.AddRange(v);
        return u;
    }

    /// <summary>
    /// NEH constructive heuristic for m-machine permutation flow shop.
    /// </summary>
    public static List<int> NehHeuristic(int[,] processingTimes)
    {
        int n = processingTimes.GetLength(0);
        int m = processingTimes.GetLength(1);

        var sortedJobs = Enumerable.Range(0, n)
            .OrderByDescending(j =>
            {
                int sum = 0;
                for (int i = 0; i < m; i++) sum += processingTimes[j, i];
                return sum;
            })
            .ToList();

        var sequence = new List<int> { sortedJobs[0] };
        for (int idx = 1; idx < sortedJobs.Count; idx++)
        {
            int job = sortedJobs[idx];
            int bestPos = 0;
            int bestMakespan = int.MaxValue;

            for (int pos = 0; pos <= sequence.Count; pos++)
            {
                sequence.Insert(pos, job);
                int cmax = ComputeMakespan(processingTimes, sequence);
                if (cmax < bestMakespan)
                {
                    bestMakespan = cmax;
                    bestPos = pos;
                }
                sequence.RemoveAt(pos);
            }

            sequence.Insert(bestPos, job);
        }

        return sequence;
    }

    public static void Main()
    {
        int[,] twoMachineJobs =
        {
            { 3, 6 },
            { 5, 2 },
            { 1, 7 },
            { 6, 4 },
            { 4, 5 }
        };

        var optSeq = JohnsonsRule(twoMachineJobs);
        Console.WriteLine($"Johnson's Rule order: [{string.Join(", ", optSeq)}], Cmax = {ComputeMakespan(twoMachineJobs, optSeq)}");

        int[,] threeMachineJobs =
        {
            { 5, 9, 8 },
            { 6, 2, 4 },
            { 3, 7, 5 },
            { 8, 4, 6 }
        };

        var nehSeq = NehHeuristic(threeMachineJobs);
        Console.WriteLine($"NEH order: [{string.Join(", ", nehSeq)}], Cmax = {ComputeMakespan(threeMachineJobs, nehSeq)}");
    }
}
```

## Related Guide

- [Systems Algorithms]({{< relref "scheduling-and-concurrency" >}})
