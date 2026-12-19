---
title: "Luhn algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Mod-10 check-digit validation used in credit cards, IMEI numbers, and identification codes, with a C# validator and generator."
tags: ["Algorithms", "Data Structures", "Validation"]
keywords: ["Luhn algorithm", "Mod 10", "Checksum", "Credit card validation", "C#"]
cover:
    image: "algorithms/covers/luhn-algorithm.png"
    alt: "Luhn algorithm algorithm thumbnail"
---

The **Luhn algorithm** (Hans Peter Luhn, 1954), also known as the **mod-10** algorithm, is a simple check-digit formula used to detect accidental transcription errors in identification numbers such as payment card PANs, IMEI numbers, and national IDs.

## How It Works

{{< algo-sim algo="luhn-algorithm" family="numerical" gif="../../algorithms/gifs/luhn-algorithm.gif" alt="Step-by-step visualization of Luhn algorithm" >}}

1. Starting from the **rightmost** digit (the check digit) and moving left, double every **second** digit.
2. If doubling a digit produces a number $> 9$, subtract $9$ (equivalently, sum its two digits).
3. Sum all resulting digits. The number is valid if and only if $\text{sum} \equiv 0 \pmod{10}$.

- **Detects**: All single-digit errors and almost all transpositions of adjacent digits (except `09` ↔ `90`).
- **Time / Space**: $O(n)$ time, $O(1)$ space. (Note: Luhn detects accidental typos; it is not a cryptographic integrity check.)

## C# Implementation

```csharp
using System;

public static class LuhnAlgorithm
{
    public static bool IsValid(ReadOnlySpan<char> number)
    {
        int sum = 0;
        bool doubleDigit = false;

        for (int i = number.Length - 1; i >= 0; i--)
        {
            char c = number[i];
            if (c is ' ' or '-') continue;
            if (c < '0' || c > '9') return false;

            int d = c - '0';
            if (doubleDigit)
            {
                d *= 2;
                if (d > 9) d -= 9;
            }

            sum += d;
            doubleDigit = !doubleDigit;
        }

        return sum % 10 == 0;
    }

    public static char ComputeCheckDigit(ReadOnlySpan<char> payloadWithoutCheckDigit)
    {
        int sum = 0;
        bool doubleDigit = true; // Next rightmost digit before check digit

        for (int i = payloadWithoutCheckDigit.Length - 1; i >= 0; i--)
        {
            char c = payloadWithoutCheckDigit[i];
            if (c is ' ' or '-') continue;

            int d = c - '0';
            if (doubleDigit)
            {
                d *= 2;
                if (d > 9) d -= 9;
            }

            sum += d;
            doubleDigit = !doubleDigit;
        }

        int check = (10 - (sum % 10)) % 10;
        return (char)('0' + check);
    }
}
```

## Related Guide

- [Data Structures & Validation]({{< relref "searching-trees-and-data-structures" >}})
