---
title: "W-shingling"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A document representation technique that maps text into sets of contiguous w-token n-grams to measure similarity via Jaccard resemblance."
tags: ["Algorithms", "Data Structures"]
keywords: ["W-shingling", "Algorithms", "Data Structures"]
cover:
    image: "algorithms/covers/w-shingling.png"
    alt: "W-shingling algorithm thumbnail"
---

In natural language processing and information retrieval, a **$w$-shingling** of a document is the set of all unique contiguous subsequences of $w$ tokens (**$w$-shingles**, or token $w$-grams) appearing in the document. Representing documents as shingle sets reduces text similarity and near-duplicate detection to set similarity.

## Example

{{< algo-sim algo="w-shingling" family="numerical" gif="../../algorithms/gifs/w-shingling.gif" alt="Step-by-step visualization of W-shingling" >}}

Consider the tokenized document:

$$D = (\text{a}, \text{rose}, \text{is}, \text{a}, \text{rose}, \text{is}, \text{a}, \text{rose}).$$

For $w = 4$, the contiguous 4-token sequences are:
- $(\text{a}, \text{rose}, \text{is}, \text{a})$
- $(\text{rose}, \text{is}, \text{a}, \text{rose})$
- $(\text{is}, \text{a}, \text{rose}, \text{is})$
- $(\text{a}, \text{rose}, \text{is}, \text{a})$ *(duplicate)*
- $(\text{rose}, \text{is}, \text{a}, \text{rose})$ *(duplicate)*

Removing duplicates yields the 4-shingling $S(D)$ of cardinality $3$:

$$S(D) = \bigl\{ (\text{a}, \text{rose}, \text{is}, \text{a}),\; (\text{rose}, \text{is}, \text{a}, \text{rose}),\; (\text{is}, \text{a}, \text{rose}, \text{is}) \bigr\}.$$

## Resemblance and Containment

Given two documents $A$ and $B$ with shingle sets $S(A)$ and $S(B)$, their **resemblance** is defined by the **Jaccard similarity coefficient**:

$$r_w(A, B) = \frac{\lvert S(A) \cap S(B) \rvert}{\lvert S(A) \cup S(B) \rvert} \in [0, 1].$$

A related metric is **containment**, which measures how much of document $A$ appears inside $B$:

$$c_w(A, B) = \frac{\lvert S(A) \cap S(B) \rvert}{\lvert S(A) \rvert}.$$

## Properties and Trade-offs

- **Choice of $w$:** Small $w$ (e.g., $w = 1$ or $2$) captures shared vocabulary but ignores word order and produces false positives on unrelated texts. Larger $w$ (typically $w \in [5, 10]$ for web documents) captures phrasing and local structure while remaining tolerant to localized edits.
- **Complexity:** Extracting a $w$-shingling from a document of $n$ tokens takes $O(n \cdot w)$ time (or $O(n)$ expected time using a rolling hash over tokens).
- **Scaling with MinHash:** Directly comparing large shingle sets across millions of documents is prohibitive; in practice, shingles are hashed to integers and compressed into fixed-size **MinHash** signatures to estimate $r_w(A, B)$ in $O(1)$ space per document.

## C# Implementation

```csharp
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public static class WShingling
{
    public static string[] Tokenize(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return Array.Empty<string>();

        var matches = Regex.Matches(text.ToLowerInvariant(), @"\p{L}+|\p{N}+");
        var tokens = new string[matches.Count];
        for (int i = 0; i < matches.Count; i++)
        {
            tokens[i] = matches[i].Value;
        }
        return tokens;
    }

    public static HashSet<string> ExtractShingles(IReadOnlyList<string> tokens, int w)
    {
        if (w <= 0)
            throw new ArgumentOutOfRangeException(nameof(w));

        var shingles = new HashSet<string>(StringComparer.Ordinal);
        if (tokens.Count < w)
            return shingles;

        for (int i = 0; i <= tokens.Count - w; i++)
        {
            shingles.Add(string.Join('\u001F', GetSlice(tokens, i, w)));
        }
        return shingles;
    }

    public static double JaccardResemblance(
        IReadOnlySet<string> a,
        IReadOnlySet<string> b)
    {
        if (a.Count == 0 && b.Count == 0)
            return 1.0;

        int intersection = 0;
        var (smaller, larger) = a.Count <= b.Count ? (a, b) : (b, a);
        foreach (string shingle in smaller)
        {
            if (larger.Contains(shingle))
                intersection++;
        }

        int union = a.Count + b.Count - intersection;
        return union == 0 ? 0.0 : (double)intersection / union;
    }

    public static double Containment(
        IReadOnlySet<string> subsetCandidate,
        IReadOnlySet<string> supersetCandidate)
    {
        if (subsetCandidate.Count == 0)
            return 0.0;

        int intersection = 0;
        foreach (string shingle in subsetCandidate)
        {
            if (supersetCandidate.Contains(shingle))
                intersection++;
        }
        return (double)intersection / subsetCandidate.Count;
    }

    private static string[] GetSlice(IReadOnlyList<string> tokens, int start, int length)
    {
        var slice = new string[length];
        for (int i = 0; i < length; i++)
            slice[i] = tokens[start + i];
        return slice;
    }
}
```

## Related Guide

- [Data Structures Algorithms]({{< relref "searching-trees-and-data-structures" >}})
