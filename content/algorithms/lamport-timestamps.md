---
title: "Lamport timestamps"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A logical clock algorithm for determining a partial causal ordering of events in a distributed system without synchronized physical clocks."
tags: ["Algorithms", "Systems"]
keywords: ["Lamport timestamps", "Logical clock", "Happened-before", "Distributed systems", "Algorithms"]
cover:
    image: "algorithms/covers/lamport-timestamps.png"
    alt: "Lamport timestamps algorithm thumbnail"
---

In a distributed system, independent nodes lack a shared physical clock, and clock drift makes physical timestamps unreliable for ordering events across machines. **Lamport timestamps** (introduced by Leslie Lamport in 1978) solve this by assigning each event a logical counter value that respects causal dependencies.

## The Happened-Before Relation

{{< algo-sim algo="lamport-timestamps" family="numerical" gif="../../algorithms/gifs/lamport-timestamps.gif" alt="Step-by-step visualization of Lamport timestamps" >}}

Lamport defined the **happened-before** relation, denoted $a \to b$, as the smallest strict partial order satisfying three rules:

1. **Same process:** If events $a$ and $b$ occur in the same process and $a$ occurs before $b$, then $a \to b$.
2. **Message passing:** If $a$ is the sending of a message by one process and $b$ is the receipt of that same message by another process, then $a \to b$.
3. **Transitivity:** If $a \to b$ and $b \to c$, then $a \to c$.

Two events $a$ and $b$ are **concurrent** ($a \parallel b$) if neither $a \to b$ nor $b \to a$. Concurrent events cannot causally influence one another.

## Algorithm

Each process $P_i$ maintains a single integer counter $C_i$, initialized to $0$:

- **Local event:** Before executing a local event, $P_i$ increments its counter:
  $$C_i \leftarrow C_i + 1$$
- **Send event:** Before sending a message $m$, $P_i$ increments its counter and attaches $t = C_i$ to $m$:
  $$C_i \leftarrow C_i + 1, \quad \text{send}(m, C_i)$$
- **Receive event:** Upon receiving $(m, t)$, $P_j$ updates its counter to exceed both its current clock and the message timestamp:
  $$C_j \leftarrow \max(C_j, t) + 1$$

## Properties and Limitations

| Property | Holds for Lamport Clocks? | Notes |
| :--- | :--- | :--- |
| Clock consistency | Yes | $a \to b \implies C(a) < C(b)$ |
| Strong clock consistency | No | $C(a) < C(b)$ does **not** imply $a \to b$ |
| Non-causality detection | Yes | $C(a) \ge C(b) \implies a \not\to b$ |
| Space per message | $O(1)$ | Single integer timestamp |

Because Lamport clocks only guarantee one-way implication, two concurrent events can have different timestamps—or even identical timestamps on different processes.

### Total Ordering via Tie-Breaking

If a system requires a **total order** (for example, to grant mutually exclusive access to a shared resource), ties between equal timestamps are broken deterministically using unique process identifiers. For event $a$ on process $P_i$ and event $b$ on process $P_j$:

$$a \prec b \iff C(a) < C(b) \;\lor\; \bigl(C(a) = C(b) \land i < j\bigr)$$

This total order is consistent with causality ($a \to b \implies a \prec b$), though the ordering between concurrent events is arbitrary. When true causality detection ($a \to b \iff V(a) < V(b)$) is required, **vector clocks** are used instead at the cost of $O(N)$ metadata per message for $N$ processes.

## C# Implementation

```csharp
using System;
using System.Collections.Generic;

public readonly record struct LamportEvent(int ProcessId, long Timestamp, string Description)
    : IComparable<LamportEvent>
{
    public int CompareTo(LamportEvent other)
    {
        int cmp = Timestamp.CompareTo(other.Timestamp);
        return cmp != 0 ? cmp : ProcessId.CompareTo(other.ProcessId);
    }
}

public sealed class LamportClockNode
{
    private long _clock;

    public int ProcessId { get; }
    public long CurrentTime => _clock;

    public LamportClockNode(int processId)
    {
        ProcessId = processId;
    }

    public LamportEvent RecordLocalEvent(string description)
    {
        _clock++;
        return new LamportEvent(ProcessId, _clock, description);
    }

    public (LamportEvent Event, long MessageTimestamp) Send(string message)
    {
        _clock++;
        var ev = new LamportEvent(ProcessId, _clock, $"Send: {message}");
        return (ev, _clock);
    }

    public LamportEvent Receive(string message, long senderTimestamp)
    {
        _clock = Math.Max(_clock, senderTimestamp) + 1;
        return new LamportEvent(ProcessId, _clock, $"Recv: {message}");
    }
}

public static class Program
{
    public static void Main()
    {
        var nodeA = new LamportClockNode(1);
        var nodeB = new LamportClockNode(2);
        var log = new List<LamportEvent>();

        log.Add(nodeA.RecordLocalEvent("Init A"));
        var (sendA, tsA) = nodeA.Send("Write Request");
        log.Add(sendA);

        log.Add(nodeB.RecordLocalEvent("Init B"));
        log.Add(nodeB.Receive("Write Request", tsA));

        var (sendB, tsB) = nodeB.Send("Ack");
        log.Add(sendB);
        log.Add(nodeA.Receive("Ack", tsB));

        log.Sort();
        foreach (var ev in log)
        {
            Console.WriteLine($"(t={ev.Timestamp}, p={ev.ProcessId}) {ev.Description}");
        }
    }
}
```

## Related Guide

- [Systems Algorithms]({{< relref "scheduling-and-concurrency" >}})
