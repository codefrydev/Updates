---
title: "Viola–Jones object detection framework"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "A real-time object detection framework combining Haar-like features, integral images, AdaBoost feature selection, and an attentional cascade."
tags: ["Algorithms", "Numerical"]
keywords: ["Viola–Jones object detection framework", "Algorithms", "Numerical"]
cover:
    image: "algorithms/covers/viola-jones-object-detection-framework.png"
    alt: "Viola–Jones object detection framework algorithm thumbnail"
---

The **Viola–Jones object detection framework** (2001) is a classical machine learning architecture for real-time object detection—most famously frontal face detection. It achieves high detection speed by combining four key ideas: **Haar-like rectangular features**, an **integral image** for $O(1)$ feature evaluation, **AdaBoost** to select and weight discriminative weak classifiers, and an **attentional cascade** that rapidly rejects background sub-windows.

## Core Components

{{< algo-sim algo="viola-jones-object-detection-framework" family="numerical" gif="../../algorithms/gifs/viola-jones-object-detection-framework.gif" alt="Step-by-step visualization of Viola–Jones object detection framework" >}}

### 1. Integral Image (Summed-Area Table)

Given a grayscale image $I(x, y)$, its integral image $ii(x, y)$ stores the cumulative sum of pixel intensities above and to the left of $(x, y)$:

$$ii(x, y) = \sum_{x' \le x,\, y' \le y} I(x', y').$$

Using $ii$, the sum of pixel intensities inside any axis-aligned rectangle $[x_1, x_2] \times [y_1, y_2]$ is computed in **four array lookups** ($O(1)$ time, independent of rectangle size):

$$\text{Sum}(x_1, y_1, x_2, y_2) = ii(x_2, y_2) - ii(x_1 - 1, y_2) - ii(x_2, y_1 - 1) + ii(x_1 - 1, y_1 - 1).$$

### 2. Haar-like Features

A Haar-like feature computes the weighted difference between the pixel sums of adjacent rectangular regions (e.g., two-rectangle horizontal/vertical edge features, three-rectangle line features, or four-rectangle diagonal features). For example, in frontal faces, the eye region is typically darker than the upper cheeks, and the nose bridge is brighter than the eyes.

### 3. AdaBoost Feature Selection

A $24 \times 24$ detection window contains over $160{,}000$ possible Haar-like features. Modified **AdaBoost** selects a small subset of $M$ informative features and combines their threshold weak classifiers $h_j(\mathbf{x})$ into a strong classifier:

$$h_j(\mathbf{x}) = \begin{cases} 1 & \text{if } p_j f_j(\mathbf{x}) < p_j \theta_j \cr 0 & \text{otherwise} \end{cases}, \qquad H(\mathbf{x}) = \begin{cases} 1 & \text{if } \sum_{j=1}^{M} \alpha_j h_j(\mathbf{x}) \ge \frac{1}{2}\sum_{j=1}^{M} \alpha_j \cr 0 & \text{otherwise} \end{cases}$$

where $f_j(\mathbf{x})$ is the feature value, $\theta_j$ is the learned threshold, $p_j \in \{-1, +1\}$ is the polarity, and $\alpha_j$ is the stage weight inversely related to the weak classifier's weighted error.

### 4. Attentional Cascade

In a typical image, fewer than $0.01\%$ of sliding sub-windows contain a face. Rather than running a single large strong classifier everywhere, Viola–Jones arranges strong classifiers into a **cascade** of $K$ stages of increasing complexity:

- Early stages use very few features (e.g., 2 features) to reject ~50–60% of negative windows while passing nearly 100% of positive windows.
- Later stages evaluate progressively harder candidates that survived earlier stages.
- Any window rejected at stage $i$ is immediately discarded.

If stage $i$ has false-positive rate $f_i$ and detection rate $d_i$, the overall cascade rates are:

$$F = \prod_{i=1}^{K} f_i, \qquad D = \prod_{i=1}^{K} d_i.$$

For example, a 32-stage cascade with $f_i \approx 0.65$ and $d_i \approx 0.997$ achieves $F \approx 10^{-6}$ and $D \approx 0.90$.

## Complexity and Trade-offs

- **Inference Time:** $O(1)$ per Haar feature via the integral image; average cost per window is dominated by the first few cascade stages.
- **Model Size:** Compact (~50k parameters), suitable for low-power or CPU-only devices.
- **Limitations:** Sensitive to out-of-plane rotation, severe occlusion, and extreme lighting changes compared to modern convolutional neural networks (CNNs).

