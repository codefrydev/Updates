---
title: "Lucas–Kanade method"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A differential least-squares method for estimating local optical flow between consecutive image frames."
tags: ["Algorithms", "Numerical"]
keywords: ["Lucas–Kanade method", "Optical flow", "Computer vision", "Structure tensor", "Algorithms", "Numerical"]
cover:
    image: "algorithms/covers/lucas-kanade-method.png"
    alt: "Lucas–Kanade method algorithm thumbnail"
---

The **Lucas–Kanade method** is a differential optical flow algorithm that estimates the 2D motion vector $\mathbf{v} = (V_x, V_y)^T$ between two consecutive image frames. Because the single-pixel optical flow equation is underdetermined (the *aperture problem*), Lucas–Kanade assumes that the flow is locally constant across a small neighborhood $W$ and solves the resulting overdetermined system by weighted least squares.

## Mathematical Formulation

{{< algo-sim algo="lucas-kanade-method" family="numerical" gif="../../algorithms/gifs/lucas-kanade-method.gif" alt="Step-by-step visualization of Lucas–Kanade method" >}}

### Brightness Constancy and Linearization

Assuming pixel intensities remain constant over a small displacement $(\Delta x, \Delta y)$ in time $\Delta t$:

$$I(x + \Delta x, y + \Delta y, t + \Delta t) = I(x, y, t)$$

A first-order Taylor expansion yields the **optical flow constraint**:

$$I_x V_x + I_y V_y + I_t = 0$$

where $I_x, I_y$ are spatial image gradients and $I_t$ is the temporal derivative.

### Local Least-Squares System

For $n$ pixels $q_1, \dots, q_n$ inside a window centered at $p$ with diagonal weight matrix $W = \operatorname{diag}(w_1, \dots, w_n)$ (typically Gaussian weights), we obtain $A \mathbf{v} = \mathbf{b}$:

$$A = \begin{pmatrix} I_x(q_1) & I_y(q_1) \cr \vdots & \vdots \cr I_x(q_n) & I_y(q_n) \end{pmatrix}, \qquad \mathbf{b} = \begin{pmatrix} -I_t(q_1) \cr \vdots \cr -I_t(q_n) \end{pmatrix}$$

The weighted least-squares normal equations $(A^T W A)\mathbf{v} = A^T W \mathbf{b}$ give a $2 \times 2$ linear system:

$$\begin{pmatrix} \sum_i w_i I_x(q_i)^2 & \sum_i w_i I_x(q_i) I_y(q_i) \cr \sum_i w_i I_x(q_i) I_y(q_i) & \sum_i w_i I_y(q_i)^2 \end{pmatrix} \begin{pmatrix} V_x \cr V_y \end{pmatrix} = \begin{pmatrix} -\sum_i w_i I_x(q_i) I_t(q_i) \cr -\sum_i w_i I_y(q_i) I_t(q_i) \end{pmatrix}$$

The $2 \times 2$ matrix $M = A^T W A$ is the **structure tensor** (second-moment matrix) at $p$.

## Solvability and Assumptions

Let $\lambda_1 \ge \lambda_2 \ge 0$ be the eigenvalues of the structure tensor $M$:

- **Flat region** ($\lambda_1, \lambda_2 \approx 0$): $M$ is near-singular; no motion can be reliably inferred.
- **Edge** ($\lambda_1 \gg \lambda_2 \approx 0$): Only the component of motion perpendicular to the edge is observable (aperture problem).
- **Corner / Textured patch** ($\lambda_1 \ge \lambda_2 > \tau$): $M$ is well-conditioned and invertible, making the flow estimate reliable (the Shi–Tomasi / Harris corner criterion).

To handle displacements larger than $1$ pixel, **pyramidal Lucas–Kanade** (the basis of the KLT tracker) computes coarse flow on downsampled image pyramids and iteratively refines the estimate at finer scales.

## C# Implementation

The following C# implementation computes dense Lucas–Kanade optical flow between two grayscale frames using central-difference gradients and a $3 \times 3$ (or configurable) window.

```csharp
using System;

public static class LucasKanadeOpticalFlow
{
    public static (double[,] Vx, double[,] Vy) Estimate(
        double[,] frame1,
        double[,] frame2,
        int windowRadius = 2,
        double minEigenThreshold = 1e-4)
    {
        int height = frame1.GetLength(0);
        int width = frame1.GetLength(1);

        double[,] ix = new double[height, width];
        double[,] iy = new double[height, width];
        double[,] it = new double[height, width];

        for (int y = 1; y < height - 1; y++)
        {
            for (int x = 1; x < width - 1; x++)
            {
                ix[y, x] = 0.25 * (
                    (frame1[y, x + 1] - frame1[y, x - 1]) +
                    (frame2[y, x + 1] - frame2[y, x - 1]));
                iy[y, x] = 0.25 * (
                    (frame1[y + 1, x] - frame1[y - 1, x]) +
                    (frame2[y + 1, x] - frame2[y - 1, x]));
                it[y, x] = frame2[y, x] - frame1[y, x];
            }
        }

        double[,] vx = new double[height, width];
        double[,] vy = new double[height, width];

        for (int y = windowRadius; y < height - windowRadius; y++)
        {
            for (int x = windowRadius; x < width - windowRadius; x++)
            {
                double sxx = 0.0, syy = 0.0, sxy = 0.0;
                double sxt = 0.0, syt = 0.0;

                for (int wy = -windowRadius; wy <= windowRadius; wy++)
                {
                    for (int wx = -windowRadius; wx <= windowRadius; wx++)
                    {
                        double gx = ix[y + wy, x + wx];
                        double gy = iy[y + wy, x + wx];
                        double gt = it[y + wy, x + wx];

                        sxx += gx * gx;
                        syy += gy * gy;
                        sxy += gx * gy;
                        sxt += gx * gt;
                        syt += gy * gt;
                    }
                }

                // Check smaller eigenvalue of 2x2 structure tensor for invertibility.
                double trace = sxx + syy;
                double det = sxx * syy - sxy * sxy;
                double disc = Math.Sqrt(Math.Max(0.0, trace * trace - 4.0 * det));
                double lambdaMin = 0.5 * (trace - disc);

                if (lambdaMin > minEigenThreshold && Math.Abs(det) > 1e-12)
                {
                    vx[y, x] = (-syy * sxt + sxy * syt) / det;
                    vy[y, x] = (sxy * sxt - sxx * syt) / det;
                }
            }
        }

        return (vx, vy);
    }
}
```

## Related Guide

- [Numerical Algorithms]({{< relref "numerical-signal-and-vision" >}})
