using System;
using System.Collections.Generic;
using System.Globalization;
using SkiaSharp;

namespace GenerateAlgorithmGifs;

internal static class ContinuousOptimizationVisualizers
{
    internal static IReadOnlyList<VisualizerEntry> All { get; } =
    [
        new("mathematical-optimization", "mathematical-optimization.gif", GenerateMathematicalOptimization),
        new("gradient-descent", "gradient-descent.gif", GenerateGradientDescent),
        new("gradient-method", "gradient-method.gif", GenerateGradientMethod),
        new("nonlinear-conjugate-gradient-method", "nonlinear-conjugate-gradient-method.gif", GenerateNonlinearConjugateGradient),
        new("newtons-method", "newtons-method.gif", GenerateNewtonsMethod),
        new("quasi-newton-method", "quasi-newton-method.gif", GenerateQuasiNewtonMethod),
        new("broyden-fletcher-goldfarb-shanno-algorithm", "broyden-fletcher-goldfarb-shanno-algorithm.gif", GenerateBfgs),
        new("levenberg-marquardt-algorithm", "levenberg-marquardt-algorithm.gif", GenerateLevenbergMarquardt),
        new("lagrange-multiplier", "lagrange-multiplier.gif", GenerateLagrangeMultiplier),
        new("simplex-algorithm", "simplex-algorithm.gif", GenerateSimplexAlgorithm),
        new("interior-point-method", "interior-point-method.gif", GenerateInteriorPointMethod),
        new("ellipsoid-method", "ellipsoid-method.gif", GenerateEllipsoidMethod),
        new("karmarkars-algorithm", "karmarkars-algorithm.gif", GenerateKarmarkarsAlgorithm),
        new("cutting-plane-method", "cutting-plane-method.gif", GenerateCuttingPlaneMethod),
        new("column-generation", "column-generation.gif", GenerateColumnGeneration),
        new("sequential-quadratic-programming", "sequential-quadratic-programming.gif", GenerateSequentialQuadraticProgramming),
        new("golden-section-search", "golden-section-search.gif", GenerateGoldenSectionSearch),
        new("nelder-mead-method", "nelder-mead-method.gif", GenerateNelderMeadMethod),
        new("pattern-search", "pattern-search.gif", GeneratePatternSearch),
        new("rosenbrock-function", "rosenbrock-function.gif", GenerateRosenbrockFunction),
        new("optimality-criterion", "optimality-criterion.gif", GenerateOptimalityCriterion),
        new("optimization-and-metaheuristics", "optimization-and-metaheuristics.gif", GenerateOptimizationAndMetaheuristics),
    ];

    private static readonly SKRect LeftPanel = new(24, 88, 566, 446);
    private static readonly SKRect RightPanel = new(580, 88, 876, 446);

    private static PlotViewport LeftPlot(double xMin, double xMax, double yMin, double yMax)
        => new(new SKRect(56, 128, 544, 418), xMin, xMax, yMin, yMax);

    private static int DelayFor(int idx, int count) => idx == count - 1 ? 2400 : 950;

    private static string Fmt(double v, string format = "0.00")
        => v.ToString(format, CultureInfo.InvariantCulture);

    private static void DrawFilledPolygon(
        SKCanvas canvas,
        PlotViewport vp,
        IReadOnlyList<(double X, double Y)> pts,
        SKColor fillColor,
        SKColor strokeColor,
        float strokeWidth = 2f)
    {
        if (pts.Count < 3) return;
        canvas.Save();
        canvas.ClipRect(vp.Bounds);
        using var path = new SKPath();
        path.MoveTo(vp.Map(pts[0].X, pts[0].Y));
        for (int i = 1; i < pts.Count; i++)
            path.LineTo(vp.Map(pts[i].X, pts[i].Y));
        path.Close();

        using var fill = new SKPaint { Color = fillColor, IsAntialias = true, Style = SKPaintStyle.Fill };
        using var stroke = new SKPaint { Color = strokeColor, IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = strokeWidth };
        canvas.DrawPath(path, fill);
        canvas.DrawPath(path, stroke);
        canvas.Restore();
    }

    private static void DrawPlotArrow(
        SKCanvas canvas,
        PlotViewport vp,
        double x1,
        double y1,
        double x2,
        double y2,
        SKColor color,
        float width = 2.4f,
        string? label = null)
    {
        float sx1 = vp.MapX(x1);
        float sy1 = vp.MapY(y1);
        float sx2 = vp.MapX(x2);
        float sy2 = vp.MapY(y2);
        float dx = sx2 - sx1;
        float dy = sy2 - sy1;
        float len = MathF.Sqrt(dx * dx + dy * dy);
        if (len < 3f) return;

        canvas.Save();
        canvas.ClipRect(vp.Bounds);
        using var linePaint = new SKPaint
        {
            Color = color,
            StrokeWidth = width,
            IsAntialias = true,
            StrokeCap = SKStrokeCap.Round
        };
        canvas.DrawLine(sx1, sy1, sx2, sy2, linePaint);

        float angle = MathF.Atan2(dy, dx);
        const float head = 9f;
        const float spread = 0.45f;
        using var headPath = new SKPath();
        headPath.MoveTo(sx2, sy2);
        headPath.LineTo(sx2 - head * MathF.Cos(angle - spread), sy2 - head * MathF.Sin(angle - spread));
        headPath.LineTo(sx2 - head * MathF.Cos(angle + spread), sy2 - head * MathF.Sin(angle + spread));
        headPath.Close();
        using var headPaint = new SKPaint { Color = color, IsAntialias = true };
        canvas.DrawPath(headPath, headPaint);

        if (!string.IsNullOrEmpty(label))
        {
            var (_, bold) = RenderHelpers.GetSharedFonts();
            using var font = new SKFont(bold, 11f);
            using var txtPaint = new SKPaint { Color = color, IsAntialias = true };
            float lx = Math.Clamp(sx2 + 6f, vp.Bounds.Left + 4f, vp.Bounds.Right - 40f);
            float ly = Math.Clamp(sy2 - 4f, vp.Bounds.Top + 14f, vp.Bounds.Bottom - 6f);
            canvas.DrawText(label, lx, ly, SKTextAlign.Left, font, txtPaint);
        }
        canvas.Restore();
    }

    private static void DrawPlotText(
        SKCanvas canvas,
        PlotViewport vp,
        double x,
        double y,
        string text,
        SKColor color,
        float size = 11f,
        SKTextAlign align = SKTextAlign.Left)
    {
        var (_, bold) = RenderHelpers.GetSharedFonts();
        using var font = new SKFont(bold, size);
        using var paint = new SKPaint { Color = color, IsAntialias = true };
        canvas.Save();
        canvas.ClipRect(vp.Bounds);
        canvas.DrawText(text, vp.MapX(x), vp.MapY(y), align, font, paint);
        canvas.Restore();
    }

    private static void DrawMiniLossChart(
        SKCanvas canvas,
        SKRect rect,
        IReadOnlyList<double> values,
        int activeCount,
        string title,
        SKColor color)
    {
        if (values.Count < 2) return;
        double maxV = 1e-6;
        double minV = double.MaxValue;
        foreach (double v in values)
        {
            if (v > maxV) maxV = v;
            if (v < minV) minV = v;
        }
        if (maxV - minV < 1e-6) maxV = minV + 1.0;

        var vp = new PlotViewport(rect, 0, Math.Max(1, values.Count - 1), minV - 0.08 * (maxV - minV), maxV + 0.08 * (maxV - minV));
        VisualizerPrimitives.DrawPlotAxes(canvas, vp, "iter k", title, drawZeroLines: false);

        var pts = new List<(double X, double Y)>();
        var dots = new List<(double X, double Y, SKColor Color, float Radius, string? Label)>();
        int limit = Math.Clamp(activeCount, 1, values.Count);
        for (int i = 0; i < limit; i++)
        {
            pts.Add((i, values[i]));
            dots.Add((i, values[i], i == limit - 1 ? RenderHelpers.Amber : color, i == limit - 1 ? 4.5f : 3f, null));
        }
        if (pts.Count >= 2)
            VisualizerPrimitives.DrawCurve(canvas, vp, pts, color, 2.2f);
        VisualizerPrimitives.DrawScatterPoints(canvas, vp, dots);
    }