## C# Implementation

```csharp
using System;
using System.Collections.Generic;

public sealed class IntegralImage
{
    private readonly long[,] _ii;
    public int Width { get; }
    public int Height { get; }

    public IntegralImage(byte[,] grayscale)
    {
        Height = grayscale.GetLength(0);
        Width = grayscale.GetLength(1);
        _ii = new long[Height + 1, Width + 1];

        for (int y = 1; y <= Height; y++)
        {
            long rowSum = 0;
            for (int x = 1; x <= Width; x++)
            {
                rowSum += grayscale[y - 1, x - 1];
                _ii[y, x] = _ii[y - 1, x] + rowSum;
            }
        }
    }

    /// <summary>
    /// Returns the sum of pixels in [x, x + w) x [y, y + h) in O(1) time.
    /// </summary>
    public long RectSum(int x, int y, int w, int h)
    {
        int x1 = x, y1 = y;
        int x2 = x + w, y2 = y + h;
        return _ii[y2, x2] - _ii[y1, x2] - _ii[y2, x1] + _ii[y1, x1];
    }
}

public readonly record struct WeightedRect(int X, int Y, int Width, int Height, double Weight);

public sealed class HaarWeakClassifier
{
    public WeightedRect[] Rects { get; }
    public double Threshold { get; }
    public int Polarity { get; } // +1 or -1
    public double Alpha { get; }

    public HaarWeakClassifier(WeightedRect[] rects, double threshold, int polarity, double alpha)
    {
        Rects = rects;
        Threshold = threshold;
        Polarity = polarity;
        Alpha = alpha;
    }

    public int Evaluate(IntegralImage ii, int offsetX, int offsetY, double scale = 1.0)
    {
        double featureValue = 0.0;
        foreach (var r in Rects)
        {
            int rx = offsetX + (int)Math.Round(r.X * scale);
            int ry = offsetY + (int)Math.Round(r.Y * scale);
            int rw = Math.Max(1, (int)Math.Round(r.Width * scale));
            int rh = Math.Max(1, (int)Math.Round(r.Height * scale));
            featureValue += r.Weight * ii.RectSum(rx, ry, rw, rh);
        }

        double invArea = 1.0 / (scale * scale);
        return Polarity * featureValue * invArea < Polarity * Threshold ? 1 : 0;
    }
}

public sealed class CascadeStage
{
    public IReadOnlyList<HaarWeakClassifier> WeakClassifiers { get; }
    public double StageThreshold { get; }

    public CascadeStage(IReadOnlyList<HaarWeakClassifier> weakClassifiers, double stageThreshold)
    {
        WeakClassifiers = weakClassifiers;
        StageThreshold = stageThreshold;
    }

    public bool Passes(IntegralImage ii, int offsetX, int offsetY, double scale)
    {
        double sum = 0.0;
        foreach (var weak in WeakClassifiers)
        {
            sum += weak.Alpha * weak.Evaluate(ii, offsetX, offsetY, scale);
        }
        return sum >= StageThreshold;
    }
}

public sealed class HaarCascadeDetector
{
    private readonly IReadOnlyList<CascadeStage> _stages;
    private readonly int _baseSize;

    public HaarCascadeDetector(IReadOnlyList<CascadeStage> stages, int baseWindowSize = 24)
    {
        _stages = stages;
        _baseSize = baseWindowSize;
    }

    public bool IsMatch(IntegralImage ii, int x, int y, double scale = 1.0)
    {
        foreach (var stage in _stages)
        {
            if (!stage.Passes(ii, x, y, scale))
                return false;
        }
        return true;
    }

    public List<(int X, int Y, int Size)> Detect(byte[,] image, double scaleFactor = 1.25, int step = 2)
    {
        var ii = new IntegralImage(image);
        var detections = new List<(int, int, int)>();

        for (double scale = 1.0; ; scale *= scaleFactor)
        {
            int winSize = (int)Math.Round(_baseSize * scale);
            if (winSize > ii.Width || winSize > ii.Height)
                break;

            for (int y = 0; y <= ii.Height - winSize; y += step)
            {
                for (int x = 0; x <= ii.Width - winSize; x += step)
                {
                    if (IsMatch(ii, x, y, scale))
                        detections.Add((x, y, winSize));
                }
            }
        }
        return detections;
    }
}
```

## Related Guide

- [Numerical Algorithms]({{< relref "numerical-signal-and-vision" >}})
