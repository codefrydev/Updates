---
title: "Rainbow table"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Time–memory trade-off using hash chains and reduction functions, why per-password salting defeats it, and C# chain illustration."
tags: ["Algorithms", "Data Structures", "Security"]
keywords: ["Rainbow table", "Hash chain", "Salting", "Time-memory trade-off", "C#"]
cover:
    image: "algorithms/covers/rainbow-table.png"
    alt: "Rainbow table algorithm thumbnail"
---

A **rainbow table** (Philippe Oechslin, 2003) is a precomputed data structure for reversing cryptographic hash functions (such as unsalted password hashes) using a **time–memory trade-off**. Instead of storing every `(plaintext, hash)` pair, it stores only the start and end points of long chains alternating between a hash function $H$ and step-specific reduction functions $R_i$.

## How Chains Work

{{< algo-sim algo="rainbow-table" family="numerical" gif="../../algorithms/gifs/rainbow-table.gif" alt="Step-by-step visualization of Rainbow table" >}}

Starting from a plaintext $p_0$, a chain of length $k$ computes:

$$
p_0 \xrightarrow{H} h_0 \xrightarrow{R_0} p_1 \xrightarrow{H} h_1 \xrightarrow{R_1} \cdots \xrightarrow{R_{k-1}} p_k
$$

Only $(p_0, p_k)$ is stored. Using a distinct reduction function $R_i$ at each step prevents chains from merging when two chains collide at different positions (unlike Hellman's original tables).

## Why Salting Defeats Rainbow Tables

Adding a unique random **salt** per password ($H(\text{salt} \parallel \text{password})$) makes a single precomputed table useless—an attacker would need a separate table for every salt value. Modern password storage uses salted slow key-derivation functions (**Argon2id**, **bcrypt**, **PBKDF2**).

## C# Implementation (Hash-Chain Concept Demo)

```csharp
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

public static class RainbowChainDemo
{
    private const string Alphabet = "abcdefghijklmnopqrstuvwxyz0123456789";

    public static byte[] Hash(string input) => SHA256.HashData(Encoding.UTF8.GetBytes(input));

    /// <summary>Maps a hash + step index back to a 4-character candidate string.</summary>
    public static string Reduce(ReadOnlySpan<byte> hash, int step, int length = 4)
    {
        Span<char> chars = stackalloc char[length];
        for (int i = 0; i < length; i++)
        {
            uint val = (uint)(hash[(i + step) % hash.Length] ^ step);
            chars[i] = Alphabet[(int)(val % Alphabet.Length)];
        }
        return new string(chars);
    }

    public static Dictionary<string, string> BuildTable(IEnumerable<string> seeds, int chainLength)
    {
        var table = new Dictionary<string, string>(); // endPoint -> startSeed
        foreach (string seed in seeds)
        {
            string curr = seed;
            for (int step = 0; step < chainLength; step++)
                curr = Reduce(Hash(curr), step);

            table[curr] = seed;
        }
        return table;
    }
}
```

## Related Guide

- [Data Structures & Hashing]({{< relref "searching-trees-and-data-structures" >}})
