---
title: "Nagle's algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Nagle's algorithm (RFC 896) improves TCP/IP efficiency by coalescing small outgoing writes while previously sent data remains unacknowledged."
tags: ["Algorithms", "Systems"]
keywords: ["Nagle's algorithm", "Algorithms", "Systems"]
cover:
    image: "algorithms/covers/nagles-algorithm.png"
    alt: "Nagle's algorithm algorithm thumbnail"
---

**Nagle's algorithm**, introduced by John Nagle in **RFC 896** (1984), is a TCP congestion-control and bandwidth-efficiency heuristic that reduces the number of tiny packets transmitted over a network.

In interactive applications such as Telnet or SSH, a single keystroke produces 1 byte of payload wrapped in a 40-byte TCP/IPv4 header ($41\times$ overhead). Flooding slow links with such packets wastes bandwidth and can trigger congestion collapse. Nagle's algorithm eliminates this **small-packet problem** by coalescing small writes whenever unacknowledged data is already in flight.

## How the Algorithm Works

{{< algo-sim algo="nagles-algorithm" family="numerical" gif="../../algorithms/gifs/nagles-algorithm.gif" alt="Step-by-step visualization of Nagle's algorithm" >}}

Let $\text{MSS}$ be the connection's Maximum Segment Size and $W$ be the receiver's advertised window. Whenever new application data is queued for transmission:

```text
if available_data >= MSS and window >= MSS:
    send a full MSS segment immediately
else if unacked_bytes == 0:
    send all available data immediately
else:
    buffer data until an ACK arrives or buffered data >= MSS
```

In short: at most **one** small (sub-MSS) segment may be unacknowledged in flight at any time.

## Interaction with Delayed ACK and Trade-offs

- **Delayed ACK Deadlock (200–500 ms stalls):** Most TCP stacks pair Nagle's algorithm with **Delayed ACK**, which waits up to 200–500 ms before acknowledging a segment in hopes of piggybacking the ACK on a reply. If an application performs a **write–write–read** sequence:
  1. Write 1 sends a small packet immediately (`unacked > 0`).
  2. Write 2 is held by Nagle's algorithm waiting for Write 1's ACK.
  3. The server waits for Write 2 before replying, while its TCP stack waits up to 500 ms to send the delayed ACK for Write 1.
- **Minshall's Modification:** Refines the rule so that only a *partial* unacknowledged segment blocks subsequent small sends, avoiding stalls at the tail of multi-segment writes.
- **Real-Time Applications (`TCP_NODELAY`):** Low-latency systems (multiplayer games, remote desktops, RPC protocols, HTTP/2) disable Nagle's algorithm via the `TCP_NODELAY` socket option and coalesce writes at the application layer instead.

## C# Implementation (Nagle TCP Sender State Machine)

The following C# simulation models Nagle's send-buffer coalescing logic, including `TcpNoDelay` bypass and ACK-triggered flushing.

```csharp
using System;
using System.Collections.Generic;

namespace Algorithms.Systems;

public sealed class NagleTcpSender
{
    private readonly List<byte> _sendBuffer = new();
    private readonly Action<byte[]> _transmitSegment;

    public int Mss { get; }
    public bool TcpNoDelay { get; set; }
    public int UnacknowledgedBytes { get; private set; }
    public int BufferedBytes => _sendBuffer.Count;

    public NagleTcpSender(int mss, Action<byte[]> transmitSegment, bool tcpNoDelay = false)
    {
        if (mss <= 0)
            throw new ArgumentOutOfRangeException(nameof(mss));

        Mss = mss;
        _transmitSegment = transmitSegment ?? throw new ArgumentNullException(nameof(transmitSegment));
        TcpNoDelay = tcpNoDelay;
    }

    public void Send(ReadOnlySpan<byte> data)
    {
        for (int i = 0; i < data.Length; i++)
            _sendBuffer.Add(data[i]);

        TryFlush();
    }

    public void OnAckReceived(int ackedBytes)
    {
        if (ackedBytes < 0)
            throw new ArgumentOutOfRangeException(nameof(ackedBytes));

        UnacknowledgedBytes = Math.Max(0, UnacknowledgedBytes - ackedBytes);
        TryFlush();
    }

    private void TryFlush()
    {
        // Always send full MSS-sized segments immediately
        while (_sendBuffer.Count >= Mss)
        {
            EmitSegment(Mss);
        }

        // Send remaining partial segment only if Nagle is disabled or no data is in flight
        if (_sendBuffer.Count > 0 && (TcpNoDelay || UnacknowledgedBytes == 0))
        {
            EmitSegment(_sendBuffer.Count);
        }
    }

    private void EmitSegment(int length)
    {
        byte[] segment = _sendBuffer.GetRange(0, length).ToArray();
        _sendBuffer.RemoveRange(0, length);
        UnacknowledgedBytes += segment.Length;
        _transmitSegment(segment);
    }
}
```

## Related Guide

- [Systems Algorithms]({{< relref "scheduling-and-concurrency" >}})
