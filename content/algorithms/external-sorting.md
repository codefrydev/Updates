---
title: "External sorting"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Sorting algorithms designed for datasets larger than main memory, minimizing disk I/O via chunked sorting and k-way merging."
tags: ["Algorithms", "Sorting"]
keywords: ["External sorting", "Algorithms", "Sorting", "External merge sort", "k-way merge", "I/O model"]
cover:
    image: "algorithms/covers/external-sorting.png"
    alt: "External sorting algorithm thumbnail"
---

**External sorting** is a class of sorting algorithms designed for datasets too large to fit in main memory (RAM), requiring data to reside in slower external storage such as SSDs or hard disk drives. Because disk and block-storage accesses are orders of magnitude slower than RAM, external sorting optimizes for **sequential block I/O** rather than raw CPU comparisons.

## External Memory Model

{{< algo-sim algo="external-sorting" family="sorting" gif="../../algorithms/gifs/external-sorting.gif" alt="Step-by-step visualization of External sorting" >}}

In the standard external memory (I/O) model:
- $N$ is the total number of records to sort.
- $M$ is the number of records that fit in internal memory (RAM).
- $B$ is the number of records transferred per disk block I/O.

An asymptotically optimal external sort performs:

$$
\Theta\!\left(\frac{N}{B} \log_{M/B} \frac{N}{B}\right)
$$

block transfers, matching the information-theoretic lower bound for comparison-based external sorting.

## External Merge Sort

External merge sort is the most widely used external sorting strategy and operates in two phases:

1. **Run Generation (Sort Phase)**:
   Read $M$-sized chunks of the input sequentially into RAM, sort each chunk using an in-memory algorithm (such as Quicksort or Introsort), and write the resulting sorted *runs* to temporary files. This produces $K = \lceil N / M \rceil$ sorted runs. (Using *replacement selection* with a min-heap can double the average run length to $2M$.)

2. **$k$-Way Merge Phase**:
   Divide available RAM into $k$ input buffers and $1$ output buffer (typically $k \le \lfloor M/B \rfloor - 1$). Use a min-heap of size $k$ to repeatedly extract the smallest record among the active buffers and append it to the output buffer, flushing to disk when full and refilling any exhausted input buffer sequentially.

If $K$ exceeds the maximum practical fan-in $k$ (for instance, when too many small buffers would cause excessive disk seeks on HDDs), multiple merge passes are performed, reducing the number of runs by a factor of $k$ per pass.

## External Distribution Sort and Practical Optimizations

- **External distribution sort**: The external-memory analogue of Quicksort. It selects $\approx M/B$ pivots (via median-of-medians sampling) to partition the dataset into balanced buckets that are recursively sorted once they fit in RAM.
- **Key-pointer separation**: When records have large payloads and small keys, sorting `(key, offset)` pairs reduces temporary I/O volume before a final gather pass.
- **SSD staging & async I/O**: Overlapping disk reads/writes with in-memory sorting or merging hides I/O latency, while staging intermediate runs on SSDs drastically reduces seek penalties.

## C# Implementation

The following C# implementation performs a two-phase external merge sort on a binary file of `int` values, using a configurable in-memory chunk size and a `PriorityQueue` for $k$-way merging.

```csharp
using System;
using System.Collections.Generic;
using System.IO;

public static class ExternalMergeSort
{
    public static void SortFile(string inputPath, string outputPath, int chunkCapacity)
    {
        if (chunkCapacity <= 0) throw new ArgumentOutOfRangeException(nameof(chunkCapacity));

        var runFiles = new List<string>();
        try
        {
            // Phase 1: Split input into sorted runs that fit in RAM
            using (var reader = new BinaryReader(File.OpenRead(inputPath)))
            {
                var buffer = new List<int>(chunkCapacity);
                while (reader.BaseStream.Position < reader.BaseStream.Length)
                {
                    buffer.Clear();
                    for (int i = 0; i < chunkCapacity && reader.BaseStream.Position < reader.BaseStream.Length; i++)
                    {
                        buffer.Add(reader.ReadInt32());
                    }

                    buffer.Sort();
                    string runPath = Path.GetTempFileName();
                    runFiles.Add(runPath);

                    using var writer = new BinaryWriter(File.Create(runPath));
                    foreach (int val in buffer)
                    {
                        writer.Write(val);
                    }
                }
            }

            // Phase 2: K-way merge using a min-heap
            MergeRuns(runFiles, outputPath);
        }
        finally
        {
            foreach (string runFile in runFiles)
            {
                if (File.Exists(runFile)) File.Delete(runFile);
            }
        }
    }

    private static void MergeRuns(List<string> runFiles, string outputPath)
    {
        var readers = new BinaryReader[runFiles.Count];
        var pq = new PriorityQueue<(int Value, int RunIndex), int>();

        try
        {
            for (int i = 0; i < runFiles.Count; i++)
            {
                readers[i] = new BinaryReader(File.OpenRead(runFiles[i]));
                if (readers[i].BaseStream.Position < readers[i].BaseStream.Length)
                {
                    int val = readers[i].ReadInt32();
                    pq.Enqueue((val, i), val);
                }
            }

            using var output = new BinaryWriter(File.Create(outputPath));
            while (pq.Count > 0)
            {
                var (val, runIdx) = pq.Dequeue();
                output.Write(val);

                if (readers[runIdx].BaseStream.Position < readers[runIdx].BaseStream.Length)
                {
                    int next = readers[runIdx].ReadInt32();
                    pq.Enqueue((next, runIdx), next);
                }
            }
        }
        finally
        {
            foreach (var r in readers)
            {
                r?.Dispose();
            }
        }
    }

    public static void Main()
    {
        string input = Path.GetTempFileName();
        string output = Path.GetTempFileName();
        try
        {
            var rng = new Random(42);
            using (var w = new BinaryWriter(File.Create(input)))
            {
                for (int i = 0; i < 1000; i++) w.Write(rng.Next(0, 10000));
            }

            SortFile(input, output, chunkCapacity: 128);

            using var r = new BinaryReader(File.OpenRead(output));
            int prev = int.MinValue;
            int count = 0;
            bool sorted = true;
            while (r.BaseStream.Position < r.BaseStream.Length)
            {
                int curr = r.ReadInt32();
                if (curr < prev) sorted = false;
                prev = curr;
                count++;
            }
            Console.WriteLine($"Externally sorted {count} integers. Valid: {sorted}");
        }
        finally
        {
            if (File.Exists(input)) File.Delete(input);
            if (File.Exists(output)) File.Delete(output);
        }
    }
}
```

## Related Guide

- [Sorting Algorithms]({{< relref "sorting-and-selection" >}})
