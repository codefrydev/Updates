---
title: "Shortest job next"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A non-preemptive CPU scheduling algorithm that selects the waiting process with the smallest execution time, provably minimizing average waiting time."
tags: ["Algorithms", "Systems"]
keywords: ["Shortest job next", "Algorithms", "Systems", "SJF", "CPU scheduling"]
cover:
    image: "algorithms/covers/shortest-job-next.png"
    alt: "Shortest job next algorithm thumbnail"
---

**Shortest job next (SJN)**—also known as **shortest job first (SJF)** or **shortest process next (SPN)**—is a **non-preemptive** scheduling policy that selects the waiting job with the smallest known or estimated execution (burst) time to run next.

## How It Works

{{< algo-sim algo="shortest-job-next" family="numerical" gif="../../algorithms/gifs/shortest-job-next.gif" alt="Step-by-step visualization of Shortest job next" >}}

1. Maintain a ready queue of jobs that have arrived and are waiting for execution, ordered by burst time (typically a min-heap / priority queue).
2. Whenever the processor becomes idle:
   - If the ready queue is non-empty, dispatch the job with the smallest burst time and run it to completion without preemption.
   - If the ready queue is empty, advance time to the next job arrival.
3. Ties in burst time are commonly broken by arrival time (First-Come, First-Served).

## Optimality and Burst Estimation

For any fixed set of jobs available at the same time under non-preemptive execution, SJN **provably minimizes the average waiting time** (and average turnaround time). If two adjacent jobs $A$ and $B$ in a schedule have burst times $t_A > t_B$, swapping them reduces $B$'s waiting time by $t_A$ while increasing $A$'s waiting time by $t_B$, yielding a net decrease of $t_A - t_B > 0$ in total waiting time.

In general-purpose operating systems, exact future CPU burst lengths are unknown. Schedulers approximate them using **exponential averaging** of past bursts:

$$
\tau_{n+1} = \alpha t_n + (1 - \alpha)\tau_n
$$

where $t_n$ is the most recent observed burst length, $\tau_n$ is the previous estimate, and $\alpha \in [0, 1]$ controls how quickly the estimate adapts to recent behavior.

## Complexity and Trade-offs

- **Time Complexity:** $O(n \log n)$ for $n$ jobs using a min-heap priority queue ($O(\log n)$ per insertion and extraction).
- **Space Complexity:** $O(n)$ to store waiting jobs.
- **Advantages:**
  - Provably optimal average waiting time among non-preemptive policies.
  - Simple to implement when burst lengths are known (e.g., batch queues with declared runtimes).
- **Disadvantages:**
  - **Starvation:** Long-running jobs may be postponed indefinitely if short jobs continuously arrive.
  - **Requires burst knowledge:** Poor estimates degrade scheduling quality.

### Related Variants

- **Shortest Remaining Time First (SRTF):** The preemptive counterpart to SJN; preempts the running job if a newly arrived job has a shorter remaining burst time.
- **Highest Response Ratio Next (HRRN):** Prevents starvation by scheduling the job with the highest response ratio $1 + \frac{\text{waiting time}}{\text{burst time}}$ (aging).
- **Weighted Shortest Job First (WSJF):** Prioritizes jobs by $\frac{\text{cost of delay}}{\text{duration}}$ to maximize economic value throughput in project/agile scheduling.

## C# Implementation

```csharp
using System;
using System.Collections.Generic;

public static class ShortestJobNextScheduler
{
    public sealed record Job(string Id, int ArrivalTime, int BurstTime);

    public sealed record ScheduledJob(
        string Id,
        int ArrivalTime,
        int BurstTime,
        int StartTime,
        int CompletionTime,
        int WaitingTime,
        int TurnaroundTime);

    public sealed record ScheduleResult(
        IReadOnlyList<ScheduledJob> Jobs,
        double AverageWaitingTime,
        double AverageTurnaroundTime);

    public static ScheduleResult Schedule(IEnumerable<Job> jobs)
    {
        var sortedByArrival = new List<Job>(jobs);
        sortedByArrival.Sort((a, b) =>
        {
            int cmp = a.ArrivalTime.CompareTo(b.ArrivalTime);
            return cmp != 0 ? cmp : a.BurstTime.CompareTo(b.BurstTime);
        });

        var readyQueue = new PriorityQueue<Job, (int Burst, int Arrival)>();
        var completed = new List<ScheduledJob>(sortedByArrival.Count);

        int currentTime = 0;
        int nextIndex = 0;
        long totalWait = 0;
        long totalTurnaround = 0;

        while (nextIndex < sortedByArrival.Count || readyQueue.Count > 0)
        {
            if (readyQueue.Count == 0 && currentTime < sortedByArrival[nextIndex].ArrivalTime)
                currentTime = sortedByArrival[nextIndex].ArrivalTime;

            while (nextIndex < sortedByArrival.Count && sortedByArrival[nextIndex].ArrivalTime <= currentTime)
            {
                Job job = sortedByArrival[nextIndex++];
                readyQueue.Enqueue(job, (job.BurstTime, job.ArrivalTime));
            }

            Job next = readyQueue.Dequeue();
            int start = currentTime;
            int completion = start + next.BurstTime;
            int turnaround = completion - next.ArrivalTime;
            int waiting = start - next.ArrivalTime;

            completed.Add(new ScheduledJob(
                next.Id,
                next.ArrivalTime,
                next.BurstTime,
                start,
                completion,
                waiting,
                turnaround));

            totalWait += waiting;
            totalTurnaround += turnaround;
            currentTime = completion;
        }

        int count = completed.Count;
        return new ScheduleResult(
            completed,
            count > 0 ? (double)totalWait / count : 0.0,
            count > 0 ? (double)totalTurnaround / count : 0.0);
    }
}
```

## Related Guide

- [Systems Algorithms]({{< relref "scheduling-and-concurrency" >}})
