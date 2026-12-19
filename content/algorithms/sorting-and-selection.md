---
title: "Sorting, Selection, and Join Algorithms"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Overview of comparison sorts, linear-time integer sorts, sorting networks, external sorting, and relational join algorithms."
tags: ["Algorithms", "Sorting", "Data Structures"]
keywords: ["Quicksort", "Merge sort", "Timsort", "Radix sort", "Sorting algorithm"]
cover:
    image: "algorithms/covers/sorting-and-selection.png"
    alt: "Sorting, Selection, and Join Algorithms algorithm thumbnail"
---

Sorting rearranges a collection into a defined order, enabling fast binary search, deduplication, and efficient database joins.

## Core Comparison Sorts

{{< algo-sim algo="sorting-and-selection" family="sorting" gif="../../algorithms/gifs/sorting-and-selection.gif" alt="Step-by-step visualization of Sorting, Selection, and Join Algorithms" >}}

| Algorithm | Average Time | Worst Time | Space | Stable | Notes |
| --- | --- | --- | --- | --- | --- |
| **Quicksort** | `O(n log n)` | `O(n²)` | `O(log n)` | No | Fast in-place cache locality; pivot choice matters |
| **Merge sort** | `O(n log n)` | `O(n log n)` | `O(n)` | Yes | Predictable worst-case; ideal for linked lists & external sort |
| **Heapsort** | `O(n log n)` | `O(n log n)` | `O(1)` | No | In-place binary heap sort |
| **Timsort** | `O(n log n)` | `O(n log n)` | `O(n)` | Yes | Hybrid merge + insertion sort; used in Python & Java |
| **Introsort** | `O(n log n)` | `O(n log n)` | `O(log n)` | No | Starts with Quicksort, falls back to Heapsort & Insertion sort |
| **Insertion sort** | `O(n²)` | `O(n²)` | `O(1)` | Yes | Very fast on small or nearly sorted arrays |
| **Selection sort** | `O(n²)` | `O(n²)` | `O(1)` | No | Minimal swaps (`O(n)`) |
| **Bubble sort** | `O(n²)` | `O(n²)` | `O(1)` | Yes | Educational baseline |
| **Shellsort** | `O(n log² n)`–`O(n^(3/2))` | Gap-dependent | `O(1)` | No | Diminishing-increment insertion sort |
| **Smoothsort** | `O(n log n)` | `O(n log n)` | `O(1)` | No | Leonardo-heap variant of Heapsort adaptive to sortedness |
| **Tree sort** | `O(n log n)` | `O(n²)` | `O(n)` | Yes | Inserts elements into a binary search tree and traverses in-order |

## Non-Comparison & Integer Sorting

When keys are integers or fixed-width strings, **integer sorting** bypasses the `Ω(n log n)` comparison lower bound:

- **Counting sort**: Counts occurrences per key value (`O(n + k)`).
- **Radix sort**: Sorts digit-by-digit (LSD or MSD) using a stable sub-sort.
- **Bucket sort**: Distributes values into buckets and sorts each bucket individually.

## Specialized, Parallel & Historical Sorts

- **External sorting**: Multi-way merge sort for datasets larger than RAM.
- **Internal sort**: Any sort operating entirely within main memory.
- **Sorting network** & **Bitonic sorter**: Fixed-comparator circuits suited for GPUs and parallel hardware.
- **Comb sort**, **Cocktail shaker sort**, **Gnome sort**, **Odd–even sort**: Variations on exchange/insertion sorting.
- **Pancake sorting**: Sorts by prefix reversals.
- **Stooge sort**, **Bogosort**, **Stupid sort**: Theoretical/humorous bounds (`O(n^2.7095)`, `O((n+1)!)`, etc.) illustrating worst-case inefficiency.

## Selection, Transforms & Joins

- **Selection algorithm** (e.g., Quickselect): Finds the *k*-th smallest element in `O(n)` expected time without full sorting.
- **Schwartzian transform**: Decorate-sort-undecorate pattern avoiding repeated key computation.
- **Sort-merge join**: Sorts two relations on join keys and scans linearly.
- **Nested loop join**: Baseline join comparing pairs across inner and outer relations.
