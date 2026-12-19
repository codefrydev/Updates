---
title: "Shadow paging"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A copy-on-write database recovery technique that provides atomicity and durability by maintaining two page tables and swapping pointers on commit."
tags: ["Algorithms", "Systems"]
keywords: ["Shadow paging", "Algorithms", "Systems", "Copy-on-write", "ACID", "Database recovery"]
cover:
    image: "algorithms/covers/shadow-paging.png"
    alt: "Shadow paging algorithm thumbnail"
---

**Shadow paging** is a copy-on-write (CoW) technique used in database systems and file systems to provide **atomicity** and **durability** (two of the ACID properties) without requiring a write-ahead log for undo/redo recovery. Instead of modifying data pages in place, every write allocates a new physical page, leaving the original page untouched until the transaction commits.

## How It Works

{{< algo-sim algo="shadow-paging" family="numerical" gif="../../algorithms/gifs/shadow-paging.gif" alt="Step-by-step visualization of Shadow paging" >}}

Storage is divided into fixed-size **pages** (typically $4\text{ KiB}$ to $64\text{ KiB}$). A **page table** maps each logical page ID to a physical block address on disk.

During a transaction, the system maintains two page tables:

1. **Shadow Page Table:** Points to the last committed, consistent state of the database on disk. It is never modified during an active transaction.
2. **Current Page Table:** Initialized as a copy of the shadow page table when a transaction begins, and updated as pages are modified.

When a transaction modifies logical page $p$:

1. If $p$ has not yet been modified in this transaction, a **new physical block** is allocated, the updated content is written to it, and the **current page table** entry for $p$ is updated to point to the new block.
2. The original physical block (still referenced by the shadow page table) remains intact.
3. At **commit**, all modified data pages and the current page table are flushed to durable storage, and a single **atomic root pointer** is updated to point to the current page table. Old physical pages no longer referenced by the new table are then reclaimed.
4. At **abort** or **crash recovery**, the system simply discards the current page table and resumes from the shadow page table—no undo or redo log replay is needed.

## Properties and Trade-offs

| Property | Shadow Paging | Write-Ahead Logging (WAL) |
| :--- | :--- | :--- |
| **Crash Recovery** | Instantaneous (root pointer points to consistent state) | Requires redo/undo log scan |
| **Write Pattern** | Out-of-place (copy-on-write) | In-place updates + sequential log |
| **Data Locality** | Degrades over time (fragmentation of contiguous pages) | Preserves physical clustering |
| **Commit Overhead** | High if page table is large or tree nodes cascade | Low (sequential log flush) |
| **Concurrency** | Difficult for multiple concurrent writers | Well-suited for fine-grained locking/MVCC |

### Cascading Updates and Lazy Commits

If the page table itself is organized as a B-tree or multi-level directory, modifying a leaf page requires copying every ancestor node up to the root (often called *wandering trees*). File systems such as **WAFL** (Write Anywhere File Layout), **ZFS**, and **Btrfs** mitigate this overhead by batching multiple writes into periodic transaction groups (write-behind caching), amortizing the cost of updating high-level metadata at the expense of slightly higher commit latency.

## Applications

- **Database Engines:** Early relational systems such as System R and embedded B-tree stores like **LMDB** (Lightning Memory-Mapped Database) use copy-on-write shadow paging.
- **Copy-on-Write File Systems:** ZFS, Btrfs, APFS, and WAFL rely on shadow-paged metadata trees for atomic snapshots and crash consistency.
- **Persistent Data Structures:** Conceptually identical to structural sharing in purely functional data structures, where mutations produce a new root without altering existing versions.

## C# Implementation

The following C# implementation simulates a shadow-paged block store supporting `BeginTransaction`, `ReadPage`, `WritePage`, `Commit` (with atomic root swap and garbage collection of superseded physical blocks), and `Rollback`.

```csharp
using System;
using System.Collections.Generic;

public sealed class ShadowPagedStore
{
    private readonly int _pageSize;
    private readonly Dictionary<int, byte[]> _diskBlocks = new();
    private Dictionary<int, int> _shadowPageTable = new();
    private Dictionary<int, int>? _currentPageTable;
    private readonly HashSet<int> _allocatedInTx = new();
    private int _nextPhysicalId = 1;

    public ShadowPagedStore(int pageSize = 4096)
    {
        if (pageSize <= 0) throw new ArgumentOutOfRangeException(nameof(pageSize));
        _pageSize = pageSize;
    }

    public bool InTransaction => _currentPageTable is not null;

    public void BeginTransaction()
    {
        if (InTransaction)
            throw new InvalidOperationException("A transaction is already active.");

        _currentPageTable = new Dictionary<int, int>(_shadowPageTable);
        _allocatedInTx.Clear();
    }

    public byte[] ReadPage(int logicalPageId)
    {
        var table = _currentPageTable ?? _shadowPageTable;
        if (!table.TryGetValue(logicalPageId, out int physicalId))
            throw new KeyNotFoundException($"Logical page {logicalPageId} does not exist.");

        return (byte[])_diskBlocks[physicalId].Clone();
    }

    public void WritePage(int logicalPageId, byte[] data)
    {
        if (_currentPageTable is null)
            throw new InvalidOperationException("Start a transaction before writing.");
        if (data.Length != _pageSize)
            throw new ArgumentException($"Data must be exactly {_pageSize} bytes.", nameof(data));

        // Copy-on-write: allocate a fresh physical block if this logical page
        // has not already been copied during the current transaction.
        if (!_currentPageTable.TryGetValue(logicalPageId, out int physicalId) ||
            !_allocatedInTx.Contains(physicalId))
        {
            physicalId = _nextPhysicalId++;
            _allocatedInTx.Add(physicalId);
            _currentPageTable[logicalPageId] = physicalId;
        }

        _diskBlocks[physicalId] = (byte[])data.Clone();
    }

    public void Commit()
    {
        if (_currentPageTable is null)
            throw new InvalidOperationException("No active transaction to commit.");

        var oldShadow = _shadowPageTable;

        // Atomic root pointer swap: the current page table becomes the durable shadow table.
        _shadowPageTable = _currentPageTable;
        _currentPageTable = null;
        _allocatedInTx.Clear();

        // Reclaim physical blocks that are no longer referenced by the new shadow table.
        var liveBlocks = new HashSet<int>(_shadowPageTable.Values);
        foreach (int oldPhysicalId in oldShadow.Values)
        {
            if (!liveBlocks.Contains(oldPhysicalId))
                _diskBlocks.Remove(oldPhysicalId);
        }
    }

    public void Rollback()
    {
        if (_currentPageTable is null)
            throw new InvalidOperationException("No active transaction to roll back.");

        // Discard uncommitted physical blocks; shadow page table remains intact.
        foreach (int physicalId in _allocatedInTx)
            _diskBlocks.Remove(physicalId);

        _currentPageTable = null;
        _allocatedInTx.Clear();
    }
}
```

## Related Guide

- [Systems Algorithms]({{< relref "scheduling-and-concurrency" >}})
