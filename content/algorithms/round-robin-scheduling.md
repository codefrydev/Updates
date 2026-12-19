---
title: "Round-robin scheduling"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A preemptive, starvation-free scheduling algorithm that assigns fixed time quanta to processes or network flows in circular order."
tags: ["Algorithms", "Systems"]
keywords: ["Round-robin scheduling", "Algorithms", "Systems"]
cover:
    image: "algorithms/covers/round-robin-scheduling.png"
    alt: "Round-robin scheduling algorithm thumbnail"
---

**Round-robin (RR) scheduling** is a preemptive, starvation-free scheduling algorithm used in operating systems and network routers. Every ready task is placed in a circular FIFO queue and given a fixed **time quantum** $q$ (time slice). If a task finishes or blocks before $q$ expires, the scheduler immediately dispatches the next task; otherwise, the task is preempted and moved to the back of the ready queue.

---

## How It Works

{{< algo-sim algo="round-robin-scheduling" family="numerical" gif="../../algorithms/gifs/round-robin-scheduling.gif" alt="Step-by-step visualization of Round-robin scheduling" >}}

1. Maintain a FIFO **ready queue** of runnable processes.
2. Dequeue the front process $P$ and run it for at most $q$ time units.
3. Any new processes arriving during this slice are appended to the back of the ready queue.
4. If $P$ has remaining burst time $> 0$ when its quantum expires, enqueue $P$ at the back; otherwise record its completion time.
5. Repeat until all processes complete.

### Choosing the Time Quantum $q$

The quantum $q$ governs the trade-off between **responsiveness** and **context-switch overhead**:
- If $q \to \infty$ (larger than all burst times), Round-Robin degenerates into **First-Come, First-Served (FCFS)**, hurting interactive response time.
- If $q$ is too small (comparable to the context-switch time $c$), CPU utilization drops because the fraction of time spent switching is $\approx \frac{c}{q + c}$.
- In practice, OS schedulers choose $q$ so that roughly $80\%$ of CPU bursts complete within a single quantum (historically $10\text{–}100\text{ ms}$).

### Scheduling Metrics

For a process $i$ with arrival time $a_i$, burst time $b_i$, first-dispatch time $s_i$, and completion time $f_i$:

$$\text{Turnaround Time} = f_i - a_i, \qquad \text{Waiting Time} = (f_i - a_i) - b_i, \qquad \text{Response Time} = s_i - a_i$$

---

## Network Packet Scheduling

In packet-switched networks, round-robin serves active flow queues in cyclic order, making it **work-conserving** (empty queues are skipped). When packet sizes vary, simple per-packet round-robin favors flows with larger packets; **Weighted Round-Robin (WRR)** and **Deficit Round-Robin (DRR)** address this by tracking byte credits to achieve fair bandwidth allocation in $O(1)$ per packet.

---

## C# Implementation

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

public sealed record ProcessSpec(string Id, int ArrivalTime, int BurstTime);

public sealed record ProcessResult(
    string Id,
    int ArrivalTime,
    int BurstTime,
    int CompletionTime,
    int TurnaroundTime,
    int WaitingTime,
    int ResponseTime);

public static class RoundRobinScheduler
{
    public static List<ProcessResult> Schedule(IEnumerable<ProcessSpec> processes, int quantum)
    {
        if (quantum <= 0) throw new ArgumentOutOfRangeException(nameof(quantum));

        var ordered = processes
            .OrderBy(p => p.ArrivalTime)
            .ThenBy(p => p.Id, StringComparer.Ordinal)
            .ToList();

        int n = ordered.Count;
        var remaining = ordered.Select(p => p.BurstTime).ToArray();
        var firstRun = Enumerable.Repeat(-1, n).ToArray();
        var completion = new int[n];

        var readyQueue = new Queue<int>();
        int time = 0;
        int nextArrival = 0;
        int completed = 0;

        while (completed < n)
        {
            while (nextArrival < n && ordered[nextArrival].ArrivalTime <= time)
                readyQueue.Enqueue(nextArrival++);

            if (readyQueue.Count == 0)
            {
                // CPU idle: jump to next process arrival
                time = ordered[nextArrival].ArrivalTime;
                continue;
            }

            int idx = readyQueue.Dequeue();
            if (firstRun[idx] == -1)
                firstRun[idx] = time;

            int slice = Math.Min(quantum, remaining[idx]);
            time += slice;
            remaining[idx] -= slice;

            // Enqueue processes that arrived during this time slice before re-queuing idx
            while (nextArrival < n && ordered[nextArrival].ArrivalTime <= time)
                readyQueue.Enqueue(nextArrival++);

            if (remaining[idx] > 0)
            {
                readyQueue.Enqueue(idx);
            }
            else
            {
                completion[idx] = time;
                completed++;
            }
        }

        var results = new List<ProcessResult>(n);
        for (int i = 0; i < n; i++)
        {
            var p = ordered[i];
            int turnaround = completion[i] - p.ArrivalTime;
            int waiting = turnaround - p.BurstTime;
            int response = firstRun[i] - p.ArrivalTime;
            results.Add(new ProcessResult(p.Id, p.ArrivalTime, p.BurstTime, completion[i], turnaround, waiting, response));
        }

        return results;
    }
}
```

## Related Guide

- [Systems Algorithms]({{< relref "scheduling-and-concurrency" >}})
