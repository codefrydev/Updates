---
title: "Risch algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A symbolic integration decision procedure that determines whether an elementary function has an elementary antiderivative and computes it."
tags: ["Algorithms", "Numerical"]
keywords: ["Risch algorithm", "Algorithms", "Numerical"]
cover:
    image: "algorithms/covers/risch-algorithm.png"
    alt: "Risch algorithm algorithm thumbnail"
---

The **Risch algorithm**, developed by Robert Henry Risch in 1968, is a symbolic computation method for **indefinite integration**. Given an elementary function $f(x)$—built from rational functions, radicals, exponentials, logarithms, and trigonometric functions—it decides whether $f(x)$ has an elementary antiderivative and, when one exists, constructs it algebraically.

Unlike heuristic table-lookup integrators, the Risch algorithm reformulates integration as a problem in **differential algebra** over towers of field extensions.

---

## Theoretical Foundation: Liouville's Theorem

{{< algo-sim algo="risch-algorithm" family="numerical" gif="../../algorithms/gifs/risch-algorithm.gif" alt="Step-by-step visualization of Risch algorithm" >}}

The algorithm rests on **Liouville's theorem** (1835) on elementary integrals. Let $(K, \prime)$ be a differential field of functions with constant subfield $C = \{c \in K : c' = 0\}$. If $f \in K$ has an antiderivative $g$ in some elementary extension of $K$, then $g$ must have the form:

$$g = v + \sum_{i=1}^{m} c_i \ln(u_i)$$

where $v \in K$, $c_i$ are constants (possibly algebraic over $C$), and $u_i \in K$ (or a finite algebraic extension of $C$ adjoined to $K$).

Differentiating both sides yields:

$$f = v' + \sum_{i=1}^{m} c_i \frac{u_i'}{u_i}$$

The Risch algorithm systematically searches for $v$, $c_i$, and $u_i$ by building a tower of differential extensions $C = K_0 \subset K_1 \subset \dots \subset K_n$ containing $f$ and reducing the integration problem step by step from the top extension $K_n$ down to $K_0$.

---

## How the Algorithm Works

### 1. Rational Function Base Case ($K_0 = C(x)$)

Every elementary integration reduces at its base to integrating a rational function $\frac{A(x)}{D(x)}$:
- **Polynomial division** extracts the polynomial part $P(x)$, which integrates trivially.
- **Hermite reduction** uses square-free factorization of $D(x) = \prod_{k=1}^m D_k(x)^k$ and the extended Euclidean algorithm to reduce all repeated factors ($k > 1$) into the rational part $v(x)$, leaving only a square-free denominator:

$$\int \frac{A}{D} \, dx = v(x) + \int \frac{B}{S} \, dx, \quad S \text{ square-free, } \deg(B) < \deg(S)$$

