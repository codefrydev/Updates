---
title: "Dekker's algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "The first known software-only mutual exclusion algorithm for two threads sharing memory, guaranteeing mutual exclusion, deadlock freedom, and starvation freedom."
tags: ["Algorithms", "Systems"]
keywords: ["Dekker's algorithm", "Algorithms", "Systems"]
cover:
    image: "algorithms/covers/dekkers-algorithm.png"
    alt: "Dekker's algorithm algorithm thumbnail"
---

**Dekker's algorithm** (attributed to Th. J. Dekker and popularized by Edsger W. Dijkstra) is the first known correct software-only solution to the two-thread mutual exclusion problem using only shared memory reads and writes—without hardware atomic read-modify-write instructions such as test-and-set or compare-and-swap.

## How It Works

{{< algo-sim algo="dekkers-algorithm" family="numerical" gif="../../algorithms/gifs/dekkers-algorithm.gif" alt="Step-by-step visualization of Dekker's algorithm" >}}

Two threads, $P_0$ and $P_1$, share three variables:
- `wantsToEnter[0]` and `wantsToEnter[1]`: booleans initialized to `false`, indicating intent to enter the critical section.
- `turn`: an integer ($0$ or $1$) breaking ties when both threads contend simultaneously.

For thread $i \in \{0, 1\}$ with rival $j = 1 - i$:

1. **Declare intent**: Set `wantsToEnter[i] = true`.
2. **Resolve contention**: While `wantsToEnter[j]` is `true`:
   - If `turn != i`, thread $i$ yields priority by setting `wantsToEnter[i] = false`, spinning until `turn == i`, and then reasserting `wantsToEnter[i] = true`.
   - If `turn == i`, thread $i$ keeps its flag `true` and waits for thread $j$ to back off or finish.
3. **Critical section**: Execute protected work.
4. **Release**: Hand priority to the rival by setting `turn = j`, then clear `wantsToEnter[i] = false`.

## Properties and Modern Hardware Caveats

Under **sequential consistency**:
- **Mutual exclusion**: Neither thread can enter the critical section without first setting its own flag `true` and observing the other's flag `false`.
- **Deadlock freedom**: If both threads contend simultaneously, the thread with `turn != i` temporarily clears its flag, allowing the priority thread to proceed.
- **Starvation freedom**: Upon exiting, the winning thread sets `turn = j`, ensuring a waiting rival will hold priority on the next contention cycle.

On modern superscalar CPUs with store buffers (x86-TSO, ARM, etc.), a thread's store to `wantsToEnter[i]` can be buffered locally while its subsequent load of `wantsToEnter[j]` executes early. Therefore, practical implementations must insert a **full memory barrier** (`Thread.MemoryBarrier()`) between setting `wantsToEnter[i]` and reading `wantsToEnter[j]`.

- **Complexity**: $O(1)$ space; busy-waiting spin time depends on critical-section duration.
- **Trade-offs**: Restricted to 2 threads and consumes CPU cycles while spinning; modern systems use atomic hardware primitives (`Interlocked`, futexes) or Peterson's/Lamport's algorithms for $N$-thread software locks.

## C# Implementation

```csharp
using System;
using System.Threading;

public sealed class DekkerLock
{
    private readonly bool[] _wantsToEnter = new bool[2];
    private int _turn;

    public void Enter(int threadId)
    {
        if (threadId is not (0 or 1))
            throw new ArgumentOutOfRangeException(nameof(threadId), "Dekker's algorithm supports thread IDs 0 and 1.");

        int other = 1 - threadId;
        Volatile.Write(ref _wantsToEnter[threadId], true);
        Thread.MemoryBarrier(); // Prevent store-load reordering on modern CPUs

        while (Volatile.Read(ref _wantsToEnter[other]))
        {
            if (Volatile.Read(ref _turn) != threadId)
            {
                Volatile.Write(ref _wantsToEnter[threadId], false);
                while (Volatile.Read(ref _turn) != threadId)
                {
                    Thread.Yield();
                }
                Volatile.Write(ref _wantsToEnter[threadId], true);
                Thread.MemoryBarrier();
            }
        }
    }

    public void Exit(int threadId)
    {
        if (threadId is not (0 or 1))
            throw new ArgumentOutOfRangeException(nameof(threadId), "Dekker's algorithm supports thread IDs 0 and 1.");

        Volatile.Write(ref _turn, 1 - threadId);
        Volatile.Write(ref _wantsToEnter[threadId], false);
    }
}

public static class DekkerExample
{
    public static void Main()
    {
        var mutex = new DekkerLock();
        int sharedCounter = 0;
        const int iterations = 100_000;

        void Worker(int id)
        {
            for (int i = 0; i < iterations; i++)
            {
                mutex.Enter(id);
                try
                {
                    sharedCounter++;
                }
                finally
                {
                    mutex.Exit(id);
                }
            }
        }

        var t0 = new Thread(() => Worker(0));
        var t1 = new Thread(() => Worker(1));
        t0.Start();
        t1.Start();
        t0.Join();
        t1.Join();

        Console.WriteLine($"Final counter: {sharedCounter} (expected {iterations * 2})");
    }
}
```

## Related Guide

- [Systems Algorithms]({{< relref "scheduling-and-concurrency" >}})
