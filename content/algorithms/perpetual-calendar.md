---
title: "Perpetual calendar"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "Perpetual calendar algorithms compute the day of the week for any Gregorian or Julian date using modular arithmetic and calendar cycles."
tags: ["Algorithms", "Foundations"]
keywords: ["Perpetual calendar", "Algorithms", "Foundations"]
cover:
    image: "algorithms/covers/perpetual-calendar.png"
    alt: "Perpetual calendar algorithm thumbnail"
---

A **perpetual calendar** determines the day of the week for any given date across a wide span of years. In the Gregorian calendar, every year matches one of **14 canonical calendars**: 7 starting weekdays for common years (365 days) and 7 starting weekdays for leap years (366 days).

## Calendar Structure and Cycles

{{< algo-sim algo="perpetual-calendar" family="numerical" gif="../../algorithms/gifs/perpetual-calendar.gif" alt="Step-by-step visualization of Perpetual calendar" >}}

The Gregorian calendar repeats its exact weekday-to-date mapping every **400 years**:
- A 400-year cycle contains $303$ common years and $97$ leap years (years divisible by $4$, excluding century years not divisible by $400$).
- Total days per cycle:

$$303 \times 365 + 97 \times 366 = 146{,}097 \text{ days} = 20{,}871 \times 7 \text{ days}$$

Because $146{,}097$ is divisible by $7$, the weekday pattern repeats identically every 400 years.

## Zeller's Congruence

To compute the weekday directly in $O(1)$ arithmetic without lookup tables, **Zeller's congruence** shifts January and February to months $13$ and $14$ of the previous year so that the variable-length February sits at the end of the year, leaving March through January with a regular 5-month pattern ($31, 30, 31, 30, 31$).

For a Gregorian date with day $q$, adjusted month $m \in \{3, \dots, 14\}$, year-of-century $K = Y \bmod 100$, and zero-based century $J = \lfloor Y / 100 \rfloor$:

$$h = \left( q + \left\lfloor \frac{13(m + 1)}{5} \right\rfloor + K + \left\lfloor \frac{K}{4} \right\rfloor + \left\lfloor \frac{J}{4} \right\rfloor - 2J \right) \bmod 7$$

where $h = 0$ corresponds to Saturday, $1$ to Sunday, through $6$ to Friday. (In code, add a large multiple of $7$ before `% 7` to avoid negative remainders.)

## Complexity

| Metric | Complexity |
| :--- | :--- |
| Time | $O(1)$ |
| Space | $O(1)$ |

Perpetual calendar formulas are constant-time and require no external tables, though table-based variants (such as Dominical-letter tables) remain popular for mental calculation. Note that perpetual calendars cover fixed solar dates and do not by themselves compute moveable lunar/solar feasts such as Easter (*computus*).

## C# Implementation

```csharp
using System;

public static class PerpetualCalendar
{
    private static readonly string[] DayNames =
    {
        "Saturday", "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday"
    };

    public static bool IsGregorianLeapYear(int year) =>
        (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);

    /// <summary>
    /// Computes the day of the week using Zeller's congruence for any Gregorian date.
    /// </summary>
    public static DayOfWeek GetDayOfWeek(int year, int month, int day)
    {
        int y = year;
        int m = month;
        if (m < 3)
        {
            m += 12;
            y -= 1;
        }

        int k = y % 100;
        int j = y / 100;

        int h = (day + (13 * (m + 1)) / 5 + k + k / 4 + j / 4 + 5 * j) % 7;
        // Zeller: 0=Saturday, 1=Sunday, ..., 6=Friday -> .NET DayOfWeek: 0=Sunday..6=Saturday
        return (DayOfWeek)((h + 6) % 7);
    }

    public static int DaysInMonth(int year, int month) => month switch
    {
        1 or 3 or 5 or 7 or 8 or 10 or 12 => 31,
        4 or 6 or 9 or 11 => 30,
        2 => IsGregorianLeapYear(year) ? 29 : 28,
        _ => throw new ArgumentOutOfRangeException(nameof(month))
    };

    public static void Main()
    {
        (int y, int m, int d)[] dates =
        {
            (1776, 7, 4),
            (2000, 2, 29),
            (2026, 12, 19)
        };

        foreach (var (y, m, d) in dates)
        {
            DayOfWeek dow = GetDayOfWeek(y, m, d);
            string leap = IsGregorianLeapYear(y) ? "leap" : "common";
            Console.WriteLine($"{y:D4}-{m:D2}-{d:D2} ({leap}): {dow}");
        }
    }
}
```

## Related Guide

- [Foundations Algorithms]({{< relref "paradigms-and-foundations" >}})