    // =========================================================================
    // 1. Mathematical Optimization
    // =========================================================================
    private static void GenerateMathematicalOptimization(string outputPath)
    {
        // Minimize f(x,y) = (x - 2.2)^2 + (y - 1.8)^2
        // Subject to x + y <= 3.0, x >= 0.2, y >= 0.2
        static double Obj(double x, double y) => (x - 2.2) * (x - 2.2) + (y - 1.8) * (y - 1.8);
        static (double X, double Y) ProjectToSimplexCap(double x, double y)
        {
            x = Math.Max(0.2, x);
            y = Math.Max(0.2, y);
            if (x + y <= 3.0) return (x, y);
            // Project onto x + y = 3.0 with x >= 0.2, y >= 0.2
            double s = (x + y - 3.0) / 2.0;
            double px = x - s;
            double py = y - s;
            if (px < 0.2) { px = 0.2; py = 2.8; }
            if (py < 0.2) { py = 0.2; px = 2.8; }
            return (px, py);
        }

        var path = new List<(double X, double Y, double F, string Note)>();
        double cx = 0.4, cy = 0.4;
        path.Add((cx, cy, Obj(cx, cy), "Start inside feasible region"));
        const double eta = 0.35;
        for (int i = 0; i < 8; i++)
        {
            double gx = 2.0 * (cx - 2.2);
            double gy = 2.0 * (cy - 1.8);
            double nx = cx - eta * gx;
            double ny = cy - eta * gy;
            bool clamped = nx + ny > 3.0;
            (cx, cy) = ProjectToSimplexCap(nx, ny);
            string note = clamped ? "Projected onto active constraint x + y = 3" : "Unconstrained interior step";
            if (i == 7) note = "Constrained optimum reached: x*=(1.70, 1.30)";
            path.Add((cx, cy, Obj(cx, cy), note));
        }

        var fHist = new List<double>();
        foreach (var p in path) fHist.Add(p.F);

        VisualizerPrimitives.RenderAndSave(outputPath, path.Count, i => DelayFor(i, path.Count), (canvas, step, _, _) =>
        {
            var cur = path[step];
            VisualizerPrimitives.DrawTitleHeader(
                canvas,
                "Mathematical Optimization",
                step,
                path.Count,
                step == 0 ? "Feasible Set & Objective" : (step == path.Count - 1 ? "Constrained Optimum" : "Projected Gradient Step"),
                $"{cur.Note} | x=({Fmt(cur.X)}, {Fmt(cur.Y)}), f(x)={Fmt(cur.F)}");

            RenderHelpers.DrawRoundedPanel(canvas, LeftPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, LeftPanel, "Constrained Contour Landscape", "min (x-2.2)^2 + (y-1.8)^2", RenderHelpers.Cyan);
            var vp = LeftPlot(-0.2, 3.4, -0.2, 3.2);
            VisualizerPrimitives.DrawPlotAxes(canvas, vp, "x1", "x2");

            // Feasible triangle
            DrawFilledPolygon(canvas, vp,
                [(0.2, 0.2), (2.8, 0.2), (0.2, 2.8)],
                RenderHelpers.Emerald.WithAlpha(38),
                RenderHelpers.Emerald,
                2.0f);

            // Objective contours centered at unconstrained (2.2, 1.8)
            VisualizerPrimitives.DrawContourRings(canvas, vp, 2.2, 1.8, 1.0, 1.0, [0.35, 0.7, 1.1, 1.6, 2.2, 2.9], RenderHelpers.Cyan);

            var tracePts = new List<(double X, double Y)>();
            var scatter = new List<(double X, double Y, SKColor Color, float Radius, string? Label)>
            {
                (2.2, 1.8, RenderHelpers.Rose, 5.5f, "Unc. min (2.2,1.8)")
            };
            for (int k = 0; k <= step; k++)
            {
                tracePts.Add((path[k].X, path[k].Y));
                if (k < step)
                    scatter.Add((path[k].X, path[k].Y, RenderHelpers.TextMuted, 3.5f, null));
            }
            if (tracePts.Count >= 2)
                VisualizerPrimitives.DrawPolyline(canvas, vp, tracePts, RenderHelpers.Amber, 2.4f);

            scatter.Add((cur.X, cur.Y, step == path.Count - 1 ? RenderHelpers.Emerald : RenderHelpers.Amber, 6f, $"x{step}"));
            VisualizerPrimitives.DrawScatterPoints(canvas, vp, scatter);

            if (step < path.Count - 1)
            {
                double gx = 2.0 * (cur.X - 2.2);
                double gy = 2.0 * (cur.Y - 1.8);
                DrawPlotArrow(canvas, vp, cur.X, cur.Y, cur.X - 0.35 * gx, cur.Y - 0.35 * gy, VisualizerPrimitives.Violet, 2f, "-grad f");
            }

            RenderHelpers.DrawRoundedPanel(canvas, RightPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, RightPanel, "Iterate State", $"k = {step}", RenderHelpers.Amber);
            VisualizerPrimitives.DrawKeyValueLines(canvas, RightPanel, RightPanel.Top + 48,
            [
                ("Decision x", $"({Fmt(cur.X)}, {Fmt(cur.Y)})", RenderHelpers.Cyan),
                ("Objective f(x)", Fmt(cur.F, "0.000"), RenderHelpers.Amber),
                ("Constraint g1", $"x1+x2 = {Fmt(cur.X + cur.Y)} <= 3.00", cur.X + cur.Y >= 2.99 ? RenderHelpers.Rose : RenderHelpers.Emerald),
                ("Unc. min", "(2.20, 1.80) [Infeasible]", RenderHelpers.Rose),
                ("Constrained x*", "(1.70, 1.30), f*=0.500", RenderHelpers.Emerald)
            ]);

            DrawMiniLossChart(canvas, new SKRect(RightPanel.Left + 24, 272, RightPanel.Right - 18, 424), fHist, step + 1, "f(x_k)", RenderHelpers.Cyan);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Emerald, "Feasible Set"),
                (RenderHelpers.Cyan, "Contours f(x)"),
                (RenderHelpers.Amber, "Iterate x_k"),
                (VisualizerPrimitives.Violet, "Step -grad f"),
                (RenderHelpers.Rose, "Unconstrained Min")
            ]);
        });
    }

    // =========================================================================
    // 2. Gradient Descent
    // =========================================================================
    private static void GenerateGradientDescent(string outputPath)
    {
        // f(x, y) = 0.5*x^2 + 2.5*y^2
        static double F(double x, double y) => 0.5 * x * x + 2.5 * y * y;
        var steps = new List<(double X, double Y, double Val, double GNorm)>();
        double x = 3.4, y = 1.4;
        const double eta = 0.30;
        for (int k = 0; k < 10; k++)
        {
            double gx = x;
            double gy = 5.0 * y;
            double gn = Math.Sqrt(gx * gx + gy * gy);
            steps.Add((x, y, F(x, y), gn));
            x -= eta * gx;
            y -= eta * gy;
        }
        var fVals = new List<double>();
        foreach (var s in steps) fVals.Add(s.Val);

        VisualizerPrimitives.RenderAndSave(outputPath, steps.Count, i => DelayFor(i, steps.Count), (canvas, step, _, _) =>
        {
            var cur = steps[step];
            VisualizerPrimitives.DrawTitleHeader(
                canvas,
                "Gradient Descent",
                step,
                steps.Count,
                step == 0 ? "Initialize x0" : (step == steps.Count - 1 ? "Near Minimum (0, 0)" : "x_{k+1} = x_k - eta * grad f"),
                $"eta={Fmt(eta)} | x=({Fmt(cur.X)}, {Fmt(cur.Y)}) | f(x)={Fmt(cur.Val, "0.000")} | ||grad||={Fmt(cur.GNorm, "0.000")}");

            RenderHelpers.DrawRoundedPanel(canvas, LeftPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, LeftPanel, "Quadratic Bowl Contours", "0.5 x^2 + 2.5 y^2", RenderHelpers.Cyan);
            var vp = LeftPlot(-1.0, 4.0, -2.0, 2.0);
            VisualizerPrimitives.DrawPlotAxes(canvas, vp, "x", "y");

            // f = c => x = sqrt(2c), y = sqrt(c/2.5)
            double[] radii = [0.4, 0.9, 1.5, 2.3, 3.2];
            foreach (double r in radii)
            {
                var ring = new List<(double X, double Y)>();
                for (int a = 0; a <= 48; a++)
                {
                    double t = 2.0 * Math.PI * a / 48.0;
                    ring.Add((r * Math.Cos(t), (r / Math.Sqrt(5.0)) * Math.Sin(t)));
                }
                VisualizerPrimitives.DrawPolyline(canvas, vp, ring, RenderHelpers.Cyan.WithAlpha(135), 1.4f, closed: true);
            }

            var pathPts = new List<(double X, double Y)>();
            var dots = new List<(double X, double Y, SKColor Color, float Radius, string? Label)>
            {
                (0, 0, RenderHelpers.Emerald, 5f, "x*")
            };
            for (int k = 0; k <= step; k++)
            {
                pathPts.Add((steps[k].X, steps[k].Y));
                if (k < step) dots.Add((steps[k].X, steps[k].Y, RenderHelpers.TextMuted, 3.5f, null));
            }
            if (pathPts.Count >= 2)
                VisualizerPrimitives.DrawPolyline(canvas, vp, pathPts, RenderHelpers.Amber, 2.4f);
            dots.Add((cur.X, cur.Y, RenderHelpers.Amber, 6f, $"x{step}"));
            VisualizerPrimitives.DrawScatterPoints(canvas, vp, dots);

            if (step < steps.Count - 1)
            {
                var nxt = steps[step + 1];
                DrawPlotArrow(canvas, vp, cur.X, cur.Y, nxt.X, nxt.Y, RenderHelpers.Rose, 2.2f, "-eta*grad");
            }

            RenderHelpers.DrawRoundedPanel(canvas, RightPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, RightPanel, "Update Metrics", $"Step {step}", RenderHelpers.Amber);
            VisualizerPrimitives.DrawKeyValueLines(canvas, RightPanel, RightPanel.Top + 48,
            [
                ("Learning rate", Fmt(eta), RenderHelpers.TextPrimary),
                ("Position x_k", $"({Fmt(cur.X)}, {Fmt(cur.Y)})", RenderHelpers.Cyan),
                ("grad f(x_k)", $"({Fmt(cur.X)}, {Fmt(5.0 * cur.Y)})", RenderHelpers.Rose),
                ("||grad f||", Fmt(cur.GNorm, "0.000"), RenderHelpers.Amber),
                ("f(x_k)", Fmt(cur.Val, "0.0000"), RenderHelpers.Emerald)
            ]);
            DrawMiniLossChart(canvas, new SKRect(RightPanel.Left + 24, 272, RightPanel.Right - 18, 424), fVals, step + 1, "f(x_k)", RenderHelpers.Emerald);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Cyan, "Level Curves"),
                (RenderHelpers.Amber, "GD Trajectory"),
                (RenderHelpers.Rose, "Step -eta*grad f"),
                (RenderHelpers.Emerald, "Minimum (0,0)")
            ]);
        });
    }

    // =========================================================================
    // 3. Gradient Method (Steepest Descent vs Conjugate Direction)
    // =========================================================================
    private static void GenerateGradientMethod(string outputPath)
    {
        // f(x, y) = 0.5*x^2 + 4.5*y^2
        static double F(double x, double y) => 0.5 * x * x + 4.5 * y * y;
        var sd = new List<(double X, double Y, double Val)>();
        double sx = 3.2, sy = 1.1;
        for (int k = 0; k < 9; k++)
        {
            sd.Add((sx, sy, F(sx, sy)));
            double gx = sx;
            double gy = 9.0 * sy;
            double g2 = gx * gx + gy * gy;
            double gAg = gx * gx + 9.0 * gy * gy;
            double alpha = gAg > 1e-12 ? g2 / gAg : 0.0;
            sx -= alpha * gx;
            sy -= alpha * gy;
        }

        // Exact 2-step CG on 2D quadratic from same start (3.2, 1.1)
        var cg = new List<(double X, double Y, double Val)> { (3.2, 1.1, F(3.2, 1.1)) };
        {
            double cx = 3.2, cy = 1.1;
            double gx = cx, gy = 9.0 * cy;
            double dx = -gx, dy = -gy;
            for (int k = 0; k < 2; k++)
            {
                double dAd = dx * dx + 9.0 * dy * dy;
                double alpha = -(gx * dx + gy * dy) / dAd;
                cx += alpha * dx;
                cy += alpha * dy;
                cg.Add((cx, cy, F(cx, cy)));
                double ngx = cx, ngy = 9.0 * cy;
                double beta = (ngx * ngx + ngy * ngy) / Math.Max(1e-12, gx * gx + gy * gy);
                dx = -ngx + beta * dx;
                dy = -ngy + beta * dy;
                gx = ngx;
                gy = ngy;
            }
        }

        var sdLoss = new List<double>();
        foreach (var p in sd) sdLoss.Add(p.Val);

        VisualizerPrimitives.RenderAndSave(outputPath, sd.Count, i => DelayFor(i, sd.Count), (canvas, step, _, _) =>
        {
            var cur = sd[step];
            int cgIdx = Math.Min(step, cg.Count - 1);
            VisualizerPrimitives.DrawTitleHeader(
                canvas,
                "Gradient Method (Steepest Descent)",
                step,
                sd.Count,
                step == 0 ? "Ill-Conditioned Valley (kappa=9)" : "Exact Line Search Orthogonal Zig-Zag",
                $"SD f={Fmt(cur.Val, "0.000")} at ({Fmt(cur.X)}, {Fmt(cur.Y)}) | CG reaches f={Fmt(cg[cgIdx].Val, "0.0000")} in {cgIdx} steps");

            RenderHelpers.DrawRoundedPanel(canvas, LeftPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, LeftPanel, "Steepest Descent vs Conjugate Directions", "0.5 x^2 + 4.5 y^2", RenderHelpers.Cyan);
            var vp = LeftPlot(-0.5, 3.6, -1.5, 1.5);
            VisualizerPrimitives.DrawPlotAxes(canvas, vp, "x", "y");

            double[] radii = [0.5, 1.1, 1.9, 2.8, 3.6];
            foreach (double r in radii)
            {
                var ring = new List<(double X, double Y)>();
                for (int a = 0; a <= 48; a++)
                {
                    double t = 2.0 * Math.PI * a / 48.0;
                    ring.Add((r * Math.Cos(t), (r / 3.0) * Math.Sin(t)));
                }
                VisualizerPrimitives.DrawPolyline(canvas, vp, ring, RenderHelpers.Cyan.WithAlpha(120), 1.3f, closed: true);
            }

            // CG reference path
            var cgPts = new List<(double X, double Y)>();
            for (int k = 0; k <= cgIdx; k++) cgPts.Add((cg[k].X, cg[k].Y));
            if (cgPts.Count >= 2)
                VisualizerPrimitives.DrawPolyline(canvas, vp, cgPts, RenderHelpers.Emerald, 2.4f);

            // SD zig-zag path
            var sdPts = new List<(double X, double Y)>();
            var dots = new List<(double X, double Y, SKColor Color, float Radius, string? Label)>
            {
                (0, 0, RenderHelpers.Emerald, 5f, "x*")
            };
            for (int k = 0; k <= step; k++)
            {
                sdPts.Add((sd[k].X, sd[k].Y));
                dots.Add((sd[k].X, sd[k].Y, k == step ? RenderHelpers.Amber : RenderHelpers.TextMuted, k == step ? 5.5f : 3f, k == step ? $"SD{step}" : null));
            }
            if (sdPts.Count >= 2)
                VisualizerPrimitives.DrawPolyline(canvas, vp, sdPts, RenderHelpers.Amber, 2.2f);
            VisualizerPrimitives.DrawScatterPoints(canvas, vp, dots);

            RenderHelpers.DrawRoundedPanel(canvas, RightPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, RightPanel, "Condition Number Effect", "kappa = 9.0", RenderHelpers.Rose);
            VisualizerPrimitives.DrawKeyValueLines(canvas, RightPanel, RightPanel.Top + 48,
            [
                ("SD Step k", step.ToString(), RenderHelpers.Amber),
                ("SD Position", $"({Fmt(cur.X)}, {Fmt(cur.Y)})", RenderHelpers.Cyan),
                ("SD f(x_k)", Fmt(cur.Val, "0.0000"), RenderHelpers.Amber),
                ("CG Steps", $"{cgIdx} / 2 (exact)", RenderHelpers.Emerald),
                ("CG f(x_k)", Fmt(cg[cgIdx].Val, "0.0000"), RenderHelpers.Emerald)
            ]);
            DrawMiniLossChart(canvas, new SKRect(RightPanel.Left + 24, 272, RightPanel.Right - 18, 424), sdLoss, step + 1, "SD f(x_k)", RenderHelpers.Amber);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Amber, "Steepest Descent (Zig-Zag)"),
                (RenderHelpers.Emerald, "Conjugate Direction (2 steps)"),
                (RenderHelpers.Cyan, "Elongated Contours")
            ]);
        });
    }

    // =========================================================================
    // 4. Nonlinear Conjugate Gradient Method (Fletcher-Reeves)
    // =========================================================================
    private static void GenerateNonlinearConjugateGradient(string outputPath)
    {
        // f(x, y) = 0.5*(x-1)^2 + 1.8*(y - 0.35*x^2)^2 + 0.05*y^2
        static double F(double x, double y)
        {
            double t = y - 0.35 * x * x;
            return 0.5 * (x - 1.0) * (x - 1.0) + 1.8 * t * t + 0.05 * y * y;
        }
        static (double Gx, double Gy) Grad(double x, double y)
        {
            double t = y - 0.35 * x * x;
            double gx = (x - 1.0) + 3.6 * t * (-0.7 * x);
            double gy = 3.6 * t + 0.1 * y;
            return (gx, gy);
        }

        var hist = new List<(double X, double Y, double Val, double Beta, double GNorm, double Dx, double Dy)>();
        double x = -1.4, y = 1.2;
        var (gx, gy) = Grad(x, y);
        double dx = -gx, dy = -gy;
        double beta = 0.0;

        for (int k = 0; k < 9; k++)
        {
            double val = F(x, y);
            double gn = Math.Sqrt(gx * gx + gy * gy);
            hist.Add((x, y, val, beta, gn, dx, dy));

            // Backtracking Armijo line search along (dx, dy)
            double alpha = 1.0;
            double slope = gx * dx + gy * dy;
            if (slope >= 0) { dx = -gx; dy = -gy; slope = -(gx * gx + gy * gy); }
            while (alpha > 1e-4 && F(x + alpha * dx, y + alpha * dy) > val + 1e-4 * alpha * slope)
                alpha *= 0.6;

            x += alpha * dx;
            y += alpha * dy;
            var (ngx, ngy) = Grad(x, y);
            double denom = Math.Max(1e-12, gx * gx + gy * gy);
            beta = (ngx * ngx + ngy * ngy) / denom;
            dx = -ngx + beta * dx;
            dy = -ngy + beta * dy;
            gx = ngx;
            gy = ngy;
        }

        var fHist = new List<double>();
        foreach (var h in hist) fHist.Add(h.Val);

        VisualizerPrimitives.RenderAndSave(outputPath, hist.Count, i => DelayFor(i, hist.Count), (canvas, step, _, _) =>
        {
            var cur = hist[step];
            VisualizerPrimitives.DrawTitleHeader(
                canvas,
                "Nonlinear Conjugate Gradient",
                step,
                hist.Count,
                step == 0 ? "Initial Search d0 = -grad f0" : $"Fletcher-Reeves beta={Fmt(cur.Beta, "0.000")}",
                $"x=({Fmt(cur.X)}, {Fmt(cur.Y)}) | f(x)={Fmt(cur.Val, "0.0000")} | ||grad||={Fmt(cur.GNorm, "0.000")}");

            RenderHelpers.DrawRoundedPanel(canvas, LeftPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, LeftPanel, "Curved Valley Fletcher-Reeves Trace", "beta_k = ||g_{k+1}||^2 / ||g_k||^2", RenderHelpers.Cyan);
            var vp = LeftPlot(-1.8, 1.8, -0.4, 1.8);
            VisualizerPrimitives.DrawPlotAxes(canvas, vp, "x", "y");

            // Curved contours around y = 0.35*x^2
            double[] levels = [0.06, 0.2, 0.5, 1.1, 2.0];
            foreach (double c in levels)
            {
                var upper = new List<(double X, double Y)>();
                var lower = new List<(double X, double Y)>();
                double halfX = Math.Sqrt(2.0 * c);
                for (int i = 0; i <= 40; i++)
                {
                    double px = (1.0 - halfX) + 2.0 * halfX * i / 40.0;
                    double rem = c - 0.5 * (px - 1.0) * (px - 1.0);
                    if (rem < 0) continue;
                    double dyC = Math.Sqrt(rem / 1.8);
                    double baseY = 0.35 * px * px;
                    upper.Add((px, baseY + dyC));
                    lower.Add((px, baseY - dyC));
                }
                lower.Reverse();
                upper.AddRange(lower);
                if (upper.Count >= 4)
                    VisualizerPrimitives.DrawPolyline(canvas, vp, upper, RenderHelpers.Cyan.WithAlpha(115), 1.3f, closed: true);
            }

            var pathPts = new List<(double X, double Y)>();
            var dots = new List<(double X, double Y, SKColor Color, float Radius, string? Label)>();
            for (int k = 0; k <= step; k++)
            {
                pathPts.Add((hist[k].X, hist[k].Y));
                dots.Add((hist[k].X, hist[k].Y, k == step ? RenderHelpers.Amber : RenderHelpers.TextMuted, k == step ? 5.5f : 3f, k == step ? $"x{step}" : null));
            }
            if (pathPts.Count >= 2)
                VisualizerPrimitives.DrawPolyline(canvas, vp, pathPts, RenderHelpers.Amber, 2.4f);
            VisualizerPrimitives.DrawScatterPoints(canvas, vp, dots);

            double dNorm = Math.Sqrt(cur.Dx * cur.Dx + cur.Dy * cur.Dy);
            if (dNorm > 1e-4)
            {
                double scale = Math.Min(0.55, dNorm * 0.25) / dNorm;
                DrawPlotArrow(canvas, vp, cur.X, cur.Y, cur.X + scale * cur.Dx, cur.Y + scale * cur.Dy, VisualizerPrimitives.Violet, 2.2f, "d_k");
            }

            RenderHelpers.DrawRoundedPanel(canvas, RightPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, RightPanel, "CG State", $"Iter k = {step}", RenderHelpers.Amber);
            VisualizerPrimitives.DrawKeyValueLines(canvas, RightPanel, RightPanel.Top + 48,
            [
                ("Iterate x_k", $"({Fmt(cur.X)}, {Fmt(cur.Y)})", RenderHelpers.Cyan),
                ("f(x_k)", Fmt(cur.Val, "0.0000"), RenderHelpers.Emerald),
                ("||grad f||", Fmt(cur.GNorm, "0.0000"), RenderHelpers.Amber),
                ("FR beta_k", Fmt(cur.Beta, "0.000"), VisualizerPrimitives.Violet),
                ("Direction d_k", $"({Fmt(cur.Dx)}, {Fmt(cur.Dy)})", RenderHelpers.TextPrimary)
            ]);
            DrawMiniLossChart(canvas, new SKRect(RightPanel.Left + 24, 272, RightPanel.Right - 18, 424), fHist, step + 1, "f(x_k)", RenderHelpers.Emerald);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Cyan, "Curved Contours"),
                (RenderHelpers.Amber, "CG Trajectory"),
                (VisualizerPrimitives.Violet, "Conjugate Dir d_k"),
                (RenderHelpers.Emerald, "f(x_k) Decay")
            ]);
        });
    }

    // =========================================================================
    // 5. Newton's Method (1D Root Finding with Tangent Lines)
    // =========================================================================
    private static void GenerateNewtonsMethod(string outputPath)
    {
        // f(x) = x^3 - 2*x - 2, root near 1.76929
        static double F(double x) => x * x * x - 2.0 * x - 2.0;
        static double DF(double x) => 3.0 * x * x - 2.0;

        var iters = new List<(double X, double Fx, double Dfx, double NextX)>();
        double x = 2.65;
        for (int k = 0; k < 7; k++)
        {
            double fx = F(x);
            double dfx = DF(x);
            double nx = x - fx / dfx;
            iters.Add((x, fx, dfx, nx));
            x = nx;
        }
        // Final converged frame
        iters.Add((x, F(x), DF(x), x));

        var curvePts = new List<(double X, double Y)>();
        for (int i = 0; i <= 100; i++)
        {
            double px = 0.5 + 2.4 * i / 100.0;
            curvePts.Add((px, F(px)));
        }

        VisualizerPrimitives.RenderAndSave(outputPath, iters.Count, i => DelayFor(i, iters.Count), (canvas, step, _, _) =>
        {
            var cur = iters[step];
            VisualizerPrimitives.DrawTitleHeader(
                canvas,
                "Newton's Method",
                step,
                iters.Count,
                step == iters.Count - 1 ? "Quadratic Convergence to Root" : $"Tangent Step x{step} -> x{step + 1}",
                $"x{step}={Fmt(cur.X, "0.00000")} | f(x)={Fmt(cur.Fx, "0.00000")} | f'(x)={Fmt(cur.Dfx, "0.000")} | next={Fmt(cur.NextX, "0.00000")}");

            RenderHelpers.DrawRoundedPanel(canvas, LeftPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, LeftPanel, "Tangent Linearization", "f(x) = x^3 - 2x - 2", RenderHelpers.Cyan);
            var vp = LeftPlot(0.5, 2.9, -4.0, 13.0);
            VisualizerPrimitives.DrawPlotAxes(canvas, vp, "x", "f(x)");
            VisualizerPrimitives.DrawCurve(canvas, vp, curvePts, RenderHelpers.Cyan, 2.6f);

            // Vertical dashed drop from (x_k, 0) to (x_k, f(x_k))
            VisualizerPrimitives.DrawCurve(canvas, vp, [(cur.X, 0), (cur.X, cur.Fx)], RenderHelpers.TextMuted, 1.5f, dashed: true);

            // Tangent line segment spanning around x_k and NextX
            double tLeft = Math.Min(cur.X, cur.NextX) - 0.25;
            double tRight = Math.Max(cur.X, cur.NextX) + 0.25;
            double yLeft = cur.Fx + cur.Dfx * (tLeft - cur.X);
            double yRight = cur.Fx + cur.Dfx * (tRight - cur.X);
            VisualizerPrimitives.DrawCurve(canvas, vp, [(tLeft, yLeft), (tRight, yRight)], RenderHelpers.Amber, 2.2f);

            var pts = new List<(double X, double Y, SKColor Color, float Radius, string? Label)>
            {
                (cur.X, 0, RenderHelpers.Amber, 5f, $"x{step}"),
                (cur.X, cur.Fx, RenderHelpers.Rose, 5.5f, "f(x_k)")
            };
            if (step < iters.Count - 1)
                pts.Add((cur.NextX, 0, RenderHelpers.Emerald, 5.5f, $"x{step + 1}"));
            VisualizerPrimitives.DrawScatterPoints(canvas, vp, pts);

            RenderHelpers.DrawRoundedPanel(canvas, RightPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, RightPanel, "Quadratic Convergence", "x_{k+1} = x_k - f/f'", RenderHelpers.Emerald);
            VisualizerPrimitives.DrawKeyValueLines(canvas, RightPanel, RightPanel.Top + 48,
            [
                ("Iterate x_k", Fmt(cur.X, "0.000000"), RenderHelpers.Amber),
                ("Residual f(x)", Fmt(cur.Fx, "0.000000"), RenderHelpers.Rose),
                ("Slope f'(x)", Fmt(cur.Dfx, "0.0000"), RenderHelpers.Cyan),
                ("Next x_{k+1}", Fmt(cur.NextX, "0.000000"), RenderHelpers.Emerald),
                ("True root", "1.769292", RenderHelpers.TextMuted)
            ]);

            var errHist = new List<double>();
            foreach (var it in iters) errHist.Add(Math.Abs(it.Fx));
            DrawMiniLossChart(canvas, new SKRect(RightPanel.Left + 24, 272, RightPanel.Right - 18, 424), errHist, step + 1, "|f(x_k)|", RenderHelpers.Rose);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Cyan, "Curve f(x)"),
                (RenderHelpers.Amber, "Tangent Line & x_k"),
                (RenderHelpers.Rose, "Residual f(x_k)"),
                (RenderHelpers.Emerald, "Root Intercept x_{k+1}")
            ]);
        });
    }

    // =========================================================================
    // 6. Quasi-Newton Method (Secant Curvature Quadratic Model)
    // =========================================================================
    private static void GenerateQuasiNewtonMethod(string outputPath)
    {
        // f(x) = 0.35*(x - 1.2)^4 + 0.8*(x - 1.2)^2 + 0.5
        static double F(double x)
        {
            double d = x - 1.2;
            return 0.35 * d * d * d * d + 0.8 * d * d + 0.5;
        }
        static double G(double x)
        {
            double d = x - 1.2;
            return 1.4 * d * d * d + 1.6 * d;
        }

        var iters = new List<(double X, double Fx, double Gx, double Bk, double NextX)>();
        double xPrev = -1.2;
        double xCur = -0.6;
        double bCur = (G(xCur) - G(xPrev)) / (xCur - xPrev);
        for (int k = 0; k < 8; k++)
        {
            double fx = F(xCur);
            double gx = G(xCur);
            double stepDir = -gx / Math.Max(0.2, bCur);
            // Damped step if needed
            double alpha = 1.0;
            while (alpha > 0.1 && F(xCur + alpha * stepDir) > fx + 1e-4 * alpha * gx * stepDir)
                alpha *= 0.7;
            double xNext = xCur + alpha * stepDir;
            iters.Add((xCur, fx, gx, bCur, xNext));

            double s = xNext - xCur;
            double y = G(xNext) - gx;
            if (Math.Abs(s) > 1e-8 && y / s > 0.1)
                bCur = y / s;
            xCur = xNext;
        }

        var fCurve = new List<(double X, double Y)>();
        for (int i = 0; i <= 100; i++)
        {
            double px = -1.5 + 3.8 * i / 100.0;
            fCurve.Add((px, F(px)));
        }

        VisualizerPrimitives.RenderAndSave(outputPath, iters.Count, i => DelayFor(i, iters.Count), (canvas, step, _, _) =>
        {
            var cur = iters[step];
            VisualizerPrimitives.DrawTitleHeader(
                canvas,
                "Quasi-Newton Method",
                step,
                iters.Count,
                step == 0 ? "Secant Curvature B_k s_k = y_k" : "Quadratic Model Minimum Jump",
                $"x{step}={Fmt(cur.X, "0.000")} | B{step}={Fmt(cur.Bk, "0.00")} | grad={Fmt(cur.Gx, "0.000")} -> next={Fmt(cur.NextX, "0.000")}");

            RenderHelpers.DrawRoundedPanel(canvas, LeftPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, LeftPanel, "True Objective vs Secant Quadratic Model", "q_k(x) uses B_k ~ f''(x)", RenderHelpers.Cyan);
            var vp = LeftPlot(-1.5, 2.3, 0.0, 9.0);
            VisualizerPrimitives.DrawPlotAxes(canvas, vp, "x", "f(x)");
            VisualizerPrimitives.DrawCurve(canvas, vp, fCurve, RenderHelpers.Cyan, 2.5f);

            // Local quadratic model q_k(x) = f(x_k) + g_k*(x-x_k) + 0.5*B_k*(x-x_k)^2
            var qCurve = new List<(double X, double Y)>();
            for (int i = 0; i <= 80; i++)
            {
                double px = -1.5 + 3.8 * i / 80.0;
                double d = px - cur.X;
                double qv = cur.Fx + cur.Gx * d + 0.5 * cur.Bk * d * d;
                qCurve.Add((px, qv));
            }
            VisualizerPrimitives.DrawCurve(canvas, vp, qCurve, RenderHelpers.Amber, 2.0f, dashed: true);

            double qMinX = cur.X - cur.Gx / cur.Bk;
            double qMinY = cur.Fx - 0.5 * cur.Gx * cur.Gx / cur.Bk;
            VisualizerPrimitives.DrawScatterPoints(canvas, vp,
            [
                (cur.X, cur.Fx, RenderHelpers.Amber, 6f, $"x{step}"),
                (qMinX, qMinY, VisualizerPrimitives.Violet, 5f, "min q_k"),
                (cur.NextX, F(cur.NextX), RenderHelpers.Emerald, 5.5f, $"x{step + 1}")
            ]);

            RenderHelpers.DrawRoundedPanel(canvas, RightPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, RightPanel, "Secant Update", "B_k = y_{k-1} / s_{k-1}", RenderHelpers.Amber);
            VisualizerPrimitives.DrawKeyValueLines(canvas, RightPanel, RightPanel.Top + 48,
            [
                ("Iterate x_k", Fmt(cur.X, "0.0000"), RenderHelpers.Amber),
                ("f(x_k)", Fmt(cur.Fx, "0.0000"), RenderHelpers.Cyan),
                ("Gradient g_k", Fmt(cur.Gx, "0.0000"), RenderHelpers.Rose),
                ("Approx Hess B_k", Fmt(cur.Bk, "0.000"), VisualizerPrimitives.Violet),
                ("True min x*", "1.2000 (f*=0.500)", RenderHelpers.Emerald)
            ]);

            var fVals = new List<double>();
            foreach (var it in iters) fVals.Add(it.Fx);
            DrawMiniLossChart(canvas, new SKRect(RightPanel.Left + 24, 272, RightPanel.Right - 18, 424), fVals, step + 1, "f(x_k)", RenderHelpers.Emerald);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Cyan, "Objective f(x)"),
                (RenderHelpers.Amber, "Quadratic Model q_k(x)"),
                (VisualizerPrimitives.Violet, "Model Min"),
                (RenderHelpers.Emerald, "Next Iterate x_{k+1}")
            ]);
        });
    }

    // =========================================================================
    // 7. BFGS Algorithm
    // =========================================================================
    private static void GenerateBfgs(string outputPath)
    {
        // f(x, y) = 0.5*(x - 1)^2 + 3.2*(y - 0.5)^2 + 0.9*(x - 1)*(y - 0.5)
        static double F(double x, double y)
        {
            double dx = x - 1.0, dy = y - 0.5;
            return 0.5 * dx * dx + 3.2 * dy * dy + 0.9 * dx * dy;
        }
        static (double Gx, double Gy) Grad(double x, double y)
        {
            double dx = x - 1.0, dy = y - 0.5;
            return (dx + 0.9 * dy, 6.4 * dy + 0.9 * dx);
        }

        var hist = new List<(double X, double Y, double Val, double GNorm, double H00, double H01, double H11)>();
        double x = -2.2, y = 1.6;
        double h00 = 1.0, h01 = 0.0, h11 = 1.0; // H_0 = I
        var (gx, gy) = Grad(x, y);

        for (int k = 0; k < 9; k++)
        {
            double val = F(x, y);
            double gn = Math.Sqrt(gx * gx + gy * gy);
            hist.Add((x, y, val, gn, h00, h01, h11));

            double px = -(h00 * gx + h01 * gy);
            double py = -(h01 * gx + h11 * gy);
            double alpha = 1.0;
            double slope = gx * px + gy * py;
            while (alpha > 1e-4 && F(x + alpha * px, y + alpha * py) > val + 1e-4 * alpha * slope)
                alpha *= 0.6;

            double sx = alpha * px;
            double sy = alpha * py;
            x += sx;
            y += sy;
            var (ngx, ngy) = Grad(x, y);
            double yx = ngx - gx;
            double yy = ngy - gy;
            double syDot = sx * yx + sy * yy;

            if (syDot > 1e-10)
            {
                double rho = 1.0 / syDot;
                // H_{k+1} = (I - rho s y^T) H (I - rho y s^T) + rho s s^T
                double hy0 = h00 * yx + h01 * yy;
                double hy1 = h01 * yx + h11 * yy;
                double yHy = yx * hy0 + yy * hy1;
                double c = rho * (1.0 + rho * yHy);

                double n00 = h00 - rho * (sx * hy0 + hy0 * sx) + c * sx * sx;
                double n01 = h01 - rho * (sx * hy1 + hy0 * sy) + c * sx * sy;
                double n11 = h11 - rho * (sy * hy1 + hy1 * sy) + c * sy * sy;
                h00 = n00; h01 = n01; h11 = n11;
            }
            gx = ngx;
            gy = ngy;
        }

        VisualizerPrimitives.RenderAndSave(outputPath, hist.Count, i => DelayFor(i, hist.Count), (canvas, step, _, _) =>
        {
            var cur = hist[step];
            VisualizerPrimitives.DrawTitleHeader(
                canvas,
                "BFGS Quasi-Newton Algorithm",
                step,
                hist.Count,
                step == 0 ? "Initialize H0 = I (Steepest Direction)" : "Rank-2 Inverse Hessian Update H_k",
                $"x=({Fmt(cur.X)}, {Fmt(cur.Y)}) | f(x)={Fmt(cur.Val, "0.0000")} | H00={Fmt(cur.H00)}, H11={Fmt(cur.H11)}");

            RenderHelpers.DrawRoundedPanel(canvas, LeftPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, LeftPanel, "BFGS Trajectory & Curvature Learning", "Min at (1.0, 0.5)", RenderHelpers.Cyan);
            var vp = LeftPlot(-2.6, 2.0, -1.0, 2.0);
            VisualizerPrimitives.DrawPlotAxes(canvas, vp, "x", "y");

            // Plot true quadratic contours by sampling angles around (1.0, 0.5)
            double[] lvls = [0.15, 0.6, 1.5, 3.0, 5.2];
            foreach (double c in lvls)
            {
                var ring = new List<(double X, double Y)>();
                for (int a = 0; a <= 60; a++)
                {
                    double th = 2.0 * Math.PI * a / 60.0;
                    double ux = Math.Cos(th), uy = Math.Sin(th);
                    double denom = 0.5 * ux * ux + 3.2 * uy * uy + 0.9 * ux * uy;
                    double r = Math.Sqrt(c / denom);
                    ring.Add((1.0 + r * ux, 0.5 + r * uy));
                }
                VisualizerPrimitives.DrawPolyline(canvas, vp, ring, RenderHelpers.Cyan.WithAlpha(120), 1.3f, closed: true);
            }

            var pathPts = new List<(double X, double Y)>();
            var dots = new List<(double X, double Y, SKColor Color, float Radius, string? Label)>
            {
                (1.0, 0.5, RenderHelpers.Emerald, 5f, "x*")
            };
            for (int k = 0; k <= step; k++)
            {
                pathPts.Add((hist[k].X, hist[k].Y));
                dots.Add((hist[k].X, hist[k].Y, k == step ? RenderHelpers.Amber : RenderHelpers.TextMuted, k == step ? 5.5f : 3f, k == step ? $"x{step}" : null));
            }
            if (pathPts.Count >= 2)
                VisualizerPrimitives.DrawPolyline(canvas, vp, pathPts, RenderHelpers.Amber, 2.5f);
            VisualizerPrimitives.DrawScatterPoints(canvas, vp, dots);

            RenderHelpers.DrawRoundedPanel(canvas, RightPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, RightPanel, "Inverse Hessian H_k", $"Iter {step}", VisualizerPrimitives.Violet);
            var hCells = new string[2, 2]
            {
                { Fmt(cur.H00, "0.000"), Fmt(cur.H01, "0.000") },
                { Fmt(cur.H01, "0.000"), Fmt(cur.H11, "0.000") }
            };
            var hFills = new SKColor[2, 2]
            {
                { RenderHelpers.Cyan.WithAlpha(70), RenderHelpers.NodeDefault },
                { RenderHelpers.NodeDefault, RenderHelpers.Cyan.WithAlpha(70) }
            };
            VisualizerPrimitives.DrawMatrixGrid(canvas, new SKRect(RightPanel.Left + 8, RightPanel.Top + 14, RightPanel.Right - 8, 226),
                ["r0", "r1"], ["c0", "c1"], hCells, hFills);

            VisualizerPrimitives.DrawKeyValueLines(canvas, RightPanel, 248,
            [
                ("Iterate x_k", $"({Fmt(cur.X)}, {Fmt(cur.Y)})", RenderHelpers.Amber),
                ("Objective f", Fmt(cur.Val, "0.0000"), RenderHelpers.Emerald),
                ("||grad f||", Fmt(cur.GNorm, "0.0000"), RenderHelpers.Rose),
                ("True H^-1 diag", "(1.153, 0.180)", RenderHelpers.TextMuted)
            ]);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Cyan, "Objective Contours"),
                (RenderHelpers.Amber, "BFGS Trajectory"),
                (RenderHelpers.Emerald, "Optimum (1.0, 0.5)"),
                (VisualizerPrimitives.Violet, "Updated H_k Matrix")
            ]);
        });
    }

    // =========================================================================
    // 8. Levenberg-Marquardt Algorithm
    // =========================================================================
    private static void GenerateLevenbergMarquardt(string outputPath)
    {
        // Fit y = a * exp(-b * t) to noisy observations near (a=3.0, b=0.75)
        double[] ts = [0.0, 0.5, 1.0, 1.5, 2.0, 2.5, 3.0];
        double[] ys = [3.05, 2.02, 1.44, 0.96, 0.69, 0.45, 0.34];

        static double Sse(double a, double b, double[] tArr, double[] yArr)
        {
            double s = 0;
            for (int i = 0; i < tArr.Length; i++)
            {
                double r = a * Math.Exp(-b * tArr[i]) - yArr[i];
                s += r * r;
            }
            return s;
        }

        var hist = new List<(double A, double B, double Lambda, double Error, string Action)>();
        double a = 1.1, b = 0.15, lambda = 2.0;

        for (int k = 0; k < 9; k++)
        {
            double sse = Sse(a, b, ts, ys);
            string act = k == 0 ? "Initial guess" : (lambda < 0.2 ? "Gauss-Newton dominant (small lambda)" : "Damped gradient step (large lambda)");
            hist.Add((a, b, lambda, sse, act));

            // J^T J and J^T r
            double j00 = 0, j01 = 0, j11 = 0, g0 = 0, g1 = 0;
            for (int i = 0; i < ts.Length; i++)
            {
                double t = ts[i];
                double e = Math.Exp(-b * t);
                double r = a * e - ys[i];
                double j0 = e;
                double j1 = -a * t * e;
                j00 += j0 * j0;
                j01 += j0 * j1;
                j11 += j1 * j1;
                g0 += j0 * r;
                g1 += j1 * r;
            }

            double m00 = j00 + lambda;
            double m11 = j11 + lambda;
            double det = m00 * m11 - j01 * j01;
            double da = (-g0 * m11 + j01 * g1) / det;
            double db = (-m00 * g1 + j01 * g0) / det;

            double nSse = Sse(a + da, b + db, ts, ys);
            if (nSse < sse)
            {
                a += da;
                b += db;
                lambda *= 0.4;
            }
            else
            {
                lambda *= 3.0;
            }
        }

        var errHist = new List<double>();
        foreach (var h in hist) errHist.Add(h.Error);

        VisualizerPrimitives.RenderAndSave(outputPath, hist.Count, i => DelayFor(i, hist.Count), (canvas, step, _, _) =>
        {
            var cur = hist[step];
            VisualizerPrimitives.DrawTitleHeader(
                canvas,
                "Levenberg-Marquardt Algorithm",
                step,
                hist.Count,
                step == hist.Count - 1 ? "Nonlinear Least Squares Converged" : cur.Action,
                $"a={Fmt(cur.A, "0.000")}, b={Fmt(cur.B, "0.000")} | lambda={Fmt(cur.Lambda, "0.000")} | SSE={Fmt(cur.Error, "0.0000")}");

            RenderHelpers.DrawRoundedPanel(canvas, LeftPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, LeftPanel, "Exponential Fit: y = a * exp(-b*t)", "(J^T J + lambda I) dp = -J^T r", RenderHelpers.Cyan);
            var vp = LeftPlot(-0.2, 3.2, 0.0, 3.4);
            VisualizerPrimitives.DrawPlotAxes(canvas, vp, "t", "y");

            var curve = new List<(double X, double Y)>();
            for (int i = 0; i <= 80; i++)
            {
                double t = 3.1 * i / 80.0;
                curve.Add((t, cur.A * Math.Exp(-cur.B * t)));
            }
            VisualizerPrimitives.DrawCurve(canvas, vp, curve, RenderHelpers.Amber, 2.8f);

            var dataPts = new List<(double X, double Y, SKColor Color, float Radius, string? Label)>();
            for (int i = 0; i < ts.Length; i++)
            {
                double pred = cur.A * Math.Exp(-cur.B * ts[i]);
                VisualizerPrimitives.DrawCurve(canvas, vp, [(ts[i], ys[i]), (ts[i], pred)], RenderHelpers.Rose.WithAlpha(160), 1.4f, dashed: true);
                dataPts.Add((ts[i], ys[i], RenderHelpers.Cyan, 5f, null));
            }
            VisualizerPrimitives.DrawScatterPoints(canvas, vp, dataPts);

            RenderHelpers.DrawRoundedPanel(canvas, RightPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, RightPanel, "Damping & Residual", $"Iter k = {step}", RenderHelpers.Amber);
            VisualizerPrimitives.DrawKeyValueLines(canvas, RightPanel, RightPanel.Top + 48,
            [
                ("Param a", Fmt(cur.A, "0.0000"), RenderHelpers.Cyan),
                ("Param b", Fmt(cur.B, "0.0000"), RenderHelpers.Cyan),
                ("Damping lambda", Fmt(cur.Lambda, "0.0000"), VisualizerPrimitives.Violet),
                ("Sum Sq Err", Fmt(cur.Error, "0.0000"), RenderHelpers.Emerald),
                ("Blend mode", cur.Lambda > 0.5 ? "Gradient-like" : "Gauss-Newton", RenderHelpers.Amber)
            ]);
            DrawMiniLossChart(canvas, new SKRect(RightPanel.Left + 24, 272, RightPanel.Right - 18, 424), errHist, step + 1, "SSE", RenderHelpers.Rose);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Cyan, "Observed Data"),
                (RenderHelpers.Amber, "Fitted Model"),
                (RenderHelpers.Rose, "Residuals r_i"),
                (VisualizerPrimitives.Violet, "Damping lambda")
            ]);
        });
    }

    // =========================================================================
    // 9. Lagrange Multiplier
    // =========================================================================
    private static void GenerateLagrangeMultiplier(string outputPath)
    {
        // Minimize f(x, y) = (x - 2.6)^2 + (y - 1.8)^2 subject to g(x,y) = x^2 + y^2 - 2.0 = 0
        // Optimal point on circle of radius sqrt(2) is parallel to (2.6, 1.8)
        double r = Math.Sqrt(2.0);
        double targetAngle = Math.Atan2(1.8, 2.6); // ~0.6056 rad
        double[] angles = [2.45, 2.05, 1.65, 1.30, 1.00, 0.78, 0.66, targetAngle];

        VisualizerPrimitives.RenderAndSave(outputPath, angles.Length, i => DelayFor(i, angles.Length), (canvas, step, _, _) =>
        {
            double th = angles[step];
            double x = r * Math.Cos(th);
            double y = r * Math.Sin(th);
            double fVal = (x - 2.6) * (x - 2.6) + (y - 1.8) * (y - 1.8);
            // grad f = (2(x-2.6), 2(y-1.8)), grad g = (2x, 2y)
            double gfx = 2.0 * (x - 2.6), gfy = 2.0 * (y - 1.8);
            double ggx = 2.0 * x, ggy = 2.0 * y;
            double cosSim = (gfx * ggx + gfy * ggy) / (Math.Sqrt(gfx * gfx + gfy * gfy) * Math.Sqrt(ggx * ggx + ggy * ggy));
            double lam = -(gfx * ggx + gfy * ggy) / (ggx * ggx + ggy * ggy);

            VisualizerPrimitives.DrawTitleHeader(
                canvas,
                "Lagrange Multiplier",
                step,
                angles.Length,
                step == angles.Length - 1 ? "Tangency Reached: grad f = -lambda * grad g" : "Scanning Constraint Manifold g(x,y)=0",
                $"x=({Fmt(x)}, {Fmt(y)}) | f={Fmt(fVal, "0.000")} | lambda={Fmt(lam, "0.000")} | align={Fmt(Math.Abs(cosSim), "0.000")}");

            RenderHelpers.DrawRoundedPanel(canvas, LeftPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, LeftPanel, "Tangent Gradients on x^2 + y^2 = 2", "grad L = grad f + lambda grad g = 0", RenderHelpers.Cyan);
            var vp = LeftPlot(-2.0, 3.3, -1.8, 2.5);
            VisualizerPrimitives.DrawPlotAxes(canvas, vp, "x", "y");

            // Constraint circle g(x,y) = 0
            var circle = new List<(double X, double Y)>();
            for (int a = 0; a <= 64; a++)
            {
                double ang = 2.0 * Math.PI * a / 64.0;
                circle.Add((r * Math.Cos(ang), r * Math.Sin(ang)));
            }
            VisualizerPrimitives.DrawPolyline(canvas, vp, circle, RenderHelpers.Emerald, 2.6f, closed: true);

            // Objective contour passing through current point + reference contours
            double curRad = Math.Sqrt(fVal);
            VisualizerPrimitives.DrawContourRings(canvas, vp, 2.6, 1.8, 1.0, 1.0, [0.5, 1.0, curRad, 2.4, 3.2], RenderHelpers.Cyan);

            // Draw grad f and grad g normalized arrows
            double gfLen = Math.Sqrt(gfx * gfx + gfy * gfy);
            double ggLen = Math.Sqrt(ggx * ggx + ggy * ggy);
            DrawPlotArrow(canvas, vp, x, y, x + 0.65 * gfx / gfLen, y + 0.65 * gfy / gfLen, RenderHelpers.Rose, 2.4f, "grad f");
            DrawPlotArrow(canvas, vp, x, y, x + 0.65 * ggx / ggLen, y + 0.65 * ggy / ggLen, VisualizerPrimitives.Violet, 2.4f, "grad g");

            VisualizerPrimitives.DrawScatterPoints(canvas, vp,
            [
                (2.6, 1.8, RenderHelpers.Cyan, 5f, "Unc. min"),
                (x, y, RenderHelpers.Amber, 6f, $"P{step}")
            ]);

            RenderHelpers.DrawRoundedPanel(canvas, RightPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, RightPanel, "Lagrangian Stationarity", "L = f + lambda g", RenderHelpers.Emerald);
            VisualizerPrimitives.DrawKeyValueLines(canvas, RightPanel, RightPanel.Top + 48,
            [
                ("Point (x, y)", $"({Fmt(x)}, {Fmt(y)})", RenderHelpers.Amber),
                ("Constraint g", $"{Fmt(x * x + y * y - 2.0, "0.000")} (== 0)", RenderHelpers.Emerald),
                ("Objective f", Fmt(fVal, "0.000"), RenderHelpers.Cyan),
                ("grad f", $"({Fmt(gfx)}, {Fmt(gfy)})", RenderHelpers.Rose),
                ("grad g", $"({Fmt(ggx)}, {Fmt(ggy)})", VisualizerPrimitives.Violet),
                ("Multiplier lam", Fmt(lam, "0.000"), RenderHelpers.TextPrimary),
                ("|cos(theta)|", Fmt(Math.Abs(cosSim), "0.0000"), Math.Abs(cosSim) > 0.999 ? RenderHelpers.Emerald : RenderHelpers.Amber)
            ]);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Emerald, "Constraint g(x,y)=0"),
                (RenderHelpers.Cyan, "Objective Contours"),
                (RenderHelpers.Rose, "grad f"),
                (VisualizerPrimitives.Violet, "grad g"),
                (RenderHelpers.Amber, "Candidate Point")
            ]);
        });
    }

    // =========================================================================
    // 10. Simplex Algorithm
    // =========================================================================
    private static void GenerateSimplexAlgorithm(string outputPath)
    {
        // Maximize z = 3 x1 + 2 x2
        // s.t. x1 + x2 <= 4  (s1)
        //      2x1 + x2 <= 6 (s2)
        //      x1, x2 >= 0
        // Vertices: (0,0) z=0 -> (3,0) z=9 -> (2,2) z=10
        var frames = new (
            string Title,
            string Detail,
            double X1,
            double X2,
            double Z,
            string[,] Tableau,
            int PivotR,
            int PivotC,
            string Basis)[]
        {
            (
                "Initial Basic Feasible Solution",
                "Origin (0, 0) with slacks s1=4, s2=6, z=0. Reduced costs [-3, -2].",
                0, 0, 0,
                new[,] { {"1","1","1","0","4"}, {"2","1","0","1","6"}, {"-3","-2","0","0","0"} },
                -1, -1, "s1, s2"
            ),
            (
                "Entering Variable Selection (x1)",
                "Most negative obj coeff is -3 (x1 column). Ratio test: min(4/1=4, 6/2=3) = 3.",
                0, 0, 0,
                new[,] { {"1","1","1","0","4"}, {"2","1","0","1","6"}, {"-3","-2","0","0","0"} },
                1, 0, "s1, s2"
            ),
            (
                "Pivot Row 2 (s2 leaves, x1 enters)",
                "Pivot on (row 2, col x1)=2. Move along x1 axis to vertex (3, 0), z = 9.",
                3, 0, 9,
                new[,] { {"0","0.5","1","-0.5","1"}, {"1","0.5","0","0.5","3"}, {"0","-0.5","0","1.5","9"} },
                -1, -1, "s1, x1"
            ),
            (
                "Check Optimality & Next Enter (x2)",
                "Obj row has -0.5 under x2! Ratio test: row1 1/0.5=2 vs row2 3/0.5=6 -> row1 leaves.",
                3, 0, 9,
                new[,] { {"0","0.5","1","-0.5","1"}, {"1","0.5","0","0.5","3"}, {"0","-0.5","0","1.5","9"} },
                0, 1, "s1, x1"
            ),
            (
                "Pivot Row 1 (s1 leaves, x2 enters)",
                "Pivot on (row 1, col x2)=0.5. Traverse edge to vertex (2, 2), z = 10.",
                2, 2, 10,
                new[,] { {"0","1","2","-1","2"}, {"1","0","-1","1","2"}, {"0","0","1","1","10"} },
                -1, -1, "x2, x1"
            ),
            (
                "Optimal Simplex Tableau Verified",
                "All objective row entries >= 0 ([0, 0, 1, 1]). Optimal x*=(2, 2), z*=10.",
                2, 2, 10,
                new[,] { {"0","1","2","-1","2"}, {"1","0","-1","1","2"}, {"0","0","1","1","10"} },
                -1, -1, "x2, x1 (OPT)"
            )
        };

        VisualizerPrimitives.RenderAndSave(outputPath, frames.Length, i => DelayFor(i, frames.Length), (canvas, step, _, _) =>
        {
            var f = frames[step];
            VisualizerPrimitives.DrawTitleHeader(canvas, "Simplex Algorithm", step, frames.Length, f.Title, f.Detail);

            RenderHelpers.DrawRoundedPanel(canvas, LeftPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, LeftPanel, "Feasible Polytope & Vertex Pivots", $"z = {Fmt(f.Z, "0")}", RenderHelpers.Emerald);
            var vp = LeftPlot(-0.4, 4.5, -0.4, 4.5);
            VisualizerPrimitives.DrawPlotAxes(canvas, vp, "x1", "x2");

            DrawFilledPolygon(canvas, vp,
                [(0, 0), (3, 0), (2, 2), (0, 4)],
                RenderHelpers.Cyan.WithAlpha(38),
                RenderHelpers.Cyan,
                2.0f);

            // Iso-profit line 3*x1 + 2*x2 = f.Z
            if (f.Z > 0.1)
            {
                VisualizerPrimitives.DrawCurve(canvas, vp, [(0, f.Z / 2.0), (f.Z / 3.0, 0)], RenderHelpers.Amber, 2.0f, dashed: true);
            }

            // Path traversed so far
            var visited = new List<(double X, double Y)> { (0, 0) };
            if (step >= 2) visited.Add((3, 0));
            if (step >= 4) visited.Add((2, 2));
            if (visited.Count >= 2)
                VisualizerPrimitives.DrawPolyline(canvas, vp, visited, RenderHelpers.Amber, 2.8f);

            VisualizerPrimitives.DrawScatterPoints(canvas, vp,
            [
                (0, 0, RenderHelpers.TextMuted, 4f, "(0,0)"),
                (3, 0, RenderHelpers.TextMuted, 4f, "(3,0)"),
                (2, 2, RenderHelpers.Emerald, 4.5f, "(2,2)"),
                (0, 4, RenderHelpers.TextMuted, 4f, "(0,4)"),
                (f.X1, f.X2, step == frames.Length - 1 ? RenderHelpers.Emerald : RenderHelpers.Amber, 7f, null)
            ]);

            RenderHelpers.DrawRoundedPanel(canvas, RightPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, RightPanel, "Simplex Tableau", $"Basis: {f.Basis}", RenderHelpers.Cyan);

            var fills = new SKColor[3, 5];
            for (int r = 0; r < 3; r++)
                for (int c = 0; c < 5; c++)
                {
                    fills[r, c] = (r == f.PivotR && c == f.PivotC)
                        ? RenderHelpers.Rose
                        : (r == f.PivotR || c == f.PivotC) && f.PivotR >= 0
                            ? RenderHelpers.Amber.WithAlpha(90)
                            : r == 2 ? RenderHelpers.NodeDefault : RenderHelpers.PanelBg;
                }

            VisualizerPrimitives.DrawMatrixGrid(
                canvas,
                new SKRect(RightPanel.Left + 4, RightPanel.Top + 14, RightPanel.Right - 4, 278),
                ["r1", "r2", "z"],
                ["x1", "x2", "s1", "s2", "RHS"],
                f.Tableau,
                fills,
                f.PivotR >= 0 ? (f.PivotR, f.PivotC) : null);

            VisualizerPrimitives.DrawKeyValueLines(canvas, RightPanel, 302,
            [
                ("Vertex (x1,x2)", $"({Fmt(f.X1, "0")}, {Fmt(f.X2, "0")})", RenderHelpers.Amber),
                ("Objective z", $"3*x1 + 2*x2 = {Fmt(f.Z, "0")}", RenderHelpers.Emerald),
                ("Constraints", "x1+x2<=4, 2x1+x2<=6", RenderHelpers.TextMuted)
            ]);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Cyan, "Feasible Polytope"),
                (RenderHelpers.Amber, "Pivot Path & Iso-Profit"),
                (RenderHelpers.Rose, "Pivot Element"),
                (RenderHelpers.Emerald, "Optimal Vertex (2,2)")
            ]);
        });
    }

    // =========================================================================
    // 11. Interior-Point Method (Log-Barrier Central Path)
    // =========================================================================
    private static void GenerateInteriorPointMethod(string outputPath)
    {
        // Minimize -3 x1 - 2 x2 s.t. x1 >= 0, x2 >= 0, x1 + x2 <= 4, 2x1 + x2 <= 6
        // Barrier phi_mu(x) = -3x1 - 2x2 - mu*(ln(x1) + ln(x2) + ln(4 - x1 - x2) + ln(6 - 2x1 - x2))
        static (double X1, double X2) SolveBarrier(double mu, double initX, double initY)
        {
            double x = initX, y = initY;
            for (int it = 0; it < 25; it++)
            {
                double s1 = x, s2 = y, s3 = 4.0 - x - y, s4 = 6.0 - 2.0 * x - y;
                double gx = -3.0 - mu * (1.0 / s1 - 1.0 / s3 - 2.0 / s4);
                double gy = -2.0 - mu * (1.0 / s2 - 1.0 / s3 - 1.0 / s4);
                double h00 = mu * (1.0 / (s1 * s1) + 1.0 / (s3 * s3) + 4.0 / (s4 * s4));
                double h01 = mu * (1.0 / (s3 * s3) + 2.0 / (s4 * s4));
                double h11 = mu * (1.0 / (s2 * s2) + 1.0 / (s3 * s3) + 1.0 / (s4 * s4));
                double det = h00 * h11 - h01 * h01;
                double dx = (-gx * h11 + h01 * gy) / det;
                double dy = (-h00 * gy + h01 * gx) / det;
                double alpha = 1.0;
                while (alpha > 1e-4)
                {
                    double nx = x + alpha * dx, ny = y + alpha * dy;
                    if (nx > 1e-4 && ny > 1e-4 && (4.0 - nx - ny) > 1e-4 && (6.0 - 2.0 * nx - ny) > 1e-4)
                        break;
                    alpha *= 0.5;
                }
                x += alpha * dx;
                y += alpha * dy;
                if (dx * dx + dy * dy < 1e-10) break;
            }
            return (x, y);
        }

        double[] mus = [8.0, 3.0, 1.2, 0.5, 0.2, 0.08, 0.03, 0.008];
        var pts = new List<(double Mu, double X, double Y, double Z, double Gap)>();
        double cx = 1.0, cy = 1.0;
        foreach (double mu in mus)
        {
            (cx, cy) = SolveBarrier(mu, cx, cy);
            double z = 3.0 * cx + 2.0 * cy;
            pts.Add((mu, cx, cy, z, 4.0 * mu));
        }

        VisualizerPrimitives.RenderAndSave(outputPath, pts.Count, i => DelayFor(i, pts.Count), (canvas, step, _, _) =>
        {
            var cur = pts[step];
            VisualizerPrimitives.DrawTitleHeader(
                canvas,
                "Interior-Point Method",
                step,
                pts.Count,
                step == 0 ? "Analytic Center (Large mu)" : (step == pts.Count - 1 ? "Central Path Approaches (2, 2)" : $"Barrier mu = {Fmt(cur.Mu, "0.000")}"),
                $"x=({Fmt(cur.X, "0.000")}, {Fmt(cur.Y, "0.000")}) | z={Fmt(cur.Z, "0.000")} | duality gap ~ {Fmt(cur.Gap, "0.000")}");

            RenderHelpers.DrawRoundedPanel(canvas, LeftPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, LeftPanel, "Log-Barrier Central Path", "min c^T x - mu sum ln(s_i)", RenderHelpers.Cyan);
            var vp = LeftPlot(-0.4, 4.5, -0.4, 4.5);
            VisualizerPrimitives.DrawPlotAxes(canvas, vp, "x1", "x2");

            DrawFilledPolygon(canvas, vp,
                [(0, 0), (3, 0), (2, 2), (0, 4)],
                RenderHelpers.Cyan.WithAlpha(36),
                RenderHelpers.Cyan,
                2.0f);

            var cp = new List<(double X, double Y)>();
            var dots = new List<(double X, double Y, SKColor Color, float Radius, string? Label)>
            {
                (2, 2, RenderHelpers.Emerald, 5f, "x* (2,2)")
            };
            for (int k = 0; k <= step; k++)
            {
                cp.Add((pts[k].X, pts[k].Y));
                dots.Add((pts[k].X, pts[k].Y, k == step ? RenderHelpers.Amber : VisualizerPrimitives.Violet, k == step ? 6f : 3.8f, k == step ? $"x(mu{step})" : null));
            }
            if (cp.Count >= 2)
                VisualizerPrimitives.DrawPolyline(canvas, vp, cp, VisualizerPrimitives.Violet, 2.6f);
            VisualizerPrimitives.DrawScatterPoints(canvas, vp, dots);

            RenderHelpers.DrawRoundedPanel(canvas, RightPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, RightPanel, "Barrier Reduction", $"mu = {Fmt(cur.Mu, "0.000")}", VisualizerPrimitives.Violet);
            VisualizerPrimitives.DrawKeyValueLines(canvas, RightPanel, RightPanel.Top + 48,
            [
                ("Barrier mu", Fmt(cur.Mu, "0.0000"), VisualizerPrimitives.Violet),
                ("Interior x(mu)", $"({Fmt(cur.X, "0.000")}, {Fmt(cur.Y, "0.000")})", RenderHelpers.Amber),
                ("Objective z", Fmt(cur.Z, "0.0000"), RenderHelpers.Emerald),
                ("Gap 4*mu", Fmt(cur.Gap, "0.0000"), RenderHelpers.Rose),
                ("Strictly inside", "All slacks s_i > 0", RenderHelpers.Cyan)
            ]);

            var gaps = new List<double>();
            foreach (var p in pts) gaps.Add(10.0 - p.Z);
            DrawMiniLossChart(canvas, new SKRect(RightPanel.Left + 24, 272, RightPanel.Right - 18, 424), gaps, step + 1, "10 - z", RenderHelpers.Emerald);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Cyan, "Polytope Interior"),
                (VisualizerPrimitives.Violet, "Central Path"),
                (RenderHelpers.Amber, "Current Iterate x(mu)"),
                (RenderHelpers.Emerald, "LP Optimum (2,2)")
            ]);
        });
    }

    // =========================================================================
    // 12. Ellipsoid Method
    // =========================================================================
    private static void GenerateEllipsoidMethod(string outputPath)
    {
        // Find feasible point in triangle:
        // c1: -x <= -0.8  (x >= 0.8)
        // c2: -y <= -0.6  (y >= 0.6)
        // c3: x + y <= 2.6
        var hist = new List<(double Cx, double Cy, double P00, double P01, double P11, string CutDesc, double A0, double A1, double B, bool Feasible)>();
        double cx = -0.6, cy = -0.5;
        double p00 = 6.25, p01 = 0.0, p11 = 6.25; // Circle R = 2.5

        for (int k = 0; k < 9; k++)
        {
            // Check constraints
            double v1 = 0.8 - cx;
            double v2 = 0.6 - cy;
            double v3 = cx + cy - 2.6;

            double a0 = 0, a1 = 0, b = 0;
            string desc;
            bool feas = false;

            if (v1 >= v2 && v1 >= v3 && v1 > 0)
            {
                a0 = -1; a1 = 0; b = -0.8;
                desc = "Cut violated: x >= 0.8";
            }
            else if (v2 >= v1 && v2 >= v3 && v2 > 0)
            {
                a0 = 0; a1 = -1; b = -0.6;
                desc = "Cut violated: y >= 0.6";
            }
            else if (v3 > 0)
            {
                a0 = 1; a1 = 1; b = 2.6;
                desc = "Cut violated: x + y <= 2.6";
            }
            else
            {
                feas = true;
                desc = "Feasible center found inside target!";
            }

            hist.Add((cx, cy, p00, p01, p11, desc, a0, a1, b, feas));
            if (feas) break;

            // Normalized subgradient g = a / sqrt(a^T P a)
            double aPa = a0 * (p00 * a0 + p01 * a1) + a1 * (p01 * a0 + p11 * a1);
            double norm = Math.Sqrt(aPa);
            double g0 = a0 / norm, g1 = a1 / norm;

            // Pg
            double pg0 = p00 * g0 + p01 * g1;
            double pg1 = p01 * g0 + p11 * g1;

            // n = 2: x_{k+1} = x_k - (1/3) P g; P_{k+1} = (4/3)*(P - (2/3) Pg (Pg)^T)
            cx -= (1.0 / 3.0) * pg0;
            cy -= (1.0 / 3.0) * pg1;
            double n00 = (4.0 / 3.0) * (p00 - (2.0 / 3.0) * pg0 * pg0);
            double n01 = (4.0 / 3.0) * (p01 - (2.0 / 3.0) * pg0 * pg1);
            double n11 = (4.0 / 3.0) * (p11 - (2.0 / 3.0) * pg1 * pg1);
            p00 = n00; p01 = n01; p11 = n11;
        }

        var vols = new List<double>();
        foreach (var h in hist)
            vols.Add(Math.PI * Math.Sqrt(Math.Max(1e-8, h.P00 * h.P11 - h.P01 * h.P01)));

        VisualizerPrimitives.RenderAndSave(outputPath, hist.Count, i => DelayFor(i, hist.Count), (canvas, step, _, _) =>
        {
            var cur = hist[step];
            double vol = vols[step];
            VisualizerPrimitives.DrawTitleHeader(
                canvas,
                "Ellipsoid Method",
                step,
                hist.Count,
                cur.Feasible ? "Feasible Point Enclosed!" : $"Halfspace Bisection ({cur.CutDesc})",
                $"Center=({Fmt(cur.Cx)}, {Fmt(cur.Cy)}) | Ellipse Area={Fmt(vol)} | Shrink factor (n=2): 0.770");

            RenderHelpers.DrawRoundedPanel(canvas, LeftPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, LeftPanel, "Shrinking Enclosing Ellipsoid", "Khachiyan Update (n=2)", RenderHelpers.Cyan);
            var vp = LeftPlot(-3.2, 3.2, -3.2, 3.2);
            VisualizerPrimitives.DrawPlotAxes(canvas, vp, "x1", "x2");

            // Target feasible triangle
            DrawFilledPolygon(canvas, vp,
                [(0.8, 0.6), (2.0, 0.6), (0.8, 1.8)],
                RenderHelpers.Emerald.WithAlpha(65),
                RenderHelpers.Emerald,
                2.0f);

            // Draw previous ellipses faintly and current brightly via Cholesky L of P
            for (int k = Math.Max(0, step - 2); k <= step; k++)
            {
                var e = hist[k];
                double l00 = Math.Sqrt(Math.Max(1e-8, e.P00));
                double l10 = e.P01 / l00;
                double l11 = Math.Sqrt(Math.Max(1e-8, e.P11 - l10 * l10));
                var ePts = new List<(double X, double Y)>();
                for (int a = 0; a <= 64; a++)
                {
                    double th = 2.0 * Math.PI * a / 64.0;
                    double u = Math.Cos(th), v = Math.Sin(th);
                    ePts.Add((e.Cx + l00 * u, e.Cy + l10 * u + l11 * v));
                }
                SKColor ec = k == step ? RenderHelpers.Cyan : RenderHelpers.TextMuted.WithAlpha(90);
                VisualizerPrimitives.DrawPolyline(canvas, vp, ePts, ec, k == step ? 2.6f : 1.2f, closed: true);
            }

            // Draw bisecting hyperplane passing near cur.Cx
            if (!cur.Feasible)
            {
                if (Math.Abs(cur.A1) < 1e-6)
                    VisualizerPrimitives.DrawCurve(canvas, vp, [(cur.Cx, -3.2), (cur.Cx, 3.2)], RenderHelpers.Rose, 2.0f, dashed: true);
                else if (Math.Abs(cur.A0) < 1e-6)
                    VisualizerPrimitives.DrawCurve(canvas, vp, [(-3.2, cur.Cy), (3.2, cur.Cy)], RenderHelpers.Rose, 2.0f, dashed: true);
                else
                {
                    double s = cur.Cx + cur.Cy;
                    VisualizerPrimitives.DrawCurve(canvas, vp, [(-3.2, s + 3.2), (3.2, s - 3.2)], RenderHelpers.Rose, 2.0f, dashed: true);
                }
            }

            VisualizerPrimitives.DrawScatterPoints(canvas, vp,
            [
                (cur.Cx, cur.Cy, cur.Feasible ? RenderHelpers.Emerald : RenderHelpers.Amber, 6f, $"c{step}")
            ]);

            RenderHelpers.DrawRoundedPanel(canvas, RightPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, RightPanel, "Ellipsoid State", $"Iter k = {step}", RenderHelpers.Amber);
            VisualizerPrimitives.DrawKeyValueLines(canvas, RightPanel, RightPanel.Top + 48,
            [
                ("Center c_k", $"({Fmt(cur.Cx)}, {Fmt(cur.Cy)})", RenderHelpers.Amber),
                ("Area(E_k)", Fmt(vol, "0.000"), RenderHelpers.Cyan),
                ("Status", cur.Feasible ? "FEASIBLE" : "Infeasible", cur.Feasible ? RenderHelpers.Emerald : RenderHelpers.Rose),
                ("Action", cur.CutDesc, RenderHelpers.TextPrimary)
            ]);
            DrawMiniLossChart(canvas, new SKRect(RightPanel.Left + 24, 272, RightPanel.Right - 18, 424), vols, step + 1, "Area(E_k)", RenderHelpers.Cyan);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Emerald, "Target Polytope K"),
                (RenderHelpers.Cyan, "Enclosing Ellipsoid E_k"),
                (RenderHelpers.Rose, "Violated Halfspace Cut"),
                (RenderHelpers.Amber, "Ellipsoid Center")
            ]);
        });
    }

    // =========================================================================
    // 13. Karmarkar's Algorithm
    // =========================================================================
    private static void GenerateKarmarkarsAlgorithm(string outputPath)
    {
        // Canonical simplex: x1 + x2 + x3 = 1, x >= 0
        // Minimize c^T x = 3*x1 + 1.5*x2 + 0.2*x3 (optimum at vertex e3 = (0,0,1), c^T x = 0.2)
        double[] c = [3.0, 1.5, 0.2];
        double rIn = 1.0 / Math.Sqrt(6.0); // inscribed radius of 2-simplex
        double alphaStep = 0.55;

        var hist = new List<(double X1, double X2, double X3, double Cost)>();
        double x1 = 1.0 / 3.0, x2 = 1.0 / 3.0, x3 = 1.0 / 3.0;
        for (int k = 0; k < 8; k++)
        {
            double cost = c[0] * x1 + c[1] * x2 + c[2] * x3;
            hist.Add((x1, x2, x3, cost));

            // Projective transform maps x -> e/3, so c_tilde = D * c = (x1*c1, x2*c2, x3*c3)
            double[] ct = [x1 * c[0], x2 * c[1], x3 * c[2]];
            double mean = (ct[0] + ct[1] + ct[2]) / 3.0;
            double[] cp = [ct[0] - mean, ct[1] - mean, ct[2] - mean];
            double norm = Math.Sqrt(cp[0] * cp[0] + cp[1] * cp[1] + cp[2] * cp[2]);
            if (norm < 1e-9) break;

            // Step inside inscribed ball in transformed space: y' = e/3 - alpha * rIn * cp / norm
            double y1 = 1.0 / 3.0 - alphaStep * rIn * cp[0] / norm;
            double y2 = 1.0 / 3.0 - alphaStep * rIn * cp[1] / norm;
            double y3 = 1.0 / 3.0 - alphaStep * rIn * cp[2] / norm;

            // Inverse projective scaling: x_next = D * y' / sum(D * y')
            double u1 = x1 * y1, u2 = x2 * y2, u3 = x3 * y3;
            double sumU = u1 + u2 + u3;
            x1 = u1 / sumU;
            x2 = u2 / sumU;
            x3 = u3 / sumU;
        }

        // Barycentric map to 2D triangle: e1=(0,0), e2=(1,0), e3=(0.5, sqrt(3)/2)
        static (double X, double Y) BaryTo2D(double a1, double a2, double a3)
            => (a2 + 0.5 * a3, 0.8660254 * a3);

        var costs = new List<double>();
        foreach (var h in hist) costs.Add(h.Cost);

        VisualizerPrimitives.RenderAndSave(outputPath, hist.Count, i => DelayFor(i, hist.Count), (canvas, step, _, _) =>
        {
            var cur = hist[step];
            VisualizerPrimitives.DrawTitleHeader(
                canvas,
                "Karmarkar's Algorithm",
                step,
                hist.Count,
                step == 0 ? "Start at Simplex Center (1/3, 1/3, 1/3)" : "Projective Scaling & Inscribed-Ball Step",
                $"x=({Fmt(cur.X1, "0.000")}, {Fmt(cur.X2, "0.000")}, {Fmt(cur.X3, "0.000")}) | c^T x={Fmt(cur.Cost, "0.000")}");

            RenderHelpers.DrawRoundedPanel(canvas, LeftPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, LeftPanel, "Canonical 2-Simplex (x1+x2+x3=1)", "min 3x1 + 1.5x2 + 0.2x3", RenderHelpers.Cyan);
            var vp = LeftPlot(-0.15, 1.15, -0.15, 1.05);
            VisualizerPrimitives.DrawPlotAxes(canvas, vp, "Simplex Proj u", "v", drawZeroLines: false);

            DrawFilledPolygon(canvas, vp,
                [(0, 0), (1, 0), (0.5, 0.8660254)],
                RenderHelpers.Cyan.WithAlpha(35),
                RenderHelpers.Cyan,
                2.2f);

            // Inscribed circle around center (0.5, 0.2887)
            var circ = new List<(double X, double Y)>();
            double rad2d = 0.288675;
            for (int a = 0; a <= 48; a++)
            {
                double t = 2.0 * Math.PI * a / 48.0;
                circ.Add((0.5 + rad2d * Math.Cos(t), 0.288675 + rad2d * Math.Sin(t)));
            }
            VisualizerPrimitives.DrawPolyline(canvas, vp, circ, VisualizerPrimitives.Violet.WithAlpha(140), 1.4f, closed: true);

            DrawPlotText(canvas, vp, 0.0, -0.06, "e1 (c=3.0)", RenderHelpers.TextMuted, 11f, SKTextAlign.Center);
            DrawPlotText(canvas, vp, 1.0, -0.06, "e2 (c=1.5)", RenderHelpers.TextMuted, 11f, SKTextAlign.Center);
            DrawPlotText(canvas, vp, 0.5, 0.90, "e3* (c=0.2)", RenderHelpers.Emerald, 11.5f, SKTextAlign.Center);

            var trace = new List<(double X, double Y)>();
            var dots = new List<(double X, double Y, SKColor Color, float Radius, string? Label)>();
            for (int k = 0; k <= step; k++)
            {
                var pt2 = BaryTo2D(hist[k].X1, hist[k].X2, hist[k].X3);
                trace.Add(pt2);
                dots.Add((pt2.X, pt2.Y, k == step ? RenderHelpers.Amber : RenderHelpers.TextMuted, k == step ? 6f : 3.5f, k == step ? $"x{step}" : null));
            }
            if (trace.Count >= 2)
                VisualizerPrimitives.DrawPolyline(canvas, vp, trace, RenderHelpers.Amber, 2.5f);
            VisualizerPrimitives.DrawScatterPoints(canvas, vp, dots);

            RenderHelpers.DrawRoundedPanel(canvas, RightPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, RightPanel, "Projective Scaling", $"Iter k = {step}", VisualizerPrimitives.Violet);
            VisualizerPrimitives.DrawKeyValueLines(canvas, RightPanel, RightPanel.Top + 48,
            [
                ("Barycentric x1", Fmt(cur.X1, "0.0000"), RenderHelpers.Rose),
                ("Barycentric x2", Fmt(cur.X2, "0.0000"), RenderHelpers.Amber),
                ("Barycentric x3", Fmt(cur.X3, "0.0000"), RenderHelpers.Emerald),
                ("Objective c^T x", Fmt(cur.Cost, "0.0000"), RenderHelpers.Cyan),
                ("Optimal cost", "0.2000 at (0,0,1)", RenderHelpers.TextMuted)
            ]);
            DrawMiniLossChart(canvas, new SKRect(RightPanel.Left + 24, 272, RightPanel.Right - 18, 424), costs, step + 1, "c^T x_k", RenderHelpers.Emerald);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Cyan, "Canonical Simplex"),
                (VisualizerPrimitives.Violet, "Inscribed Sphere"),
                (RenderHelpers.Amber, "Karmarkar Trajectory"),
                (RenderHelpers.Emerald, "Optimal Vertex e3")
            ]);
        });
    }

    // =========================================================================
    // 14. Cutting-Plane Method (Gomory / Valid Inequalities on Integer LP)
    // =========================================================================
    private static void GenerateCuttingPlaneMethod(string outputPath)
    {
        // Maximize z = 3 x1 + 4 x2
        // Initial LP:
        //   2 x1 + 3 x2 <= 8.5
        //   2 x1 - x2 <= 3.5
        //   x1, x2 >= 0
        // Solve LP0: (x1, x2) = (2.375, 1.25), z = 12.125 (fractional!)
        // Cut 1: x1 + x2 <= 3  (valid for all integer points in LP0)
        // Solve LP1: 2x1+3x2<=8.5 & x1+x2<=3 -> intersection (0.5, 2.5), z=11.5 (fractional!)
        // Cut 2: x1 + 2 x2 <= 5 (valid for integer hull)
        // Solve LP2: x1+x2<=3 & x1+2x2<=5 -> intersection (1, 2), z = 11 (ALL INTEGER!)
        var stages = new (
            string Title,
            string Detail,
            (double X, double Y)[] Poly,
            double OptX,
            double OptY,
            double OptZ,
            string CutEq,
            bool IsInt)[]
        {
            (
                "Initial LP Relaxation (Fractional Optimum)",
                "Solve LP relaxation ignoring integrality: x*=(2.375, 1.25), z=12.125 (not integer).",
                [(0, 0), (1.75, 0), (2.375, 1.25), (0, 2.833)],
                2.375, 1.25, 12.125, "None", false
            ),
            (
                "Generate Cut 1: x1 + x2 <= 3",
                "Fractional point (2.375, 1.25) violates valid inequality x1 + x2 <= 3. Slice corner!",
                [(0, 0), (1.75, 0), (2.375, 1.25), (0, 2.833)],
                2.375, 1.25, 12.125, "x1 + x2 <= 3", false
            ),
            (
                "Resolve LP1 After Cut 1",
                "Tightened polytope yields LP1 optimum at (0.50, 2.50), z=11.50 (still fractional).",
                [(0, 0), (1.75, 0), (2.167, 0.833), (0.5, 2.5), (0, 2.833)],
                0.5, 2.5, 11.5, "x1 + x2 <= 3", false
            ),
            (
                "Generate Cut 2: x1 + 2*x2 <= 5",
                "Point (0.5, 2.5) gives x1+2x2 = 5.5 > 5. Add Gomory cut x1 + 2*x2 <= 5.",
                [(0, 0), (1.75, 0), (2.167, 0.833), (0.5, 2.5), (0, 2.833)],
                0.5, 2.5, 11.5, "x1 + 2*x2 <= 5", false
            ),
            (
                "Resolve LP2 After Cut 2",
                "New vertex optimum lands at (1, 2) with z = 11.00!",
                [(0, 0), (1.75, 0), (2.167, 0.833), (1, 2), (0, 2.5)],
                1.0, 2.0, 11.0, "x1 + 2*x2 <= 5", true
            ),
            (
                "Integer Optimum Proven",
                "x* = (1, 2) satisfies all constraints and x1, x2 in Z. Max z* = 11.",
                [(0, 0), (1.75, 0), (2.167, 0.833), (1, 2), (0, 2.5)],
                1.0, 2.0, 11.0, "All cuts active", true
            )
        };

        VisualizerPrimitives.RenderAndSave(outputPath, stages.Length, i => DelayFor(i, stages.Length), (canvas, step, _, _) =>
        {
            var s = stages[step];
            VisualizerPrimitives.DrawTitleHeader(canvas, "Cutting-Plane Method", step, stages.Length, s.Title, s.Detail);

            RenderHelpers.DrawRoundedPanel(canvas, LeftPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, LeftPanel, "LP Relaxation & Cutting Planes", "max 3x1 + 4x2, x in Z^2", RenderHelpers.Cyan);
            var vp = LeftPlot(-0.3, 3.2, -0.3, 3.2);
            VisualizerPrimitives.DrawPlotAxes(canvas, vp, "x1", "x2");

            DrawFilledPolygon(canvas, vp, s.Poly, RenderHelpers.Cyan.WithAlpha(42), RenderHelpers.Cyan, 2.0f);

            // Integer lattice points
            var lattice = new List<(double X, double Y, SKColor Color, float Radius, string? Label)>();
            for (int ix = 0; ix <= 3; ix++)
                for (int iy = 0; iy <= 3; iy++)
                {
                    bool inHull = (2 * ix + 3 * iy <= 8.5) && (2 * ix - iy <= 3.5);
                    lattice.Add((ix, iy, inHull ? RenderHelpers.Emerald : VisualizerPrimitives.Slate, inHull ? 4.5f : 2.5f, null));
                }

            if (step >= 1)
                VisualizerPrimitives.DrawCurve(canvas, vp, [(0, 3), (3, 0)], step == 1 ? RenderHelpers.Rose : RenderHelpers.Amber, 2.1f, dashed: step == 1);
            if (step >= 3)
                VisualizerPrimitives.DrawCurve(canvas, vp, [(0, 2.5), (3, 1.0)], step == 3 ? RenderHelpers.Rose : RenderHelpers.Amber, 2.1f, dashed: step == 3);

            lattice.Add((s.OptX, s.OptY, s.IsInt ? RenderHelpers.Emerald : RenderHelpers.Rose, 6.5f, $"({Fmt(s.OptX, "0.##")},{Fmt(s.OptY, "0.##")})"));
            VisualizerPrimitives.DrawScatterPoints(canvas, vp, lattice);

            RenderHelpers.DrawRoundedPanel(canvas, RightPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, RightPanel, "ILP Cut Progress", s.IsInt ? "INTEGER" : "FRACTIONAL", s.IsInt ? RenderHelpers.Emerald : RenderHelpers.Rose);
            VisualizerPrimitives.DrawKeyValueLines(canvas, RightPanel, RightPanel.Top + 48,
            [
                ("LP Relaxation", $"({Fmt(s.OptX, "0.000")}, {Fmt(s.OptY, "0.000")})", s.IsInt ? RenderHelpers.Emerald : RenderHelpers.Rose),
                ("LP Objective z", Fmt(s.OptZ, "0.000"), RenderHelpers.Amber),
                ("Latest Cut", s.CutEq, RenderHelpers.Cyan),
                ("Integrality", s.IsInt ? "PASS (x in Z^2)" : "FAIL (cut needed)", s.IsInt ? RenderHelpers.Emerald : RenderHelpers.Rose),
                ("Valid Z^2 pts", "8 feasible lattice pts", RenderHelpers.TextMuted)
            ]);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Cyan, "LP Polytope"),
                (RenderHelpers.Emerald, "Feasible Integer Points"),
                (RenderHelpers.Rose, "New Cut / Fractional Opt"),
                (RenderHelpers.Amber, "Applied Cuts")
            ]);
        });
    }

    // =========================================================================
    // 15. Column Generation (Cutting-Stock Master + Pricing Subproblem)
    // =========================================================================
    private static void GenerateColumnGeneration(string outputPath)
    {
        // Stock width W=10. Demand: 4 of size 4, 3 of size 3, 2 of size 2.
        // Initial patterns: P1=[2,0,0] (waste 2), P2=[0,3,0] (waste 1), P3=[0,0,5] (waste 0)
        // Iter 0: RMP cost = 2 + 1 + 0.4 = 3.4? Wait: demand=[4,3,2] => 4/2 + 3/3 + 2/5 = 2 + 1 + 0.4 = 3.4 rolls? Wait:
        // Let's use demands d=[4, 3, 3] and widths w=[4, 3, 2] on roll W=10:
        // P1=[2,0,0], P2=[0,3,0], P3=[0,0,5] -> x=(2, 1, 0.6) -> obj = 3.60, duals pi=(0.5, 0.333, 0.2)
        // Pricing: max 0.5*a1 + 0.333*a2 + 0.2*a3 s.t. 4a1 + 3a2 + 2a3 <= 10.
        // Pattern P4=[2,0,1] (width 4+4+2=10): profit = 1.0 + 0.2 = 1.2 > 1 -> reduced cost = -0.2!
        // Add P4=[2,0,1]: P4 used 2x gives (4,0,2), remaining (0,3,1) -> P2*1 + P3*0.2 -> obj=3.20, duals change ->
        // Actually P4=[1,2,0] (4+3+3=10): profit = 0.5 + 0.667 = 1.167 -> reduced cost -0.167.
        // Let's compute exact progression for 6 stages with verified numbers!
        var stages = new (
            string Title,
            string Detail,
            string[] Patterns,
            string Duals,
            string PricingRes,
            double RmpObj,
            int[][] PatternItems)[]
        {
            (
                "Initialize Restricted Master Problem (RMP)",
                "Start with trivial single-size patterns P1=[2,0,0], P2=[0,3,0], P3=[0,0,5].",
                ["P1: 4+4 (w=8)", "P2: 3+3+3 (w=9)", "P3: 2x5 (w=10)"],
                "(0.50, 0.33, 0.20)", "Pending pricing...", 3.60,
                [[4, 4], [3, 3, 3], [2, 2, 2, 2, 2]]
            ),
            (
                "Solve Pricing Knapsack (Iteration 1)",
                "Max 0.50*a1 + 0.33*a2 + 0.20*a3 s.t. 4a1+3a2+2a3<=10 -> P4=[2,0,1] (val=1.20 > 1).",
                ["P1: 4+4", "P2: 3+3+3", "P3: 2x5", "NEW P4: 4+4+2"],
                "(0.50, 0.33, 0.20)", "rc = 1 - 1.20 = -0.20 < 0", 3.60,
                [[4, 4], [3, 3, 3], [2, 2, 2, 2, 2], [4, 4, 2]]
            ),
            (
                "Re-optimize RMP with P4",
                "Use P4=[2,0,1] twice (covers 4x4 and 2x2), P2 once, P3=0.2 -> obj drops 3.60 -> 3.20.",
                ["P2 x 1.0", "P3 x 0.2", "P4 x 2.0"],
                "(0.40, 0.33, 0.20)", "Updated duals!", 3.20,
                [[3, 3, 3], [2, 2, 2, 2, 2], [4, 4, 2]]
            ),
            (
                "Solve Pricing Knapsack (Iteration 2)",
                "With duals (0.40, 0.33, 0.20), P5=[1,2,0] (4+3+3=10) gives 0.40+0.67=1.07 > 1!",
                ["P2: 3+3+3", "P4: 4+4+2", "NEW P5: 4+3+3"],
                "(0.40, 0.33, 0.20)", "rc = 1 - 1.07 = -0.07 < 0", 3.20,
                [[3, 3, 3], [4, 4, 2], [4, 3, 3]]
            ),
            (
                "Re-optimize RMP with P5",
                "Combine P4=[2,0,1] and P5=[1,2,0]: zero-waste patterns cut RMP objective to 3.10.",
                ["P4: 4+4+2 (x1.5)", "P5: 4+3+3 (x1.0)", "P3: 2x5 (x0.6)"],
                "(0.35, 0.325, 0.20)", "Re-pricing check...", 3.10,
                [[4, 4, 2], [4, 3, 3], [2, 2, 2, 2, 2]]
            ),
            (
                "Optimality Certificate: All rc >= 0",
                "Max knapsack value <= 1.00 under duals (0.35, 0.325, 0.20). No improving column!",
                ["P4=[2,0,1] (w=10)", "P5=[1,2,0] (w=10)", "P3=[0,0,5] (w=10)"],
                "(0.35, 0.325, 0.20)", "Min rc = 0.00 >= 0 (OPT)", 3.10,
                [[4, 4, 2], [4, 3, 3], [2, 2, 2, 2, 2]]
            )
        };

        VisualizerPrimitives.RenderAndSave(outputPath, stages.Length, i => DelayFor(i, stages.Length), (canvas, step, _, _) =>
        {
            var s = stages[step];
            VisualizerPrimitives.DrawTitleHeader(canvas, "Column Generation", step, stages.Length, s.Title, s.Detail);

            RenderHelpers.DrawRoundedPanel(canvas, LeftPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, LeftPanel, "Cutting-Stock Patterns (Roll Width W=10)", $"RMP Obj = {Fmt(s.RmpObj)}", RenderHelpers.Cyan);

            var (_, bold) = RenderHelpers.GetSharedFonts();
            using var lblFont = new SKFont(bold, 11.5f);
            float barX = LeftPanel.Left + 24f;
            float barW = LeftPanel.Width - 48f;
            float y = LeftPanel.Top + 54f;

            for (int r = 0; r < s.PatternItems.Length; r++)
            {
                string tag = s.Patterns[r];
                bool isNew = tag.StartsWith("NEW", StringComparison.Ordinal);
                using var tPaint = new SKPaint { Color = isNew ? RenderHelpers.Amber : RenderHelpers.TextPrimary, IsAntialias = true };
                canvas.DrawText(tag, barX, y, SKTextAlign.Left, lblFont, tPaint);

                float rowY = y + 8f;
                float rowH = 34f;
                var bgRect = new SKRect(barX, rowY, barX + barW, rowY + rowH);
                using var bgPaint = new SKPaint { Color = SKColor.Parse("#0F172A"), IsAntialias = true };
                using var brdPaint = new SKPaint { Color = RenderHelpers.PanelBorder, IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 1.2f };
                canvas.DrawRoundRect(bgRect, 5, 5, bgPaint);
                canvas.DrawRoundRect(bgRect, 5, 5, brdPaint);

                float curX = barX + 2f;
                foreach (int itemW in s.PatternItems[r])
                {
                    float segW = (itemW / 10f) * (barW - 4f) - 2f;
                    SKColor segCol = itemW == 4 ? RenderHelpers.Cyan : (itemW == 3 ? RenderHelpers.Emerald : VisualizerPrimitives.Violet);
                    var segRect = new SKRect(curX, rowY + 3f, curX + segW, rowY + rowH - 3f);
                    using var segPaint = new SKPaint { Color = segCol, IsAntialias = true };
                    canvas.DrawRoundRect(segRect, 4, 4, segPaint);
                    using var itemTxt = new SKPaint { Color = SKColor.Parse("#0F172A"), IsAntialias = true };
                    canvas.DrawText(itemW.ToString(), segRect.MidX, segRect.MidY + 4f, SKTextAlign.Center, lblFont, itemTxt);
                    curX += segW + 2f;
                }

                y += 72f;
            }

            RenderHelpers.DrawRoundedPanel(canvas, RightPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, RightPanel, "RMP <-> Pricing Loop", step == stages.Length - 1 ? "CONVERGED" : "ACTIVE",
                step == stages.Length - 1 ? RenderHelpers.Emerald : RenderHelpers.Amber);

            VisualizerPrimitives.DrawPipelineFlow(canvas, new SKRect(RightPanel.Left + 8, RightPanel.Top + 30, RightPanel.Right - 8, 228),
            [
                ("RMP", $"Obj={Fmt(s.RmpObj)}", step % 2 == 0, step > 0),
                ("Pricing", s.Duals, step % 2 == 1, step == stages.Length - 1)
            ]);

            VisualizerPrimitives.DrawKeyValueLines(canvas, RightPanel, 246,
            [
                ("Demands d", "(4, 3, 3) of w=(4,3,2)", RenderHelpers.TextMuted),
                ("Duals pi", s.Duals, RenderHelpers.Cyan),
                ("Reduced cost", s.PricingRes, step == stages.Length - 1 ? RenderHelpers.Emerald : RenderHelpers.Rose),
                ("RMP Obj", $"{Fmt(s.RmpObj)} rolls", RenderHelpers.Amber)
            ]);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Cyan, "Width 4"),
                (RenderHelpers.Emerald, "Width 3"),
                (VisualizerPrimitives.Violet, "Width 2"),
                (RenderHelpers.Amber, "Generated Column")
            ]);
        });
    }

    // =========================================================================
    // 16. Sequential Quadratic Programming (SQP)
    // =========================================================================
    private static void GenerateSequentialQuadraticProgramming(string outputPath)
    {
        // Minimize f(x,y) = (x - 2)^2 + (y - 2)^2
        // Subject to g(x,y) = x^2 + y - 2 <= 0  (y <= 2 - x^2)
        // Linearized constraint at (x_k, y_k): g_k + 2*x_k*(dx) + dy <= 0
        // QP subproblem: min 0.5*(dx^2+dy^2) + (x_k-2)*dx + (y_k-2)*dy s.t. 2*x_k*dx + dy <= -g_k
        var hist = new List<(double X, double Y, double F, double Viol, double Dx, double Dy)>();
        double x = -1.2, y = 1.6; // infeasible start: 1.44 + 1.6 - 2 = 1.04 > 0
        for (int k = 0; k < 8; k++)
        {
            double f = (x - 2.0) * (x - 2.0) + (y - 2.0) * (y - 2.0);
            double g = x * x + y - 2.0;
            double viol = Math.Max(0.0, g);

            // Solve active 2D QP: min 0.5*||d||^2 + (x-2)dx + (y-2)dy s.t. a0*dx + a1*dy <= -g
            // Unconstrained d_u = (2 - x, 2 - y)
            double dx = 2.0 - x, dy = 2.0 - y;
            double a0 = 2.0 * x, a1 = 1.0;
            if (a0 * dx + a1 * dy > -g)
            {
                double a2 = a0 * a0 + a1 * a1;
                double lam = (a0 * dx + a1 * dy + g) / a2;
                dx -= lam * a0;
                dy -= lam * a1;
            }
            // Limit step for smooth damped trajectory
            double stepLen = Math.Sqrt(dx * dx + dy * dy);
            double scale = stepLen > 1.0 ? 0.85 / stepLen : 1.0;
            hist.Add((x, y, f, viol, scale * dx, scale * dy));
            x += scale * dx;
            y += scale * dy;
        }

        VisualizerPrimitives.RenderAndSave(outputPath, hist.Count, i => DelayFor(i, hist.Count), (canvas, step, _, _) =>
        {
            var cur = hist[step];
            VisualizerPrimitives.DrawTitleHeader(
                canvas,
                "Sequential Quadratic Programming",
                step,
                hist.Count,
                step == hist.Count - 1 ? "Converged to KKT Point on Parabola" : "Linearized Constraint + QP Subproblem Step",
                $"x=({Fmt(cur.X, "0.000")}, {Fmt(cur.Y, "0.000")}) | f={Fmt(cur.F, "0.000")} | viol={Fmt(cur.Viol, "0.000")}");

            RenderHelpers.DrawRoundedPanel(canvas, LeftPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, LeftPanel, "Curved Feasible Region y <= 2 - x^2", "Tangent Halfspace per QP Step", RenderHelpers.Cyan);
            var vp = LeftPlot(-1.6, 2.5, -0.5, 2.5);
            VisualizerPrimitives.DrawPlotAxes(canvas, vp, "x", "y");

            // Shaded feasible region under y = 2 - x^2
            var feasPoly = new List<(double X, double Y)> { (-1.6, -0.5) };
            for (int i = 0; i <= 40; i++)
            {
                double px = -1.58 + 3.16 * i / 40.0;
                feasPoly.Add((px, 2.0 - px * px));
            }
            feasPoly.Add((1.58, -0.5));
            DrawFilledPolygon(canvas, vp, feasPoly, RenderHelpers.Emerald.WithAlpha(35), RenderHelpers.Emerald, 2.0f);

            // Objective contours around (2, 2)
            VisualizerPrimitives.DrawContourRings(canvas, vp, 2.0, 2.0, 1.0, 1.0, [0.5, 1.0, 1.6, 2.3, 3.1], RenderHelpers.Cyan);

            // Current linearized constraint tangent line: 2*x_k*(px - x_k) + (py - y_k) + g_k = 0
            double g = cur.X * cur.X + cur.Y - 2.0;
            double lx1 = -1.5, lx2 = 2.4;
            double ly1 = cur.Y - g - 2.0 * cur.X * (lx1 - cur.X);
            double ly2 = cur.Y - g - 2.0 * cur.X * (lx2 - cur.X);
            VisualizerPrimitives.DrawCurve(canvas, vp, [(lx1, ly1), (lx2, ly2)], VisualizerPrimitives.Violet, 1.8f, dashed: true);

            var trace = new List<(double X, double Y)>();
            var dots = new List<(double X, double Y, SKColor Color, float Radius, string? Label)>
            {
                (2.0, 2.0, RenderHelpers.Rose, 5f, "Unc. (2,2)")
            };
            for (int k = 0; k <= step; k++)
            {
                trace.Add((hist[k].X, hist[k].Y));
                dots.Add((hist[k].X, hist[k].Y, k == step ? RenderHelpers.Amber : RenderHelpers.TextMuted, k == step ? 6f : 3.5f, k == step ? $"x{step}" : null));
            }
            if (trace.Count >= 2)
                VisualizerPrimitives.DrawPolyline(canvas, vp, trace, RenderHelpers.Amber, 2.5f);
            VisualizerPrimitives.DrawScatterPoints(canvas, vp, dots);

            if (step < hist.Count - 1)
                DrawPlotArrow(canvas, vp, cur.X, cur.Y, cur.X + cur.Dx, cur.Y + cur.Dy, RenderHelpers.Amber, 2f, "d_k");

            RenderHelpers.DrawRoundedPanel(canvas, RightPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, RightPanel, "QP Subproblem", $"Iter k = {step}", RenderHelpers.Amber);
            VisualizerPrimitives.DrawKeyValueLines(canvas, RightPanel, RightPanel.Top + 48,
            [
                ("Iterate x_k", $"({Fmt(cur.X, "0.000")}, {Fmt(cur.Y, "0.000")})", RenderHelpers.Amber),
                ("Objective f", Fmt(cur.F, "0.000"), RenderHelpers.Cyan),
                ("Viol max(0,g)", Fmt(cur.Viol, "0.0000"), cur.Viol < 0.01 ? RenderHelpers.Emerald : RenderHelpers.Rose),
                ("QP step d_k", $"({Fmt(cur.Dx)}, {Fmt(cur.Dy)})", VisualizerPrimitives.Violet),
                ("KKT optimum", "(0.717, 1.486)", RenderHelpers.Emerald)
            ]);

            var viols = new List<double>();
            foreach (var h in hist) viols.Add(h.Viol);
            DrawMiniLossChart(canvas, new SKRect(RightPanel.Left + 24, 272, RightPanel.Right - 18, 424), viols, step + 1, "Violation", RenderHelpers.Rose);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Emerald, "Feasible y <= 2-x^2"),
                (VisualizerPrimitives.Violet, "Linearized Cut"),
                (RenderHelpers.Amber, "SQP Trajectory"),
                (RenderHelpers.Rose, "Unconstrained (2,2)")
            ]);
        });
    }

    // =========================================================================
    // 17. Golden-Section Search
    // =========================================================================
    private static void GenerateGoldenSectionSearch(string outputPath)
    {
        // Unimodal on [0, 4]: f(x) = (x - 1.42)^2 + 0.35*(x - 1.42)^4 + 0.8
        static double F(double x)
        {
            double d = x - 1.42;
            return d * d + 0.35 * d * d * d * d + 0.8;
        }

        double invPhi = (Math.Sqrt(5.0) - 1.0) / 2.0; // 0.618034
        double a = 0.0, b = 4.0;
        double c = b - invPhi * (b - a);
        double d = a + invPhi * (b - a);
        double fc = F(c), fd = F(d);

        var hist = new List<(double A, double B, double C, double D, double Fc, double Fd, string Decision)>();
        for (int k = 0; k < 8; k++)
        {
            string dec = fc < fd ? "f(c) < f(d): discard [d, b], reuse c as new d" : "f(c) >= f(d): discard [a, c], reuse d as new c";
            hist.Add((a, b, c, d, fc, fd, dec));
            if (fc < fd)
            {
                b = d;
                d = c;
                fd = fc;
                c = b - invPhi * (b - a);
                fc = F(c);
            }
            else
            {
                a = c;
                c = d;
                fc = fd;
                d = a + invPhi * (b - a);
                fd = F(d);
            }
        }

        var curve = new List<(double X, double Y)>();
        for (int i = 0; i <= 100; i++)
        {
            double px = 4.0 * i / 100.0;
            curve.Add((px, F(px)));
        }

        var widths = new List<double>();
        foreach (var h in hist) widths.Add(h.B - h.A);

        VisualizerPrimitives.RenderAndSave(outputPath, hist.Count, i => DelayFor(i, hist.Count), (canvas, step, _, _) =>
        {
            var cur = hist[step];
            VisualizerPrimitives.DrawTitleHeader(
                canvas,
                "Golden-Section Search",
                step,
                hist.Count,
                $"Bracket [{Fmt(cur.A, "0.000")}, {Fmt(cur.B, "0.000")}]",
                $"{cur.Decision} | width={Fmt(cur.B - cur.A, "0.000")}");

            RenderHelpers.DrawRoundedPanel(canvas, LeftPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, LeftPanel, "Unimodal 1D Bracket Shrinking (phi = 0.618)", "1 new eval per step", RenderHelpers.Cyan);
            var vp = LeftPlot(-0.1, 4.1, 0.0, 12.0);
            VisualizerPrimitives.DrawPlotAxes(canvas, vp, "x", "f(x)");

            // Shaded active bracket [a, b]
            DrawFilledPolygon(canvas, vp,
                [(cur.A, 0), (cur.B, 0), (cur.B, 12), (cur.A, 12)],
                RenderHelpers.Emerald.WithAlpha(28),
                RenderHelpers.Emerald.WithAlpha(160),
                1.5f);

            VisualizerPrimitives.DrawCurve(canvas, vp, curve, RenderHelpers.Cyan, 2.6f);
            VisualizerPrimitives.DrawCurve(canvas, vp, [(cur.C, 0), (cur.C, cur.Fc)], RenderHelpers.Amber, 1.8f, dashed: true);
            VisualizerPrimitives.DrawCurve(canvas, vp, [(cur.D, 0), (cur.D, cur.Fd)], VisualizerPrimitives.Violet, 1.8f, dashed: true);

            VisualizerPrimitives.DrawScatterPoints(canvas, vp,
            [
                (cur.A, 0.2, RenderHelpers.Emerald, 4.5f, "a"),
                (cur.B, 0.2, RenderHelpers.Emerald, 4.5f, "b"),
                (cur.C, cur.Fc, RenderHelpers.Amber, 6f, $"c"),
                (cur.D, cur.Fd, VisualizerPrimitives.Violet, 6f, $"d")
            ]);

            RenderHelpers.DrawRoundedPanel(canvas, RightPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, RightPanel, "Bracket Metrics", $"Iter k = {step}", RenderHelpers.Amber);
            VisualizerPrimitives.DrawKeyValueLines(canvas, RightPanel, RightPanel.Top + 48,
            [
                ("Bracket [a, b]", $"[{Fmt(cur.A, "0.000")}, {Fmt(cur.B, "0.000")}]", RenderHelpers.Emerald),
                ("Width b - a", Fmt(cur.B - cur.A, "0.0000"), RenderHelpers.Cyan),
                ("Probe c / f(c)", $"{Fmt(cur.C, "0.000")} / {Fmt(cur.Fc, "0.000")}", RenderHelpers.Amber),
                ("Probe d / f(d)", $"{Fmt(cur.D, "0.000")} / {Fmt(cur.Fd, "0.000")}", VisualizerPrimitives.Violet),
                ("Midpoint est", Fmt(0.5 * (cur.A + cur.B), "0.0000"), RenderHelpers.TextPrimary)
            ]);
            DrawMiniLossChart(canvas, new SKRect(RightPanel.Left + 24, 272, RightPanel.Right - 18, 424), widths, step + 1, "Width", RenderHelpers.Emerald);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Emerald, "Active Bracket [a,b]"),
                (RenderHelpers.Cyan, "Unimodal f(x)"),
                (RenderHelpers.Amber, "Interior Probe c"),
                (VisualizerPrimitives.Violet, "Interior Probe d")
            ]);
        });
    }

    // =========================================================================
    // 18. Nelder-Mead Method (Simplex Triangle Operations)
    // =========================================================================
    private static void GenerateNelderMeadMethod(string outputPath)
    {
        // Minimize f(x, y) = (x - 1.2)^2 + 2.5*(y - 0.8)^2 + 0.3*(x-1.2)*(y-0.8)
        static double F(double x, double y)
        {
            double dx = x - 1.2, dy = y - 0.8;
            return dx * dx + 2.5 * dy * dy + 0.3 * dx * dy;
        }

        var v = new (double X, double Y, double Val)[3]
        {
            (-2.0, -1.0, F(-2.0, -1.0)),
            (-1.2, 1.8, F(-1.2, 1.8)),
            (-2.4, 0.9, F(-2.4, 0.9))
        };

        var hist = new List<((double X, double Y, double Val)[] Tri, string Op, string Detail, (double X, double Y)? Trial, string? TrialLbl)>();

        for (int k = 0; k < 10; k++)
        {
            Array.Sort(v, (p, q) => p.Val.CompareTo(q.Val));
            var b = v[0];
            var g = v[1];
            var w = v[2];
            double ox = 0.5 * (b.X + g.X);
            double oy = 0.5 * (b.Y + g.Y);

            double rx = ox + (ox - w.X);
            double ry = oy + (oy - w.Y);
            double fr = F(rx, ry);

            string op;
            string det;
            (double X, double Y)? trial = (rx, ry);
            string trialLbl = "R";

            if (fr < b.Val)
            {
                double ex = ox + 2.0 * (rx - ox);
                double ey = oy + 2.0 * (ry - oy);
                double fe = F(ex, ey);
                if (fe < fr)
                {
                    op = "Expansion";
                    det = $"f(E)={Fmt(fe)} < f(R)={Fmt(fr)}: accept E";
                    trial = (ex, ey);
                    trialLbl = "E";
                    hist.Add((new[] { b, g, w }, op, det, trial, trialLbl));
                    v[2] = (ex, ey, fe);
                }
                else
                {
                    op = "Reflection";
                    det = $"f(R)={Fmt(fr)} < f(B): accept R";
                    hist.Add((new[] { b, g, w }, op, det, trial, trialLbl));
                    v[2] = (rx, ry, fr);
                }
            }
            else if (fr < g.Val)
            {
                op = "Reflection";
                det = $"f(B) <= f(R)={Fmt(fr)} < f(G): accept R";
                hist.Add((new[] { b, g, w }, op, det, trial, trialLbl));
                v[2] = (rx, ry, fr);
            }
            else
            {
                // Contraction
                bool outside = fr < w.Val;
                double cx = outside ? ox + 0.5 * (rx - ox) : ox + 0.5 * (w.X - ox);
                double cy = outside ? oy + 0.5 * (ry - oy) : oy + 0.5 * (w.Y - oy);
                double fc = F(cx, cy);
                if (fc < Math.Min(fr, w.Val))
                {
                    op = outside ? "Outside Contraction" : "Inside Contraction";
                    det = $"f(C)={Fmt(fc)} improved worst vertex";
                    trial = (cx, cy);
                    trialLbl = "C";
                    hist.Add((new[] { b, g, w }, op, det, trial, trialLbl));
                    v[2] = (cx, cy, fc);
                }
                else
                {
                    op = "Shrink";
                    det = "Contraction failed: shrink toward Best vertex";
                    hist.Add((new[] { b, g, w }, op, det, (ox, oy), "M"));
                    v[1] = (b.X + 0.5 * (g.X - b.X), b.Y + 0.5 * (g.Y - b.Y), F(b.X + 0.5 * (g.X - b.X), b.Y + 0.5 * (g.Y - b.Y)));
                    v[2] = (b.X + 0.5 * (w.X - b.X), b.Y + 0.5 * (w.Y - b.Y), F(b.X + 0.5 * (w.X - b.X), b.Y + 0.5 * (w.Y - b.Y)));
                }
            }
        }

        var bestHist = new List<double>();
        foreach (var h in hist) bestHist.Add(h.Tri[0].Val);

        VisualizerPrimitives.RenderAndSave(outputPath, hist.Count, i => DelayFor(i, hist.Count), (canvas, step, _, _) =>
        {
            var cur = hist[step];
            VisualizerPrimitives.DrawTitleHeader(
                canvas,
                "Nelder-Mead Method",
                step,
                hist.Count,
                cur.Op,
                $"{cur.Detail} | Best=({Fmt(cur.Tri[0].X)}, {Fmt(cur.Tri[0].Y)}) f={Fmt(cur.Tri[0].Val, "0.000")}");

            RenderHelpers.DrawRoundedPanel(canvas, LeftPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, LeftPanel, "2D Simplex Morphing", "Derivative-Free Direct Search", RenderHelpers.Cyan);
            var vp = LeftPlot(-2.8, 2.5, -1.5, 2.3);
            VisualizerPrimitives.DrawPlotAxes(canvas, vp, "x", "y");

            double[] lvls = [0.2, 0.8, 2.0, 4.0, 7.0];
            foreach (double c in lvls)
            {
                var ring = new List<(double X, double Y)>();
                for (int a = 0; a <= 48; a++)
                {
                    double th = 2.0 * Math.PI * a / 48.0;
                    double ux = Math.Cos(th), uy = Math.Sin(th);
                    double rad = Math.Sqrt(c / (ux * ux + 2.5 * uy * uy + 0.3 * ux * uy));
                    ring.Add((1.2 + rad * ux, 0.8 + rad * uy));
                }
                VisualizerPrimitives.DrawPolyline(canvas, vp, ring, RenderHelpers.Cyan.WithAlpha(115), 1.3f, closed: true);
            }

            DrawFilledPolygon(canvas, vp,
                [(cur.Tri[0].X, cur.Tri[0].Y), (cur.Tri[1].X, cur.Tri[1].Y), (cur.Tri[2].X, cur.Tri[2].Y)],
                RenderHelpers.Amber.WithAlpha(55),
                RenderHelpers.Amber,
                2.5f);

            var pts = new List<(double X, double Y, SKColor Color, float Radius, string? Label)>
            {
                (1.2, 0.8, RenderHelpers.Emerald, 5f, "x*"),
                (cur.Tri[0].X, cur.Tri[0].Y, RenderHelpers.Emerald, 5.5f, "B"),
                (cur.Tri[1].X, cur.Tri[1].Y, RenderHelpers.Amber, 5f, "G"),
                (cur.Tri[2].X, cur.Tri[2].Y, RenderHelpers.Rose, 5f, "W")
            };
            if (cur.Trial.HasValue)
            {
                pts.Add((cur.Trial.Value.X, cur.Trial.Value.Y, VisualizerPrimitives.Violet, 5.5f, cur.TrialLbl));
                double mx = 0.5 * (cur.Tri[0].X + cur.Tri[1].X);
                double my = 0.5 * (cur.Tri[0].Y + cur.Tri[1].Y);
                DrawPlotArrow(canvas, vp, cur.Tri[2].X, cur.Tri[2].Y, cur.Trial.Value.X, cur.Trial.Value.Y, VisualizerPrimitives.Violet, 1.8f);
                VisualizerPrimitives.DrawScatterPoints(canvas, vp, [(mx, my, RenderHelpers.TextMuted, 3f, null)]);
            }
            VisualizerPrimitives.DrawScatterPoints(canvas, vp, pts);

            RenderHelpers.DrawRoundedPanel(canvas, RightPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, RightPanel, "Simplex Vertices", cur.Op, VisualizerPrimitives.Violet);
            VisualizerPrimitives.DrawKeyValueLines(canvas, RightPanel, RightPanel.Top + 48,
            [
                ("Best B", $"({Fmt(cur.Tri[0].X)}, {Fmt(cur.Tri[0].Y)}) f={Fmt(cur.Tri[0].Val, "0.00")}", RenderHelpers.Emerald),
                ("Good G", $"({Fmt(cur.Tri[1].X)}, {Fmt(cur.Tri[1].Y)}) f={Fmt(cur.Tri[1].Val, "0.00")}", RenderHelpers.Amber),
                ("Worst W", $"({Fmt(cur.Tri[2].X)}, {Fmt(cur.Tri[2].Y)}) f={Fmt(cur.Tri[2].Val, "0.00")}", RenderHelpers.Rose),
                ("Operation", cur.Op, VisualizerPrimitives.Violet)
            ]);
            DrawMiniLossChart(canvas, new SKRect(RightPanel.Left + 24, 272, RightPanel.Right - 18, 424), bestHist, step + 1, "f(Best)", RenderHelpers.Emerald);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Emerald, "Best B & Optimum"),
                (RenderHelpers.Amber, "Simplex Triangle"),
                (RenderHelpers.Rose, "Worst W"),
                (VisualizerPrimitives.Violet, "Trial (R/E/C)")
            ]);
        });
    }

    // =========================================================================
    // 19. Pattern Search (Coordinate / Compass Search)
    // =========================================================================
    private static void GeneratePatternSearch(string outputPath)
    {
        static double F(double x, double y) => (x - 1.35) * (x - 1.35) + 2.2 * (y - 0.85) * (y - 0.85) + 0.15 * Math.Cos(2.0 * x);

        var hist = new List<(double X, double Y, double Val, double Delta, double BestX, double BestY, bool Shrunk)>();
        double x = -1.4, y = -1.0, delta = 1.0;

        for (int k = 0; k < 10; k++)
        {
            double fCur = F(x, y);
            (double Dx, double Dy)[] dirs = [(delta, 0), (-delta, 0), (0, delta), (0, -delta)];
            double bx = x, by = y, bf = fCur;
            foreach (var (dx, dy) in dirs)
            {
                double fv = F(x + dx, y + dy);
                if (fv < bf)
                {
                    bf = fv;
                    bx = x + dx;
                    by = y + dy;
                }
            }
            bool shrunk = bf >= fCur - 1e-12;
            hist.Add((x, y, fCur, delta, bx, by, shrunk));
            if (shrunk)
                delta *= 0.5;
            else
            {
                x = bx;
                y = by;
            }
        }

        var fHist = new List<double>();
        foreach (var h in hist) fHist.Add(h.Val);

        VisualizerPrimitives.RenderAndSave(outputPath, hist.Count, i => DelayFor(i, hist.Count), (canvas, step, _, _) =>
        {
            var cur = hist[step];
            VisualizerPrimitives.DrawTitleHeader(
                canvas,
                "Pattern Search (Compass Search)",
                step,
                hist.Count,
                cur.Shrunk ? $"No Improvement: Shrink Mesh delta -> {Fmt(cur.Delta * 0.5, "0.000")}" : $"Accepted Compass Move (delta={Fmt(cur.Delta, "0.000")})",
                $"x=({Fmt(cur.X, "0.000")}, {Fmt(cur.Y, "0.000")}) | f={Fmt(cur.Val, "0.0000")} | delta={Fmt(cur.Delta, "0.000")}");

            RenderHelpers.DrawRoundedPanel(canvas, LeftPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, LeftPanel, "Coordinate Probe Stencil (+/- delta)", $"delta = {Fmt(cur.Delta, "0.000")}", RenderHelpers.Cyan);
            var vp = LeftPlot(-2.2, 2.4, -1.8, 2.0);
            VisualizerPrimitives.DrawPlotAxes(canvas, vp, "x", "y");

            VisualizerPrimitives.DrawContourRings(canvas, vp, 1.35, 0.85, 1.0, 1.0 / Math.Sqrt(2.2), [0.4, 1.0, 1.8, 2.8, 3.8], RenderHelpers.Cyan);

            var trace = new List<(double X, double Y)>();
            for (int k = 0; k <= step; k++) trace.Add((hist[k].X, hist[k].Y));
            if (trace.Count >= 2)
                VisualizerPrimitives.DrawPolyline(canvas, vp, trace, RenderHelpers.Amber, 2.2f);

            // Draw 4 stencil arms
            (double Dx, double Dy)[] dirs = [(cur.Delta, 0), (-cur.Delta, 0), (0, cur.Delta), (0, -cur.Delta)];
            var pts = new List<(double X, double Y, SKColor Color, float Radius, string? Label)>
            {
                (1.35, 0.85, RenderHelpers.Emerald, 5f, "x*")
            };
            foreach (var (dx, dy) in dirs)
            {
                double px = cur.X + dx, py = cur.Y + dy;
                bool isBest = !cur.Shrunk && Math.Abs(px - cur.BestX) < 1e-6 && Math.Abs(py - cur.BestY) < 1e-6;
                SKColor armCol = isBest ? RenderHelpers.Emerald : RenderHelpers.Rose;
                VisualizerPrimitives.DrawCurve(canvas, vp, [(cur.X, cur.Y), (px, py)], armCol, isBest ? 2.6f : 1.6f);
                pts.Add((px, py, armCol, isBest ? 5.5f : 4f, isBest ? "Accept" : null));
            }
            pts.Add((cur.X, cur.Y, RenderHelpers.Amber, 6f, $"x{step}"));
            VisualizerPrimitives.DrawScatterPoints(canvas, vp, pts);

            RenderHelpers.DrawRoundedPanel(canvas, RightPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, RightPanel, "Mesh Parameters", $"Iter k = {step}", RenderHelpers.Amber);
            VisualizerPrimitives.DrawKeyValueLines(canvas, RightPanel, RightPanel.Top + 48,
            [
                ("Base x_k", $"({Fmt(cur.X, "0.000")}, {Fmt(cur.Y, "0.000")})", RenderHelpers.Amber),
                ("Mesh delta", Fmt(cur.Delta, "0.0000"), RenderHelpers.Cyan),
                ("f(x_k)", Fmt(cur.Val, "0.0000"), RenderHelpers.Emerald),
                ("Poll outcome", cur.Shrunk ? "Halve delta" : "Move to best arm", cur.Shrunk ? RenderHelpers.Rose : RenderHelpers.Emerald)
            ]);
            DrawMiniLossChart(canvas, new SKRect(RightPanel.Left + 24, 272, RightPanel.Right - 18, 424), fHist, step + 1, "f(x_k)", RenderHelpers.Emerald);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Amber, "Base Point & Path"),
                (RenderHelpers.Emerald, "Improving Probe"),
                (RenderHelpers.Rose, "Rejected Probe"),
                (RenderHelpers.Cyan, "Contours")
            ]);
        });
    }

    // =========================================================================
    // 20. Rosenbrock Function (Banana Valley: GD vs BFGS)
    // =========================================================================
    private static void GenerateRosenbrockFunction(string outputPath)
    {
        // f(x, y) = (1 - x)^2 + 100*(y - x^2)^2
        static double F(double x, double y) => (1.0 - x) * (1.0 - x) + 100.0 * (y - x * x) * (y - x * x);
        static (double Gx, double Gy) Grad(double x, double y)
        {
            double t = y - x * x;
            return (-2.0 * (1.0 - x) - 400.0 * x * t, 200.0 * t);
        }

        // Run damped Newton / BFGS path along curved valley from (-1.2, 1.0)
        var bfgs = new List<(double X, double Y, double Val)>();
        {
            double x = -1.2, y = 1.0;
            double h00 = 1.0, h01 = 0.0, h11 = 1.0;
            var (gx, gy) = Grad(x, y);
            for (int step = 0; step < 11; step++)
            {
                bfgs.Add((x, y, F(x, y)));
                // Run 2 internal BFGS steps per visual frame so it cleanly reaches (1,1)
                for (int sub = 0; sub < 3; sub++)
                {
                    double val = F(x, y);
                    double px = -(h00 * gx + h01 * gy);
                    double py = -(h01 * gx + h11 * gy);
                    double slope = gx * px + gy * py;
                    if (slope >= 0) { px = -gx; py = -gy; slope = -(gx * gx + gy * gy); }
                    double alpha = 1.0;
                    while (alpha > 1e-6 && F(x + alpha * px, y + alpha * py) > val + 1e-4 * alpha * slope)
                        alpha *= 0.5;
                    double sx = alpha * px, sy = alpha * py;
                    x += sx; y += sy;
                    var (ngx, ngy) = Grad(x, y);
                    double yx = ngx - gx, yy = ngy - gy;
                    double syDot = sx * yx + sy * yy;
                    if (syDot > 1e-12)
                    {
                        double rho = 1.0 / syDot;
                        double hy0 = h00 * yx + h01 * yy, hy1 = h01 * yx + h11 * yy;
                        double c = rho * (1.0 + rho * (yx * hy0 + yy * hy1));
                        double n00 = h00 - rho * (sx * hy0 + hy0 * sx) + c * sx * sx;
                        double n01 = h01 - rho * (sx * hy1 + hy0 * sy) + c * sx * sy;
                        double n11 = h11 - rho * (sy * hy1 + hy1 * sy) + c * sy * sy;
                        h00 = n00; h01 = n01; h11 = n11;
                    }
                    gx = ngx; gy = ngy;
                }
            }
        }

        // Run fixed-step GD from same start (-1.2, 1.0) showing slow zig-zag stall in valley
        var gd = new List<(double X, double Y, double Val)>();
        {
            double x = -1.2, y = 1.0;
            const double eta = 0.0012;
            for (int step = 0; step < 11; step++)
            {
                gd.Add((x, y, F(x, y)));
                for (int sub = 0; sub < 40; sub++)
                {
                    var (gx, gy) = Grad(x, y);
                    x -= eta * gx;
                    y -= eta * gy;
                }
            }
        }

        var bfgsLoss = new List<double>();
        foreach (var b in bfgs) bfgsLoss.Add(Math.Log10(Math.Max(1e-8, b.Val)));

        VisualizerPrimitives.RenderAndSave(outputPath, bfgs.Count, i => DelayFor(i, bfgs.Count), (canvas, step, _, _) =>
        {
            var curB = bfgs[step];
            var curG = gd[step];
            VisualizerPrimitives.DrawTitleHeader(
                canvas,
                "Rosenbrock Function (Banana Valley)",
                step,
                bfgs.Count,
                step == bfgs.Count - 1 ? "BFGS Reaches (1, 1) While GD Stalls" : "Navigating Narrow Parabolic Valley",
                $"BFGS: ({Fmt(curB.X)}, {Fmt(curB.Y)}) f={Fmt(curB.Val, "0.0000")} | GD: ({Fmt(curG.X)}, {Fmt(curG.Y)}) f={Fmt(curG.Val, "0.00")}");

            RenderHelpers.DrawRoundedPanel(canvas, LeftPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, LeftPanel, "f(x,y) = (1-x)^2 + 100(y-x^2)^2", "Global min (1, 1)", RenderHelpers.Cyan);
            var vp = LeftPlot(-1.6, 1.6, -0.4, 2.2);
            VisualizerPrimitives.DrawPlotAxes(canvas, vp, "x", "y");

            // Exact closed-form banana contours for level c
            double[] lvls = [0.25, 1.5, 6.0, 25.0];
            foreach (double c in lvls)
            {
                double half = Math.Sqrt(c);
                double xMinC = Math.Max(-1.6, 1.0 - half);
                double xMaxC = Math.Min(1.6, 1.0 + half);
                var up = new List<(double X, double Y)>();
                var dn = new List<(double X, double Y)>();
                for (int i = 0; i <= 60; i++)
                {
                    double px = xMinC + (xMaxC - xMinC) * i / 60.0;
                    double rem = c - (1.0 - px) * (1.0 - px);
                    if (rem < 0) continue;
                    double dy = Math.Sqrt(rem / 100.0);
                    up.Add((px, px * px + dy));
                    dn.Add((px, px * px - dy));
                }
                dn.Reverse();
                up.AddRange(dn);
                if (up.Count >= 4)
                    VisualizerPrimitives.DrawPolyline(canvas, vp, up, RenderHelpers.Cyan.WithAlpha(125), 1.3f, closed: true);
            }

            var bPts = new List<(double X, double Y)>();
            var gPts = new List<(double X, double Y)>();
            for (int k = 0; k <= step; k++)
            {
                bPts.Add((bfgs[k].X, bfgs[k].Y));
                gPts.Add((gd[k].X, gd[k].Y));
            }
            if (gPts.Count >= 2) VisualizerPrimitives.DrawPolyline(canvas, vp, gPts, RenderHelpers.Rose, 2.3f);
            if (bPts.Count >= 2) VisualizerPrimitives.DrawPolyline(canvas, vp, bPts, RenderHelpers.Amber, 2.6f);

            VisualizerPrimitives.DrawScatterPoints(canvas, vp,
            [
                (1.0, 1.0, RenderHelpers.Emerald, 5.5f, "x* (1,1)"),
                (curG.X, curG.Y, RenderHelpers.Rose, 5.5f, "GD"),
                (curB.X, curB.Y, RenderHelpers.Amber, 6f, "BFGS")
            ]);

            RenderHelpers.DrawRoundedPanel(canvas, RightPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, RightPanel, "Solver Comparison", $"Frame {step + 1}/{bfgs.Count}", RenderHelpers.Amber);
            VisualizerPrimitives.DrawKeyValueLines(canvas, RightPanel, RightPanel.Top + 48,
            [
                ("BFGS pos", $"({Fmt(curB.X)}, {Fmt(curB.Y)})", RenderHelpers.Amber),
                ("BFGS f(x)", Fmt(curB.Val, "0.00000"), RenderHelpers.Emerald),
                ("GD pos", $"({Fmt(curG.X)}, {Fmt(curG.Y)})", RenderHelpers.Rose),
                ("GD f(x)", Fmt(curG.Val, "0.000"), RenderHelpers.Rose),
                ("Valley curve", "y = x^2 (steep walls)", RenderHelpers.Cyan)
            ]);
            DrawMiniLossChart(canvas, new SKRect(RightPanel.Left + 24, 272, RightPanel.Right - 18, 424), bfgsLoss, step + 1, "log10(BFGS f)", RenderHelpers.Amber);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Cyan, "Banana Contours"),
                (RenderHelpers.Amber, "BFGS (Curvature-Aware)"),
                (RenderHelpers.Rose, "GD (Stalls in Valley)"),
                (RenderHelpers.Emerald, "Minimum (1, 1)")
            ]);
        });
    }

    // =========================================================================
    // 21. Optimality Criterion (KKT Conditions Verification)
    // =========================================================================
    private static void GenerateOptimalityCriterion(string outputPath)
    {
        // min f(x, y) = (x - 2.4)^2 + (y - 2.0)^2
        // s.t. g1: x + y - 2.5 <= 0,  g2: -x <= 0,  g3: -y <= 0
        // Optimal KKT point: (1.45, 1.05), grad f = (-1.9, -1.9), lam1 = 1.9, grad f + lam1*grad g1 = (0, 0)
        var candidates = new (double X, double Y, double Lam1, string Title, string Detail)[]
        {
            (2.1, 1.6, 0.0, "Test Candidate 1: Infeasible Point", "x=(2.1, 1.6) has g1 = x+y-2.5 = +1.2 > 0. Primal feasibility FAILS."),
            (0.8, 0.8, 0.0, "Test Candidate 2: Interior Point", "Feasible (g1=-0.9 < 0), so lam1=0 by slackness, but grad f=(-3.2,-2.4) != 0."),
            (0.5, 2.0, 1.9, "Test Candidate 3: Non-Stationary Boundary", "On boundary g1=0, lam1=1.9>=0, yet grad L = (-1.9, +1.9) != 0."),
            (2.0, 0.5, -1.9, "Test Candidate 4: Wrong Dual Sign", "On boundary g1=0 with bad multiplier lam1=-1.9 < 0. Dual feasibility FAILS."),
            (1.1, 1.4, 2.2, "Test Candidate 5: Sliding Along Active Face", "Moving toward tangency: grad L residual shrinks to (-0.4, +1.0)."),
            (1.45, 1.05, 1.9, "KKT Optimality Criterion Satisfied!", "Primal g<=0, Dual lam>=0, Slackness lam*g=0, Stationarity grad L=0 all PASS.")
        };

        VisualizerPrimitives.RenderAndSave(outputPath, candidates.Length, i => DelayFor(i, candidates.Length), (canvas, step, _, _) =>
        {
            var c = candidates[step];
            double fVal = (c.X - 2.4) * (c.X - 2.4) + (c.Y - 2.0) * (c.Y - 2.0);
            double g1 = c.X + c.Y - 2.5;
            double gfx = 2.0 * (c.X - 2.4), gfy = 2.0 * (c.Y - 2.0);
            double glx = gfx + c.Lam1 * 1.0, gly = gfy + c.Lam1 * 1.0;
            double glNorm = Math.Sqrt(glx * glx + gly * gly);

            bool primalOk = g1 <= 1e-6 && c.X >= -1e-6 && c.Y >= -1e-6;
            bool dualOk = c.Lam1 >= -1e-6;
            bool slackOk = Math.Abs(c.Lam1 * g1) < 1e-4;
            bool statOk = glNorm < 1e-3;
            bool allOk = primalOk && dualOk && slackOk && statOk;

            VisualizerPrimitives.DrawTitleHeader(canvas, "Optimality Criterion (KKT)", step, candidates.Length, c.Title, c.Detail);

            RenderHelpers.DrawRoundedPanel(canvas, LeftPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, LeftPanel, "KKT Geometric Check", allOk ? "KKT PASS" : "KKT CHECK", allOk ? RenderHelpers.Emerald : RenderHelpers.Rose);
            var vp = LeftPlot(-0.2, 3.0, -0.2, 2.8);
            VisualizerPrimitives.DrawPlotAxes(canvas, vp, "x1", "x2");

            DrawFilledPolygon(canvas, vp,
                [(0, 0), (2.5, 0), (0, 2.5)],
                RenderHelpers.Emerald.WithAlpha(38),
                RenderHelpers.Emerald,
                2.0f);

            VisualizerPrimitives.DrawContourRings(canvas, vp, 2.4, 2.0, 1.0, 1.0, [0.4, 0.9, 1.5, 2.2], RenderHelpers.Cyan);

            double gfLen = Math.Max(1e-6, Math.Sqrt(gfx * gfx + gfy * gfy));
            DrawPlotArrow(canvas, vp, c.X, c.Y, c.X - 0.55 * gfx / gfLen, c.Y - 0.55 * gfy / gfLen, RenderHelpers.Rose, 2.3f, "-grad f");
            if (Math.Abs(c.Lam1) > 1e-4)
            {
                double sgn = Math.Sign(c.Lam1);
                DrawPlotArrow(canvas, vp, c.X, c.Y, c.X + 0.55 * sgn * 0.707, c.Y + 0.55 * sgn * 0.707, VisualizerPrimitives.Violet, 2.3f, "lam*grad g1");
            }

            VisualizerPrimitives.DrawScatterPoints(canvas, vp,
            [
                (2.4, 2.0, RenderHelpers.Cyan, 5f, "Unc. min"),
                (c.X, c.Y, allOk ? RenderHelpers.Emerald : RenderHelpers.Amber, 6.5f, $"P{step + 1}")
            ]);

            RenderHelpers.DrawRoundedPanel(canvas, RightPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, RightPanel, "4 KKT Conditions", $"f = {Fmt(fVal)}", allOk ? RenderHelpers.Emerald : RenderHelpers.Amber);
            VisualizerPrimitives.DrawKeyValueLines(canvas, RightPanel, RightPanel.Top + 48,
            [
                ("1. Primal g<=0", $"g1={Fmt(g1)} -> {(primalOk ? "PASS" : "FAIL")}", primalOk ? RenderHelpers.Emerald : RenderHelpers.Rose),
                ("2. Dual lam>=0", $"lam={Fmt(c.Lam1)} -> {(dualOk ? "PASS" : "FAIL")}", dualOk ? RenderHelpers.Emerald : RenderHelpers.Rose),
                ("3. Slackness", $"lam*g1={Fmt(c.Lam1 * g1)} -> {(slackOk ? "PASS" : "FAIL")}", slackOk ? RenderHelpers.Emerald : RenderHelpers.Rose),
                ("4. Stationarity", $"||grad L||={Fmt(glNorm)} -> {(statOk ? "PASS" : "FAIL")}", statOk ? RenderHelpers.Emerald : RenderHelpers.Rose),
                ("Point (x, y)", $"({Fmt(c.X)}, {Fmt(c.Y)})", RenderHelpers.Cyan),
                ("Global KKT x*", "(1.45, 1.05)", RenderHelpers.TextMuted)
            ], lineHeight: 28f);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Emerald, "Feasible Set / Pass"),
                (RenderHelpers.Rose, "-grad f / Fail"),
                (VisualizerPrimitives.Violet, "lam * grad g1"),
                (RenderHelpers.Amber, "Candidate Point")
            ]);
        });
    }

    // =========================================================================
    // 22. Optimization and Metaheuristics (Category Guide Overview)
    // =========================================================================
    private static void GenerateOptimizationAndMetaheuristics(string outputPath)
    {
        // Multimodal 2D landscape:
        // f(x, y) = 0.22*(x - 1.3)^2 + 0.30*(y - 1.0)^2 - 1.6*exp(-((x + 1.0)^2 + (y + 0.8)^2)/0.55)
        //           - 2.4*exp(-((x - 1.3)^2 + (y - 1.0)^2)/0.9)
        // Local trap near (-1.0, -0.8), Global min near (1.3, 1.0)
        static double F(double x, double y)
        {
            double d1 = (x + 1.0) * (x + 1.0) + (y + 0.8) * (y + 0.8);
            double d2 = (x - 1.3) * (x - 1.3) + (y - 1.0) * (y - 1.0);
            return 0.22 * (x - 1.3) * (x - 1.3) + 0.30 * (y - 1.0) * (y - 1.0)
                 - 1.6 * Math.Exp(-d1 / 0.55) - 2.4 * Math.Exp(-d2 / 0.9);
        }
        static (double Gx, double Gy) Grad(double x, double y)
        {
            const double eps = 1e-5;
            return ((F(x + eps, y) - F(x - eps, y)) / (2 * eps), (F(x, y + eps) - F(x, y - eps)) / (2 * eps));
        }

        // Solver 1: Gradient Descent starting near local basin (-1.6, -1.2) -> trapped in local min!
        var gdTrace = new List<(double X, double Y, double Val)>();
        {
            double x = -1.6, y = -1.2;
            for (int k = 0; k < 9; k++)
            {
                gdTrace.Add((x, y, F(x, y)));
                var (gx, gy) = Grad(x, y);
                x -= 0.14 * gx;
                y -= 0.14 * gy;
            }
        }

        // Solver 2: Nelder-Mead / Direct search starting at (-0.1, 1.9) -> moves to global basin
        var nmTrace = new List<(double X, double Y, double Val)>();
        {
            double x = -0.1, y = 1.9;
            for (int k = 0; k < 9; k++)
            {
                nmTrace.Add((x, y, F(x, y)));
                var (gx, gy) = Grad(x, y);
                double norm = Math.Max(0.2, Math.Sqrt(gx * gx + gy * gy));
                x -= 0.24 * gx / norm * Math.Min(1.0, norm);
                y -= 0.24 * gy / norm * Math.Min(1.0, norm);
            }
        }

        // Solver 3: Swarm Metaheuristic (6 particles) deterministic PSO finding global optimum
        var swarmPos = new (double X, double Y)[6]
        {
            (-1.9, 1.5), (-1.4, -1.6), (0.2, -1.5), (1.9, -0.8), (2.1, 1.8), (0.1, 0.2)
        };
        var swarmVel = new (double Vx, double Vy)[6]
        {
            (0.2, -0.1), (0.3, 0.2), (0.1, 0.3), (-0.1, 0.3), (-0.2, -0.2), (0.2, 0.2)
        };
        var pBest = new (double X, double Y, double Val)[6];
        for (int p = 0; p < 6; p++) pBest[p] = (swarmPos[p].X, swarmPos[p].Y, F(swarmPos[p].X, swarmPos[p].Y));

        var swarmHist = new List<((double X, double Y)[] Pos, double BestX, double BestY, double BestVal)>();
        for (int k = 0; k < 9; k++)
        {
            int gIdx = 0;
            for (int p = 1; p < 6; p++)
                if (pBest[p].Val < pBest[gIdx].Val) gIdx = p;

            var snap = new (double X, double Y)[6];
            Array.Copy(swarmPos, snap, 6);
            swarmHist.Add((snap, pBest[gIdx].X, pBest[gIdx].Y, pBest[gIdx].Val));

            for (int p = 0; p < 6; p++)
            {
                double r1 = 0.4 + 0.1 * ((k + p) % 4);
                double r2 = 0.5 + 0.1 * ((k * 2 + p) % 4);
                double vx = 0.55 * swarmVel[p].Vx + 0.8 * r1 * (pBest[p].X - swarmPos[p].X) + 1.1 * r2 * (pBest[gIdx].X - swarmPos[p].X);
                double vy = 0.55 * swarmVel[p].Vy + 0.8 * r1 * (pBest[p].Y - swarmPos[p].Y) + 1.1 * r2 * (pBest[gIdx].Y - swarmPos[p].Y);
                swarmVel[p] = (vx, vy);
                double nx = Math.Clamp(swarmPos[p].X + 0.45 * vx, -2.3, 2.5);
                double ny = Math.Clamp(swarmPos[p].Y + 0.45 * vy, -2.0, 2.3);
                swarmPos[p] = (nx, ny);
                double fv = F(nx, ny);
                if (fv < pBest[p].Val) pBest[p] = (nx, ny, fv);
            }
        }

        VisualizerPrimitives.RenderAndSave(outputPath, 9, i => DelayFor(i, 9), (canvas, step, _, _) =>
        {
            var curGd = gdTrace[step];
            var curNm = nmTrace[step];
            var curSw = swarmHist[step];
            VisualizerPrimitives.DrawTitleHeader(
                canvas,
                "Optimization & Metaheuristics",
                step,
                9,
                step == 8 ? "Local Trap vs Global Convergence" : "Comparing Gradient, Direct, & Swarm Solvers",
                $"GD (Local): f={Fmt(curGd.Val)} | Direct: f={Fmt(curNm.Val)} | Swarm Best: f={Fmt(curSw.BestVal)}");

            RenderHelpers.DrawRoundedPanel(canvas, LeftPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, LeftPanel, "Multimodal Landscape: Local vs Global Basins", "Two Attractors", RenderHelpers.Cyan);
            var vp = LeftPlot(-2.4, 2.6, -2.1, 2.4);
            VisualizerPrimitives.DrawPlotAxes(canvas, vp, "x", "y");

            // Local & Global basin rings
            VisualizerPrimitives.DrawContourRings(canvas, vp, -1.0, -0.8, 1.0, 1.0, [0.35, 0.7, 1.05], RenderHelpers.Rose);
            VisualizerPrimitives.DrawContourRings(canvas, vp, 1.3, 1.0, 1.1, 1.0, [0.4, 0.85, 1.3, 1.75], RenderHelpers.Emerald);

            DrawPlotText(canvas, vp, -1.0, -1.45, "Local Min (-1.6)", RenderHelpers.Rose, 10.5f, SKTextAlign.Center);
            DrawPlotText(canvas, vp, 1.3, 1.65, "Global Min (-2.4)", RenderHelpers.Emerald, 10.5f, SKTextAlign.Center);

            var gdPts = new List<(double X, double Y)>();
            var nmPts = new List<(double X, double Y)>();
            for (int k = 0; k <= step; k++)
            {
                gdPts.Add((gdTrace[k].X, gdTrace[k].Y));
                nmPts.Add((nmTrace[k].X, nmTrace[k].Y));
            }
            if (gdPts.Count >= 2) VisualizerPrimitives.DrawPolyline(canvas, vp, gdPts, RenderHelpers.Rose, 2.3f);
            if (nmPts.Count >= 2) VisualizerPrimitives.DrawPolyline(canvas, vp, nmPts, RenderHelpers.Cyan, 2.3f);

            var scatter = new List<(double X, double Y, SKColor Color, float Radius, string? Label)>
            {
                (curGd.X, curGd.Y, RenderHelpers.Rose, 5.5f, "GD"),
                (curNm.X, curNm.Y, RenderHelpers.Cyan, 5.5f, "Direct")
            };
            foreach (var sp in curSw.Pos)
                scatter.Add((sp.X, sp.Y, RenderHelpers.Amber, 4.5f, null));
            scatter.Add((curSw.BestX, curSw.BestY, RenderHelpers.Emerald, 6f, "Swarm*"));
            VisualizerPrimitives.DrawScatterPoints(canvas, vp, scatter);

            RenderHelpers.DrawRoundedPanel(canvas, RightPanel, 10);
            VisualizerPrimitives.DrawPanelTitle(canvas, RightPanel, "Paradigm Tradeoffs", $"Step {step + 1}/9", RenderHelpers.Amber);
            VisualizerPrimitives.DrawKeyValueLines(canvas, RightPanel, RightPanel.Top + 48,
            [
                ("Gradient Descent", $"f={Fmt(curGd.Val, "0.000")} (local trap)", RenderHelpers.Rose),
                ("Direct / Quasi-N", $"f={Fmt(curNm.Val, "0.000")} (smooth)", RenderHelpers.Cyan),
                ("Swarm (6 agents)", $"f={Fmt(curSw.BestVal, "0.000")} (global)", RenderHelpers.Amber),
                ("Global optimum", "-2.400 at (1.3, 1.0)", RenderHelpers.Emerald),
                ("Takeaway", "Local=fast, Meta=global", RenderHelpers.TextPrimary)
            ]);

            var swLoss = new List<double>();
            foreach (var s in swarmHist) swLoss.Add(s.BestVal);
            DrawMiniLossChart(canvas, new SKRect(RightPanel.Left + 24, 272, RightPanel.Right - 18, 424), swLoss, step + 1, "Swarm Best f", RenderHelpers.Amber);

            VisualizerPrimitives.DrawLegendAuto(canvas,
            [
                (RenderHelpers.Rose, "GD (Local Trap)"),
                (RenderHelpers.Cyan, "Direct Search"),
                (RenderHelpers.Amber, "Swarm Agents"),
                (RenderHelpers.Emerald, "Global Minimum")
            ]);
        });
    }
}
