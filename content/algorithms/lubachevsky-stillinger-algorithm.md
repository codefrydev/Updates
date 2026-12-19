---
title: "Lubachevsky–Stillinger algorithm"
author: "Codefrydev"
date: 2026-12-19
lastmod: 2026-12-19
description: "An event-driven molecular dynamics algorithm for compressing hard-sphere packings to a jammed state."
tags: ["Algorithms", "Numerical"]
keywords: ["Lubachevsky–Stillinger algorithm", "Hard sphere packing", "Event-driven simulation", "Algorithms", "Numerical"]
cover:
    image: "algorithms/covers/lubachevsky-stillinger-algorithm.png"
    alt: "Lubachevsky–Stillinger algorithm algorithm thumbnail"
---

The **Lubachevsky–Stillinger (LS) algorithm** is an event-driven molecular dynamics (EDMD) procedure for generating dense, jammed packings of hard disks (2D) or hard spheres (3D). Proposed by Boris D. Lubachevsky and Frank H. Stillinger, it simulates elastic collisions among particles whose radii grow linearly with time inside a fixed (typically periodic) container until the packing reaches mechanical arrest.

## How the Algorithm Works

{{< algo-sim algo="lubachevsky-stillinger-algorithm" family="numerical" gif="../../algorithms/gifs/lubachevsky-stillinger-algorithm.gif" alt="Step-by-step visualization of Lubachevsky–Stillinger algorithm" >}}

Rather than advancing the system in small fixed time steps $\Delta t$, the LS algorithm jumps directly from one collision event to the next:

1. **Linear Particle Growth**: Each particle $i$ starts with radius $r_i(0)$ and grows at rate $\gamma_i > 0$:

   $$r_i(t) = r_i(0) + \gamma_i t$$

2. **Analytical Collision Prediction**: For two particles $i$ and $j$ with current relative position $\Delta \mathbf{x} = \mathbf{x}_i - \mathbf{x}_j$, relative velocity $\Delta \mathbf{v} = \mathbf{v}_i - \mathbf{v}_j$, and combined radius $s(t) = s_0 + \dot{s}\, t$ (where $s_0 = r_i(t_0) + r_j(t_0)$ and $\dot{s} = \gamma_i + \gamma_j$), a collision occurs at the smallest $t_{\text{col}} > 0$ satisfying:

   $$\lVert \Delta \mathbf{x} + \Delta \mathbf{v}\, t \rVert^2 = (s_0 + \dot{s}\, t)^2$$

   Expanding gives the quadratic equation $a t^2 + 2 b t + c = 0$, where:

   $$\begin{aligned} a &= \lVert \Delta \mathbf{v} \rVert^2 - \dot{s}^2 \cr b &= \Delta \mathbf{x} \cdot \Delta \mathbf{v} - s_0 \dot{s} \cr c &= \lVert \Delta \mathbf{x} \rVert^2 - s_0^2 \end{aligned}$$

   Because particles are non-overlapping at $t_0$ ($c \ge 0$), a future collision exists if $b < 0$ and $\Delta = b^2 - a c \ge 0$ (or if $a < 0$, meaning expansion outpaces separation), yielding:

   $$t_{\text{col}} = \frac{-b - \sqrt{b^2 - a c}}{a}$$

3. **Event Scheduling**: Each particle tracks a committed past state and a tentative next collision event in a min-heap ordered by event time. When the earliest event $(i, j)$ is popped and validated (neither particle has collided since the event was scheduled), both particles are advanced to $t$, their velocities are updated via elastic impulse (including the outward radial growth velocity $\dot{s}$), and new collision times are scheduled for $i$ and $j$.

4. **Termination**: As the packing fraction $\phi$ approaches jamming, the mean free time between collisions drops rapidly. Simulation stops when the inter-collision time falls below a numerical tolerance or a target packing density is reached.

## Physical Phenomena and Trade-offs

- **Growth Rate $\gamma$**: Fast growth produces disordered, lower-density **random close packings** (RCP), while slow growth allows crystallization into denser ordered lattices (e.g., hexagonal close packing in 2D).
- **Rattlers**: Even in a jammed configuration, a small fraction of particles remain unconstrained inside local cages formed by jammed neighbors; these *rattlers* exhibit lower collision rates than the jammed backbone.
- **Numerical Stalling**: Near jamming, collision rates diverge; finite floating-point precision requires a small overlap/time tolerance to prevent infinite zero-time collision loops.
- **Complexity**: With spatial cell partitioning, each event updates $O(1)$ neighbors in $O(\log N)$ heap time, scaling smoothly to tens of thousands of spheres.

## C# Implementation

The following C# implementation simulates 2D hard-disk compression in a unit periodic box using event-driven collision scheduling.