- **Rothstein–Trager / Lazard–Rioboo–Trager** computes the logarithmic part $\sum c_i \ln(u_i)$ using the resultant $\operatorname{Res}_x(S(x), B(x) - t S'(x))$ without needing to factor $S(x)$ completely over $\mathbb{C}$.

### 2. Transcendental Extensions

If $K_i = K_{i-1}(\theta)$ where $\theta$ is transcendental over $K_{i-1}$:
- **Logarithmic case** ($\theta = \ln u$, $\theta' = u'/u$): decomposes the integrand into a polynomial part in $\theta$ and a proper rational part, reducing to integration in $K_{i-1}$ plus linear differential equations.
- **Exponential case** ($\theta = \exp u$, $\theta' = u'\theta$): handles Laurent polynomials in $\theta$ and solves the **Risch differential equation**:

$$y' + f y = g, \quad f, g \in K_{i-1}$$

If any subproblem has no solution in the required field, the algorithm proves that **no elementary antiderivative exists** (for example, $\int e^{-x^2} \, dx$ or $\int \frac{\sin x}{x} \, dx$).

### 3. Algebraic Extensions & Decidability

For algebraic extensions (e.g., $\sqrt{x^4 + 10x^2 - 96x - 71}$), the algorithm uses divisor theory on algebraic curves.

A key caveat is the **constant problem**: the Risch algorithm requires testing whether arbitrary constant expressions equal zero (e.g., during polynomial division and Gaussian elimination). By **Richardson's theorem**, zero-equivalence is undecidable if arbitrary elementary constants and $|x|$ are allowed, making the full procedure a *semi-algorithm* in general, though it is a complete decision procedure over computable constant fields such as $\mathbb{Q}$.

---

## Practical Implementations

The complete Risch algorithm spans over 100 pages of case analysis, especially for mixed algebraic-transcendental towers. Computer algebra systems (FriCAS/Axiom, SymPy, Mathematica, Maple) implement:
- The full **transcendental Risch algorithm** (pioneered by Joel Moses in Macsyma).
- Partial or heuristic **algebraic extensions** (pioneered by James Davenport and Manuel Bronstein).
- Faster heuristic variants such as the **Risch–Norman algorithm** (1976).

---

## C# Implementation: Rational-Part Hermite Reduction

The snippet below implements the foundational base step of the Risch algorithm—**Hermite reduction** over $\mathbb{Q}[x]$—which extracts the rational part $v(x)$ of $\int \frac{A(x)}{D(x)} \, dx$ and leaves a square-free integrand $\frac{B(x)}{S(x)}$ ready for logarithmic integration.

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

public sealed class Poly
{
    public double[] Coeffs { get; } // Coeffs[i] is coefficient of x^i

    public Poly(params double[] coeffs)
    {
        int end = coeffs.Length - 1;
        while (end >= 0 && Math.Abs(coeffs[end]) < 1e-12) end--;
        Coeffs = end < 0 ? Array.Empty<double>() : coeffs[..(end + 1)];
    }

    public int Degree => Coeffs.Length - 1;
    public bool IsZero => Coeffs.Length == 0;
    public double Leading => IsZero ? 0.0 : Coeffs[^1];

    public Poly Derivative()
    {
        if (Degree <= 0) return new Poly();
        var d = new double[Degree];
        for (int i = 1; i <= Degree; i++) d[i - 1] = Coeffs[i] * i;
        return new Poly(d);
    }

    public static Poly operator +(Poly a, Poly b)
    {
        int n = Math.Max(a.Coeffs.Length, b.Coeffs.Length);
        var c = new double[n];
        for (int i = 0; i < n; i++)
            c[i] = (i < a.Coeffs.Length ? a.Coeffs[i] : 0) + (i < b.Coeffs.Length ? b.Coeffs[i] : 0);
        return new Poly(c);
    }

    public static Poly operator -(Poly a, Poly b)
    {
        int n = Math.Max(a.Coeffs.Length, b.Coeffs.Length);
        var c = new double[n];
        for (int i = 0; i < n; i++)
            c[i] = (i < a.Coeffs.Length ? a.Coeffs[i] : 0) - (i < b.Coeffs.Length ? b.Coeffs[i] : 0);
        return new Poly(c);
    }

    public static Poly operator *(Poly a, Poly b)
    {
        if (a.IsZero || b.IsZero) return new Poly();
        var c = new double[a.Degree + b.Degree + 1];
        for (int i = 0; i <= a.Degree; i++)
            for (int j = 0; j <= b.Degree; j++)
                c[i + j] += a.Coeffs[i] * b.Coeffs[j];
        return new Poly(c);
    }

    public static (Poly Q, Poly R) DivRem(Poly a, Poly b)
    {
        if (b.IsZero) throw new DivideByZeroException();
        var rem = (double[])a.Coeffs.Clone();
        int degB = b.Degree;
        if (a.Degree < degB) return (new Poly(), a);

        var q = new double[a.Degree - degB + 1];
        for (int k = a.Degree - degB; k >= 0; k--)
        {
            double factor = rem[k + degB] / b.Leading;
            q[k] = factor;
            for (int j = 0; j <= degB; j++)
                rem[k + j] -= factor * b.Coeffs[j];
        }
        return (new Poly(q), new Poly(rem));
    }

    public static (Poly Gcd, Poly S, Poly T) ExtendedGcd(Poly a, Poly b)
    {
        Poly oldR = a, r = b;
        Poly oldS = new(1), s = new();
        Poly oldT = new(), t = new(1);

        while (!r.IsZero)
        {
            var (q, rem) = DivRem(oldR, r);
            oldR = r; r = rem;
            (oldS, s) = (s, oldS - q * s);
            (oldT, t) = (t, oldT - q * t);
        }

        if (!oldR.IsZero)
        {
            double inv = 1.0 / oldR.Leading;
            oldR = Scale(oldR, inv);
            oldS = Scale(oldS, inv);
            oldT = Scale(oldT, inv);
        }
        return (oldR, oldS, oldT);
    }

    private static Poly Scale(Poly p, double c) =>
        new(p.Coeffs.Select(x => x * c).ToArray());

    public override string ToString()
    {
        if (IsZero) return "0";
        var terms = new List<string>();
        for (int i = Degree; i >= 0; i--)
        {
            double c = Coeffs[i];
            if (Math.Abs(c) < 1e-12) continue;
            terms.Add(i == 0 ? $"{c:G4}" : i == 1 ? $"{c:G4}*x" : $"{c:G4}*x^{i}");
        }
        return string.Join(" + ", terms);
    }
}

public static class RischRationalBase
{
    /// <summary>
    /// Performs Hermite reduction on A(x) / D(x) with deg(A) < deg(D).
    /// Returns the rational part (Num, Den) and the remaining square-free integrand (RemNum, SqFreeDen).
    /// </summary>
    public static (Poly RatNum, Poly RatDen, Poly RemNum, Poly SqFreeDen) HermiteReduce(Poly a, Poly d)
    {
        Poly ratNum = new();
        Poly ratDen = new(1);

        var (g, _, _) = Poly.ExtendedGcd(d, d.Derivative());
        Poly v = Poly.DivRem(d, g).Q; // Square-free part of D

        while (g.Degree > 0)
        {
            var (g2, _, _) = Poly.ExtendedGcd(g, g.Derivative());
            Poly u = Poly.DivRem(g, g2).Q;
            Poly vDivU = Poly.DivRem(v, u).Q;
            Poly w = new Poly(-1) * vDivU * u.Derivative();

            // Solve B * u' * (v/u) + C * u = A => B * (-w) + C * u = A
            var (_, s, t) = Poly.ExtendedGcd(w, u);
            Poly b = Poly.DivRem(s * a, u).R;
            Poly c = Poly.DivRem(a - b * w, u).Q;

            // Accumulate -b / g into rational part
            ratNum = ratNum * g - b * ratDen;
            ratDen = ratDen * g;

            a = c - b.Derivative() * vDivU;
            g = g2;
        }

        return (ratNum, ratDen, a, v);
    }
}
```

## Related Guide

- [Numerical Algorithms]({{< relref "numerical-signal-and-vision" >}})
