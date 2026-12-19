---
title: "Peterson's algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Peterson's algorithm is a classic shared-memory mutual exclusion algorithm for two processes that guarantees mutual exclusion, progress, and bounded waiting."
tags: ["Algorithms", "Systems"]
keywords: ["Peterson's algorithm", "Algorithms", "Systems"]
cover:
    image: "algorithms/covers/petersons-algorithm.png"
    alt: "Peterson's algorithm algorithm thumbnail"
---

Peterson's algorithm (1981) is a concurrent programming algorithm for **mutual exclusion** between two processes (or threads) using only shared memory reads and writes—without hardware atomic read-modify-write instructions like `CAS` or `XCHG`.

## How It Works

{{< algo-sim algo="petersons-algorithm" family="numerical" gif="../../algorithms/gifs/petersons-algorithm.gif" alt="Step-by-step visualization of Peterson's algorithm" >}}

The algorithm uses two shared variables:
- `flag[0]`, `flag[1]`: boolean flags indicating whether process $0$ or $1$ wants to enter the critical section.
- `turn`: an integer ($0$ or $1$) indicating whose turn it is when both processes contend.

To enter the critical section, process $i \in \{0, 1\}$ (with other process $j = 1 - i$) executes:

1. `flag[i] = true` — announce intent to enter.
2. `turn = j` — politely yield priority to the other process.
3. `while (flag[j] && turn == j) { /* spin */ }` — wait only if the other process also wants to enter *and* it is the other process's turn.
4. *(Critical section)*
5. `flag[i] = false` — release on exit.

## Correctness Properties

Under sequential consistency, Peterson's algorithm satisfies all three classical requirements of the critical-section problem:

- **Mutual Exclusion**: Both processes cannot be in the critical section simultaneously. If both were inside, both `flag[0]` and `flag[1]` would be `true`, and whichever process wrote `turn` *last* would have seen `turn == j` and `flag[j] == true`, forcing it to wait.
- **Progress**: If no process is in the critical section and one wants to enter, it cannot be blocked by a process in its remainder section (`flag[j] == false`). If both contend, `turn` breaks the tie immediately.
- **Bounded Waiting**: A waiting process enters after at most **one** turn of the other process, because when the other process re-requests entry it sets `turn = i`.

## Generalization and Modern Hardware Caveats

- **Filter Algorithm ($N > 2$ processes)**: Generalizes Peterson's solution using $N - 1$ "waiting rooms" (`level[i]` and `last_to_enter[l]`). At each level $\ell$, at least one process is held back, ensuring only one reaches level $N - 1$. Unlike 2-process Peterson, the Filter algorithm does not guarantee bounded waiting.
- **Memory Ordering on Modern CPUs**: Modern compilers and out-of-order CPUs (with store buffers and caches) can reorder the store to `flag[i]` and the load of `flag[j]`, breaking mutual exclusion. On real hardware, Peterson's algorithm requires **memory barriers** (such as `Thread.MemoryBarrier()` or sequentially consistent atomics) rather than plain `volatile` fields alone.
- **Practical Usage**: Production systems use hardware atomic primitives (`CompareExchange`, `Interlocked`, OS mutexes) instead of busy-waiting spin loops.

## C# Implementation

The implementation below uses `Volatile.Write` together with `Thread.MemoryBarrier()` to enforce sequential consistency across cores.

```csharp
using System;
using System.Threading;

public sealed class PetersonLock
{
    private readonly int[] _flag = new int[2];
    private int _turn;

    public void Enter(int threadId)
    {
        int other = 1 - threadId;
        Volatile.Write(ref _flag[threadId], 1);
        Volatile.Write(ref _turn, other);
        Thread.MemoryBarrier();

        while (Volatile.Read(ref _flag[other]) == 1 &&
               Volatile.Read(ref _turn) == other)
        {
            Thread.SpinWait(1);
        }
    }

    public void Exit(int threadId)
    {
        Volatile.Write(ref _flag[threadId], 0);
    }

    public static void Main()
    {
        var peterson = new PetersonLock();
        int sharedCounter = 0;
        const int Iterations = 100_000;

        var t0 = new Thread(() =>
        {
            for (int i = 0; i < Iterations; i++)
            {
                peterson.Enter(0);
                sharedCounter++;
                peterson.Exit(0);
            }
        });

        var t1 = new Thread(() =>
        {
            for (int i = 0; i < Iterations; i++)
            {
                peterson.Enter(1);
                sharedCounter++;
                peterson.Exit(1);
            }
        });

        t0.Start();
        t1.Start();
        t0.Join();
        t1.Join();

        Console.WriteLine($"Expected: {Iterations * 2}, Actual: {sharedCounter}");
    }
}
```

## Related Guide

- [Systems Algorithms]({{< relref "scheduling-and-concurrency" >}})
