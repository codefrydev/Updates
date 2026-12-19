---
title: "Searching, Trees, Hashing, and Data Structures"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Search algorithms, balanced and spatial trees, hashing, checksums, error-correcting codes, and string techniques."
tags: ["Algorithms", "Data Structures", "Searching"]
keywords: ["Binary search", "Segment tree", "Fenwick tree", "K-d tree", "Treap", "Luhn algorithm"]
cover:
    image: "algorithms/covers/searching-trees-and-data-structures.png"
    alt: "Searching, Trees, Hashing, and Data Structures algorithm thumbnail"
---

Efficient lookup, range queries, and integrity verification rely on choosing the right search strategy and data structure.

## Searching Algorithms

{{< algo-sim algo="searching-trees-and-data-structures" family="search" gif="../../algorithms/gifs/searching-trees-and-data-structures.gif" alt="Step-by-step visualization of Searching, Trees, Hashing, and Data Structures" >}}

- **Linear search**: Sequential scan (`O(n)`), works on unsorted data.
- **Binary search algorithm**: Halves sorted search intervals (`O(log n)`).
- **Interpolation search**: Estimates probe position from key distribution (`O(log log n)` on uniform data).
- **Ternary search**: Splits unimodal functions or sorted arrays into thirds.
- **Nearest neighbor search**: Finds the closest point in a metric space.

## Trees & Spatial Data Structures

- **Binary search tree (BST)**: Ordered binary tree supporting `O(h)` search, insert, and delete.
- **Treap**: Randomized BST combining tree order with heap priorities.
- **Segment tree**: Range-query and range-update binary tree (`O(log n)` per query).
- **Fenwick tree** (Binary Indexed Tree): Compact prefix-sum and point-update structure (`O(log n)`).
- **K-d tree** & **Vantage-point tree**: Partition multidimensional or metric spaces for fast nearest-neighbor queries.
- **Stern–Brocot tree** & **Calkin–Wilf tree**: Complete binary trees enumerating all positive rational numbers.
- **PQ tree**: Represents sets of permissible permutations subject to consecutive-ones constraints.

## Strings, Sampling & Resampling

- **Longest palindromic substring**: Finds the longest contiguous palindromic sequence (e.g., Manacher's `O(n)` algorithm).
- **W-shingling**: Extracts contiguous *w*-word subsequences for document similarity.
- **Concatenation**: Joins sequences or strings end-to-end.
- **Reservoir sampling**: Uniformly samples *k* items from a stream of unknown length in `O(n)` time and `O(k)` space.
- **Jackknife resampling**: Leave-one-out statistical variance and bias estimation.
- **Random permutation**: Generates unbiased shuffles (e.g., Fisher–Yates).

## Hashing, Checksums, Error Correction & Logic

- **Universal hashing**: Randomized hash families bounding collision probability.
- **Sponge function**: Cryptographic primitive (absorb/squeeze) behind SHA-3.
- **Fast syndrome-based hash**: Code-based cryptographic hash construction.
- **Rainbow table**: Precomputed space–time trade-off table for reversing unsalted hashes.
- **Luhn algorithm** & **Verhoeff algorithm**: Check-digit formulas detecting single-digit and transposition errors.
- **BCH code** & **BCJR algorithm**: Error-correcting codes and MAP decoding on trellises.
- **Robinson–Schensted correspondence**: Bijection between permutations and pairs of Young tableaux.
- **C3 linearization**: Method Resolution Order (MRO) algorithm used in Python and Dylan multiple inheritance.
- **Decision table**: Tabular representation mapping conditions to actions.
