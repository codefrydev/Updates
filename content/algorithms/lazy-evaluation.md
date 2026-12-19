---
title: "Lazy evaluation"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "An evaluation strategy (call-by-need) that delays computing an expression until its value is required and caches the result to avoid recomputation."
tags: ["Algorithms", "Foundations"]
keywords: ["Lazy evaluation", "Call-by-need", "Thunks", "Streams", "Algorithms"]
cover:
    image: "algorithms/covers/lazy-evaluation.png"
    alt: "Lazy evaluation algorithm thumbnail"
---

**Lazy evaluation** (specifically **call-by-need**) is an evaluation strategy that defers evaluating an expression until its value is actually demanded, and then memoizes the result so subsequent uses do not recompute it.

## Evaluation Strategies Compared

{{< algo-sim algo="lazy-evaluation" family="numerical" gif="../../algorithms/gifs/lazy-evaluation.gif" alt="Step-by-step visualization of Lazy evaluation" >}}

| Strategy | When Arguments Evaluate | Repeated Evaluations | Typical Languages |
| :--- | :--- | :--- | :--- |
| **Call-by-value** (eager / strict) | Immediately before function call | Once | C, C#, Java, Python |
| **Call-by-name** (non-strict) | Every time the parameter is used | Re-evaluated each time | Algol 60, macro systems |
| **Call-by-need** (lazy) | On first use | Once (memoized) | Haskell, Miranda |

In call-by-need, an unevaluated expression is wrapped in a **thunk**—a closure paired with a mutable state flag. When forced, the thunk computes its value, overwrites itself with the result, and returns that result on all future accesses.

## Key Properties and Applications

1. **Infinite data structures:** Streams such as all Fibonacci numbers or prime numbers can be defined declaratively and consumed up to any finite prefix without non-termination.
2. **User-defined control flow:** Short-circuiting operators and conditional branches can be written as ordinary functions without eagerly evaluating unused branches.
3. **Demand-driven pipelines:** Frameworks like LINQ (`IEnumerable<T>`), C++20 `std::ranges`, and Apache Spark compose transformations lazily, executing only when a terminal operation (such as `Take`, `ToList`, or `Count`) pulls values.
4. **Operating systems and memory:** Techniques such as demand paging, `mmap`, and copy-on-write defer work and allocation until pages are actually touched.

## Trade-offs

- **Time overhead:** Allocating and forcing thunks introduces indirection compared to strict evaluation. Compilers such as GHC use **strictness analysis** to replace provably needed thunks with eager evaluation.
- **Space leaks:** Accumulating a long chain of unevaluated thunks (for example, an unforced accumulator in a left fold) can consume $O(n)$ memory where strict evaluation uses $O(1)$.
- **Side effects:** Because evaluation order depends on demand rather than lexical order, lazy evaluation is difficult to combine directly with imperative I/O or exceptions without explicit sequencing (e.g., monads).

## C# Implementation

C# is an eager language, but provides lazy evaluation via `Lazy<T>` (thread-safe memoized thunks) and `yield return` iterators (lazy streams). Below is a self-contained demonstration of both a custom `LazyThunk<T>` and an infinite lazy Fibonacci stream.

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

public sealed class LazyThunk<T>
{
    private Func<T>? _factory;
    private T _value = default!;
    private bool _evaluated;

    public LazyThunk(Func<T> factory)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
    }

    public bool IsEvaluated => _evaluated;

    public T Value
    {
        get
        {
            if (!_evaluated)
            {
                _value = _factory!();
                _factory = null; // Release closure references for GC.
                _evaluated = true;
            }
            return _value;
        }
    }
}

public static class LazyStreams
{
    public static IEnumerable<BigInteger> Fibonacci()
    {
        BigInteger a = 0, b = 1;
        while (true)
        {
            yield return a;
            (a, b) = (b, a + b);
        }
    }
}

public static class Program
{
    public static void Main()
    {
        var expensive = new LazyThunk<int>(() =>
        {
            Console.WriteLine("Computing expensive value...");
            return 6 * 7;
        });

        Console.WriteLine($"Before access: IsEvaluated={expensive.IsEvaluated}");
        Console.WriteLine($"First access:  {expensive.Value}");
        Console.WriteLine($"Second access: {expensive.Value} (cached)");

        var firstTenFibs = LazyStreams.Fibonacci().Take(10);
        Console.WriteLine("First 10 Fibonacci: " + string.Join(", ", firstTenFibs));
    }
}
```

## Related Guide

- [Foundations Algorithms]({{< relref "paradigms-and-foundations" >}})