```csharp
using System;
using System.Collections.Generic;

public sealed class LubachevskyStillinger2D
{
    private struct Particle
    {
        public double X, Y;
        public double Vx, Vy;
        public double Radius;
        public double LastUpdateTime;
        public int Version;
    }

    private readonly record struct CollisionEvent(double Time, int A, int B, int VersionA, int VersionB);

    private readonly Particle[] _particles;
    private readonly double _growthRate;
    private readonly PriorityQueue<CollisionEvent, double> _events = new();
    private double _time;

    public LubachevskyStillinger2D(int count, double initialRadius, double growthRate, int seed = 42)
    {
        _growthRate = growthRate;
        _particles = new Particle[count];
        var rng = new Random(seed);

        int grid = (int)Math.Ceiling(Math.Sqrt(count));
        double spacing = 1.0 / grid;

        for (int i = 0; i < count; i++)
        {
            double cx = (i % grid + 0.5) * spacing;
            double cy = (i / grid + 0.5) * spacing;
            double angle = rng.NextDouble() * 2.0 * Math.PI;
            _particles[i] = new Particle
            {
                X = cx,
                Y = cy,
                Vx = Math.Cos(angle) * 0.5,
                Vy = Math.Sin(angle) * 0.5,
                Radius = initialRadius,
                LastUpdateTime = 0.0,
                Version = 0
            };
        }

        for (int i = 0; i < count; i++)
        {
            ScheduleAllFor(i);
        }
    }

    public double PackingFraction
    {
        get
        {
            double area = 0.0;
            for (int i = 0; i < _particles.Length; i++)
            {
                double r = _particles[i].Radius + _growthRate * (_time - _particles[i].LastUpdateTime);
                area += Math.PI * r * r;
            }
            return area;
        }
    }

    public void Run(int maxEvents, double minDeltaT = 1e-12)
    {
        int processed = 0;
        while (processed < maxEvents && _events.Count > 0)
        {
            CollisionEvent ev = _events.Dequeue();
            if (ev.VersionA != _particles[ev.A].Version || ev.VersionB != _particles[ev.B].Version)
            {
                continue;
            }

            if (ev.Time - _time < minDeltaT && processed > _particles.Length)
            {
                break;
            }

            _time = ev.Time;
            AdvanceParticle(ev.A, _time);
            AdvanceParticle(ev.B, _time);
            ResolveCollision(ev.A, ev.B);

            _particles[ev.A].Version++;
            _particles[ev.B].Version++;
            ScheduleAllFor(ev.A);
            ScheduleAllFor(ev.B);
            processed++;
        }
    }

    private void AdvanceParticle(int i, double targetTime)
    {
        double dt = targetTime - _particles[i].LastUpdateTime;
        _particles[i].X = Wrap(_particles[i].X + _particles[i].Vx * dt);
        _particles[i].Y = Wrap(_particles[i].Y + _particles[i].Vy * dt);
        _particles[i].Radius += _growthRate * dt;
        _particles[i].LastUpdateTime = targetTime;
    }

    private void ResolveCollision(int i, int j)
    {
        double dx = MinImage(_particles[i].X - _particles[j].X);
        double dy = MinImage(_particles[i].Y - _particles[j].Y);
        double dist = Math.Sqrt(dx * dx + dy * dy);
        if (dist <= 0.0)
        {
            return;
        }

        double nx = dx / dist;
        double ny = dy / dist;

        double dvx = _particles[i].Vx - _particles[j].Vx;
        double dvy = _particles[i].Vy - _particles[j].Vy;
        double vn = dvx * nx + dvy * ny;
        double sDot = 2.0 * _growthRate;

        // Equal-mass elastic collision with radial growth contribution.
        double impulse = vn - sDot;
        _particles[i].Vx -= impulse * nx;
        _particles[i].Vy -= impulse * ny;
        _particles[j].Vx += impulse * nx;
        _particles[j].Vy += impulse * ny;
    }

    private void ScheduleAllFor(int i)
    {
        for (int j = 0; j < _particles.Length; j++)
        {
            if (i == j)
            {
                continue;
            }

            double dt = PredictCollision(i, j);
            if (!double.IsPositiveInfinity(dt))
            {
                double t = _time + dt;
                _events.Enqueue(
                    new CollisionEvent(t, i, j, _particles[i].Version, _particles[j].Version),
                    t);
            }
        }
    }

    private double PredictCollision(int i, int j)
    {
        double dtI = _time - _particles[i].LastUpdateTime;
        double dtJ = _time - _particles[j].LastUpdateTime;

        double xi = Wrap(_particles[i].X + _particles[i].Vx * dtI);
        double yi = Wrap(_particles[i].Y + _particles[i].Vy * dtI);
        double xj = Wrap(_particles[j].X + _particles[j].Vx * dtJ);
        double yj = Wrap(_particles[j].Y + _particles[j].Vy * dtJ);

        double dx = MinImage(xi - xj);
        double dy = MinImage(yi - yj);
        double dvx = _particles[i].Vx - _particles[j].Vx;
        double dvy = _particles[i].Vy - _particles[j].Vy;

        double s0 = (_particles[i].Radius + _growthRate * dtI) + (_particles[j].Radius + _growthRate * dtJ);
        double sDot = 2.0 * _growthRate;

        double a = dvx * dvx + dvy * dvy - sDot * sDot;
        double b = dx * dvx + dy * dvy - s0 * sDot;
        double c = dx * dx + dy * dy - s0 * s0;

        if (b >= 0.0 && a >= 0.0)
        {
            return double.PositiveInfinity;
        }

        double disc = b * b - a * c;
        if (disc < 0.0)
        {
            return double.PositiveInfinity;
        }

        double sqrtDisc = Math.Sqrt(disc);
        double t = a != 0.0 ? (-b - sqrtDisc) / a : -c / (2.0 * b);
        return t > 0.0 ? t : double.PositiveInfinity;
    }

    private static double Wrap(double v) => v - Math.Floor(v);
    private static double MinImage(double d) => d - Math.Round(d);
}
```

## Related Guide

- [Numerical Algorithms]({{< relref "numerical-signal-and-vision" >}})
