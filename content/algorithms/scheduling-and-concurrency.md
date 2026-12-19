---
title: "Scheduling, Networking, Concurrency, and Storage Algorithms"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "CPU and job scheduling, network traffic shaping, mutual exclusion, logical clocks, and database shadow paging."
tags: ["Algorithms", "Concurrency", "Networking", "Scheduling"]
keywords: ["Round-robin scheduling", "Token bucket", "Nagle's algorithm", "Lamport timestamps", "Peterson's algorithm"]
cover:
    image: "algorithms/covers/scheduling-and-concurrency.png"
    alt: "Scheduling, Networking, Concurrency, and Storage Algorithms algorithm thumbnail"
---

Systems algorithms coordinate shared CPUs, network links, concurrent threads, and durable storage.

## CPU & Job Scheduling

{{< algo-sim algo="scheduling-and-concurrency" family="numerical" gif="../../algorithms/gifs/scheduling-and-concurrency.gif" alt="Step-by-step visualization of Scheduling, Networking, Concurrency, and Storage Algorithms" >}}

- **Round-robin scheduling**: Assigns fixed time slices (quanta) to runnable tasks in circular order, ensuring fairness and bounded response time.
- **Shortest job next (SJN)**: Non-preemptive scheduling prioritizing the task with the smallest execution time, minimizing average waiting time.
- **Flow shop scheduling**: Orders *n* jobs across *m* machines in a fixed pipeline sequence to minimize makespan.

## Networking & Traffic Shaping

- **Token bucket**: Rate-limiting algorithm allowing controlled bursts up to bucket capacity while enforcing a steady average token refill rate.
- **Nagle's algorithm**: Coalesces small outgoing TCP segments while an unacknowledged packet is in flight, reducing header overhead (often disabled via `TCP_NODELAY` for low-latency interactive traffic).

## Concurrency & Distributed Time

- **Dekker's algorithm**: Classic two-process mutual-exclusion protocol using shared memory flags and a turn variable.
- **Peterson's algorithm**: Simpler two-process busy-wait mutual exclusion using `flag[]` and `turn`.
- **Lamport timestamps**: Logical clocks establishing a partial causal ordering (`happens-before`) across distributed processes without synchronized physical clocks.

## Database Storage & Recovery

- **Shadow paging**: Copy-on-write recovery technique maintaining a shadow page table for atomic commit/rollback without write-ahead logging.
