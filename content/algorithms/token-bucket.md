---
title: "Token bucket"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "The token bucket algorithm regulates network traffic and API request rates by refilling a bounded bucket at a constant rate while permitting bounded bursts."
tags: ["Algorithms", "Systems"]
keywords: ["Token bucket", "Algorithms", "Systems"]
cover:
    image: "algorithms/covers/token-bucket.png"
    alt: "Token bucket algorithm thumbnail"
---

The **token bucket** is a rate-limiting, traffic-policing, and traffic-shaping algorithm used in packet-switched networks, API gateways, and I/O schedulers. Unlike strict fixed-rate limiters, it enforces a long-term average rate while allowing controlled **burstiness**.

## How It Works

{{< algo-sim algo="token-bucket" family="numerical" gif="../../algorithms/gifs/token-bucket.gif" alt="Step-by-step visualization of Token bucket" >}}

The algorithm models a bucket with maximum capacity $b$ (in tokens, where one token typically represents one request or one byte) that refills at a steady rate $r$ tokens per second:

1. **Refill**: Tokens accumulate at rate $r$, capped at the bucket capacity $b$. Any tokens generated while the bucket is full are discarded.
2. **Consume**: When a request or packet requiring $n$ tokens arrives at time $t$:
   - Compute the current token level lazily using the elapsed time since the last update $t_{\text{last}}$:
     $$
     B(t) = \min\bigl(b,\; B(t_{\text{last}}) + r \cdot (t - t_{\text{last}})\bigr)
     $$
   - If $B(t) \ge n$, deduct $n$ tokens ($B(t) \leftarrow B(t) - n$) and accept/forward the request.
   - If $B(t) < n$, the request is non-conformant: it may be **dropped/rejected** (traffic policing), **queued** until enough tokens accumulate (traffic shaping), or **marked** as low priority.

## Mathematical Properties

- **Long-Term Average Rate**: Over any time interval of length $\Delta t$, the total consumed tokens cannot exceed $b + r \cdot \Delta t$, so the asymptotic average rate is bounded by $r$.
- **Maximum Burst Size**: If a link or downstream system has peak transmission rate $M > r$, a full bucket can sustain peak rate $M$ for a maximum burst duration:

$$
T_{\max} =
\begin{cases}
\dfrac{b}{M - r} & \text{if } r < M \cr
\infty & \text{if } r \ge M
\end{cases}
$$

The corresponding maximum burst size is $B_{\max} = T_{\max} \cdot M = \dfrac{b M}{M - r}$ (for $r < M$).

## Comparison and Variants

| Algorithm | Behavior on Burst | Memory / Complexity | Typical Use |
| --- | --- | --- | --- |
| **Token Bucket** | Allows bursts up to $b$ | $O(1)$ time, $O(1)$ state | API rate limiting, traffic policing/shaping |
| **Leaky Bucket (as meter)** | Mathematically dual to token bucket | $O(1)$ time, $O(1)$ state | Traffic policing |
| **Leaky Bucket (as queue)** | Smooths output to constant rate $r$ (no bursts) | $O(1)$ per packet + queue | Jitter-free traffic shaping |
| **Hierarchical Token Bucket (HTB)** | Tree of buckets with `rate` and `ceil` borrowing | $O(\text{depth})$ | Linux `tc` bandwidth sharing across classes |

## C# Implementation

```csharp
using System;
using System.Diagnostics;
using System.Threading;

public sealed class TokenBucket
{
    private readonly double _capacity;
    private readonly double _refillRatePerSecond;
    private readonly object _sync = new();

    private double _tokens;
    private long _lastTimestamp;

    public TokenBucket(double capacity, double refillRatePerSecond)
    {
        if (capacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(capacity));
        if (refillRatePerSecond <= 0)
            throw new ArgumentOutOfRangeException(nameof(refillRatePerSecond));

        _capacity = capacity;
        _refillRatePerSecond = refillRatePerSecond;
        _tokens = capacity;
        _lastTimestamp = Stopwatch.GetTimestamp();
    }

    /// <summary>
    /// Attempts to consume <paramref name="tokens"/> from the bucket.
    /// Returns true if conformant; false if insufficient tokens are available.
    /// </summary>
    public bool TryConsume(double tokens = 1.0)
    {
        if (tokens < 0)
            throw new ArgumentOutOfRangeException(nameof(tokens));
        if (tokens > _capacity)
            return false;

        lock (_sync)
        {
            Refill();
            if (_tokens < tokens)
                return false;

            _tokens -= tokens;
            return true;
        }
    }

    /// <summary>
    /// Returns the estimated wait time until <paramref name="tokens"/> become available.
    /// </summary>
    public TimeSpan TimeUntilAvailable(double tokens = 1.0)
    {
        if (tokens > _capacity)
            return Timeout.InfiniteTimeSpan;

        lock (_sync)
        {
            Refill();
            if (_tokens >= tokens)
                return TimeSpan.Zero;

            double deficit = tokens - _tokens;
            return TimeSpan.FromSeconds(deficit / _refillRatePerSecond);
        }
    }

    private void Refill()
    {
        long now = Stopwatch.GetTimestamp();
        double elapsedSeconds = (double)(now - _lastTimestamp) / Stopwatch.Frequency;
        if (elapsedSeconds > 0)
        {
            _tokens = Math.Min(_capacity, _tokens + elapsedSeconds * _refillRatePerSecond);
            _lastTimestamp = now;
        }
    }
}
```

## Related Guide

- [Systems Algorithms]({{< relref "scheduling-and-concurrency" >}})
