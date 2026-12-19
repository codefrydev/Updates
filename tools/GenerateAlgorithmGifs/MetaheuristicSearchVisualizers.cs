using System.Globalization;
using SkiaSharp;

namespace GenerateAlgorithmGifs;

internal static class MetaheuristicSearchVisualizers
{
    private static readonly SKRect LeftMainPanel = new(24, 86, 566, 450);
    private static readonly SKRect RightSidePanel = new(580, 86, 876, 450);
    private static readonly SKRect WideLeftPanel = new(24, 86, 610, 450);
    private static readonly SKRect NarrowRightPanel = new(624, 86, 876, 450);
    private static readonly SKColor DarkSurface = SKColor.Parse("#0B1220");

    internal static IReadOnlyList<VisualizerEntry> All { get; } =
    [
        new("local-search", "local-search.gif", GenerateLocalSearch),
        new("simulated-annealing", "simulated-annealing.gif", GenerateSimulatedAnnealing),
        new("genetic-algorithm", "genetic-algorithm.gif", GenerateGeneticAlgorithm),
        new("genetic-programming", "genetic-programming.gif", GenerateGeneticProgramming),
        new("hollands-schema-theorem", "hollands-schema-theorem.gif", GenerateHollandsSchemaTheorem),
        new("differential-evolution", "differential-evolution.gif", GenerateDifferentialEvolution),
        new("particle-swarm-optimization", "particle-swarm-optimization.gif", GenerateParticleSwarmOptimization),
        new("ant-colony-optimization-algorithms", "ant-colony-optimization-algorithms.gif", GenerateAntColonyOptimization),
        new("bees-algorithm", "bees-algorithm.gif", GenerateBeesAlgorithm),
        new("swarm-intelligence", "swarm-intelligence.gif", GenerateSwarmIntelligence),
        new("metaheuristic", "metaheuristic.gif", GenerateMetaheuristic),
        new("heuristic", "heuristic.gif", GenerateHeuristic),
        new("quantum-annealing", "quantum-annealing.gif", GenerateQuantumAnnealing),
        new("branch-and-bound", "branch-and-bound.gif", GenerateBranchAndBound),
        new("backtracking", "backtracking.gif", GenerateBacktracking),
        new("alpha-beta-pruning", "alpha-beta-pruning.gif", GenerateAlphaBetaPruning),
        new("state-space-search", "state-space-search.gif", GenerateStateSpaceSearch),
        new("brute-force-search", "brute-force-search.gif", GenerateBruteForceSearch),
        new("british-museum-algorithm", "british-museum-algorithm.gif", GenerateBritishMuseumAlgorithm),
        new("eight-queens-puzzle", "eight-queens-puzzle.gif", GenerateEightQueensPuzzle),
        new("optimal-solutions-for-rubiks-cube", "optimal-solutions-for-rubiks-cube.gif", GenerateOptimalRubiksCube),
        new("gods-algorithm", "gods-algorithm.gif", GenerateGodsAlgorithm),
    ];

    private static string Fmt(double v, int decimals = 2) =>
        v.ToString($"F{decimals}", CultureInfo.InvariantCulture);

    private static List<(double X, double Y)> SampleFunction(Func<double, double> fn, double xMin, double xMax, int count = 120)
    {
        var pts = new List<(double X, double Y)>(count + 1);
        for (int i = 0; i <= count; i++)
        {
            double x = xMin + (xMax - xMin) * i / count;
            pts.Add((x, fn(x)));
        }
        return pts;
    }

    private static void DrawArrowScreen(SKCanvas canvas, float x1, float y1, float x2, float y2, SKColor color, float width = 2f)
    {
        float dx = x2 - x1;
        float dy = y2 - y1;
        float len = MathF.Sqrt(dx * dx + dy * dy);
        if (len < 3f)
            return;

        using var linePaint = new SKPaint
        {
            Color = color,
            StrokeWidth = width,
            IsAntialias = true,
            StrokeCap = SKStrokeCap.Round
        };
        canvas.DrawLine(x1, y1, x2, y2, linePaint);

        float angle = MathF.Atan2(dy, dx);
        float head = Math.Min(9f, len * 0.45f);
        using var arrow = new SKPath();
        arrow.MoveTo(x2, y2);
        arrow.LineTo(x2 - head * MathF.Cos(angle - 0.45f), y2 - head * MathF.Sin(angle - 0.45f));
        arrow.LineTo(x2 - head * MathF.Cos(angle + 0.45f), y2 - head * MathF.Sin(angle + 0.45f));
        arrow.Close();
        using var fill = new SKPaint { Color = color, IsAntialias = true };
        canvas.DrawPath(arrow, fill);
    }

    // 1. Local Search: Hill climbing neighborhood moves + random restart escaping local peak
    private static void GenerateLocalSearch(string outputPath)
    {
        static double Objective(double x) =>
            2.1 + 0.95 * Math.Sin(1.15 * x) + 0.65 * Math.Cos(2.05 * x - 0.4) + 0.09 * x;

        var curve = SampleFunction(Objective, 0.0, 10.0, 140);
        const double stepSize = 0.45;

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        var trace = new List<(double X, double F, string Note, bool Restarted)>();

        void AddFrame(string stepTitle, string detail, double curX, double leftX, double rightX, string decision, bool isRestart, bool isFinal = false)
        {
            var snapTrace = trace.ToList();
            double curF = Objective(curX);
            double leftF = Objective(leftX);
            double rightF = Objective(rightX);
            double bestX = snapTrace.Count > 0 ? snapTrace.OrderByDescending(t => t.F).First().X : curX;
            double bestF = Objective(bestX);
            int frameIdx = steps.Count;

            steps.Add((isFinal ? 2500 : 1050, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Local Search", frameIdx, 9, stepTitle, detail);
                RenderHelpers.DrawRoundedPanel(canvas, LeftMainPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, RightSidePanel, 10);
                VisualizerPrimitives.DrawPanelTitle(canvas, LeftMainPanel, "1D Objective Landscape f(x)", $"step={stepSize:F2}", RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPanelTitle(canvas, RightSidePanel, "Neighborhood N(x)", decision, isRestart ? VisualizerPrimitives.Violet : RenderHelpers.Amber);

                var vp = new PlotViewport(new SKRect(LeftMainPanel.Left + 26, LeftMainPanel.Top + 44, LeftMainPanel.Right - 20, LeftMainPanel.Bottom - 26), 0.0, 10.0, 0.4, 4.5);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "Candidate x", "f(x)", drawZeroLines: false);
                VisualizerPrimitives.DrawCurve(canvas, vp, curve, RenderHelpers.Cyan, 2.5f);

                if (snapTrace.Count >= 2)
                {
                    var pathPts = snapTrace.Select(t => (t.X, t.F)).ToList();
                    VisualizerPrimitives.DrawPolyline(canvas, vp, pathPts, RenderHelpers.TextMuted.WithAlpha(160), 1.8f);
                }

                var pts = new List<(double X, double Y, SKColor Color, float Radius, string? Label)>();
                foreach (var t in snapTrace)
                {
                    pts.Add((t.X, t.F, t.Restarted ? VisualizerPrimitives.Violet : VisualizerPrimitives.Slate, 4.2f, null));
                }

                if (!isFinal)
                {
                    pts.Add((leftX, leftF, RenderHelpers.Amber, 5.5f, "x-dx"));
                    pts.Add((rightX, rightF, RenderHelpers.Amber, 5.5f, "x+dx"));
                }
                pts.Add((bestX, bestF, RenderHelpers.Emerald, 6.5f, "Best"));
                pts.Add((curX, curF, isFinal ? RenderHelpers.Emerald : RenderHelpers.Cyan, 7.5f, "Cur"));
                VisualizerPrimitives.DrawScatterPoints(canvas, vp, pts);

                VisualizerPrimitives.DrawKeyValueLines(canvas, RightSidePanel, RightSidePanel.Top + 56f,
                [
                    ("Current x", Fmt(curX), RenderHelpers.Cyan),
                    ("Current f(x)", Fmt(curF), RenderHelpers.TextPrimary),
                    ("Left N(x-dx)", $"{Fmt(leftX)} -> {Fmt(leftF)}", leftF > curF ? RenderHelpers.Emerald : RenderHelpers.TextMuted),
                    ("Right N(x+dx)", $"{Fmt(rightX)} -> {Fmt(rightF)}", rightF > curF ? RenderHelpers.Emerald : RenderHelpers.TextMuted),
                    ("Best f*", $"{Fmt(bestF)} at x={Fmt(bestX)}", RenderHelpers.Emerald),
                    ("Move Rule", decision, isFinal ? RenderHelpers.Emerald : RenderHelpers.Amber),
                ], 28f);

                var logBox = new SKRect(RightSidePanel.Left + 14, RightSidePanel.Top + 236, RightSidePanel.Right - 14, RightSidePanel.Bottom - 14);
                using var bg = new SKPaint { Color = DarkSurface, IsAntialias = true };
                canvas.DrawRoundRect(logBox, 6, 6, bg);
                var rows = snapTrace.TakeLast(5).Select((t, idx) => ($"#{Math.Max(1, snapTrace.Count - 4 + idx)}", $"x={Fmt(t.X)} f={Fmt(t.F)} {t.Note}", (SKColor?)(t.Restarted ? VisualizerPrimitives.Violet : RenderHelpers.TextPrimary))).ToList();
                VisualizerPrimitives.DrawKeyValueLines(canvas, logBox, logBox.Top + 22f, rows, 20f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Current State"),
                    (RenderHelpers.Amber, "Neighbors N(x)"),
                    (VisualizerPrimitives.Violet, "Random Restart"),
                    (RenderHelpers.Emerald, "Best Optimum")
                ]);
            }));
        }

        // Run hill climbing from x = 1.15 -> gets stuck at local peak near x ~ 1.75 -> restart at x = 6.2 -> climb to global peak near x ~ 7.05
        double x = 1.05;
        trace.Add((x, Objective(x), "init", false));
        AddFrame("Initialize Candidate", "Start hill climbing from x = 1.05", x, Math.Max(0, x - stepSize), Math.Min(10, x + stepSize), "Evaluate N(x)", false);

        for (int i = 0; i < 2; i++)
        {
            double l = Math.Max(0, x - stepSize);
            double r = Math.Min(10, x + stepSize);
            double fl = Objective(l);
            double fr = Objective(r);
            x = fr >= fl ? r : l;
            trace.Add((x, Objective(x), "climb", false));
            AddFrame("Hill-Climb Step", $"Move to improving neighbor x = {Fmt(x)}, f = {Fmt(Objective(x))}", x, Math.Max(0, x - stepSize), Math.Min(10, x + stepSize), "Accept better neighbor", false);
        }

        // Local optimum trap
        AddFrame("Local Optimum Reached", $"Both neighbors lower than f({Fmt(x)}) = {Fmt(Objective(x))}; search stalls", x, Math.Max(0, x - stepSize), Math.Min(10, x + stepSize), "No improving move!", false);

        // Random restart
        x = 5.95;
        trace.Add((x, Objective(x), "restart", true));
        AddFrame("Random Restart", "Escape local peak by restarting at x = 5.95", x, Math.Max(0, x - stepSize), Math.Min(10, x + stepSize), "Jump to new basin", true);

        for (int i = 0; i < 3; i++)
        {
            double l = Math.Max(0, x - stepSize);
            double r = Math.Min(10, x + stepSize);
            double fl = Objective(l);
            double fr = Objective(r);
            if (Math.Max(fl, fr) > Objective(x))
            {
                x = fr >= fl ? r : l;
                trace.Add((x, Objective(x), "climb", false));
                AddFrame("Ascend New Basin", $"Neighbor improves f(x) to {Fmt(Objective(x))} at x = {Fmt(x)}", x, Math.Max(0, x - stepSize), Math.Min(10, x + stepSize), "Steepest ascent", false);
            }
        }

        AddFrame("Global Optimum Found", $"Converged at x = {Fmt(x)} with best f* = {Fmt(Objective(x))}", x, Math.Max(0, x - stepSize), Math.Min(10, x + stepSize), "Local search complete", false, isFinal: true);
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 2. Simulated Annealing: Metropolis acceptance + cooling schedule
    private static void GenerateSimulatedAnnealing(string outputPath)
    {
        static double Energy(double x) =>
            2.2 + 0.85 * Math.Sin(1.35 * x) + 0.95 * Math.Cos(2.2 * x) - 0.14 * x;

        var curve = SampleFunction(Energy, 0.5, 9.5, 140);
        var candidates = new (double CandX, double Temp, string Note)[]
        {
            (1.95, 2.50, "Start in shallow basin"),
            (2.90, 1.85, "Uphill barrier test"),
            (4.15, 1.30, "Accept uphill -> escape!"),
            (5.15, 0.90, "Downhill toward deep well"),
            (6.05, 0.62, "Slide down global valley"),
            (7.15, 0.42, "Explore near minimum"),
            (6.65, 0.28, "Reject uphill at low T"),
            (6.88, 0.18, "Fine-tune global min")
        };

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        double curX = 1.80;
        double bestX = curX;
        var tempHist = new List<(double Step, double T)>();
        var energyHist = new List<(double Step, double E)>();

        for (int i = 0; i < candidates.Length; i++)
        {
            var (candX, temp, note) = candidates[i];
            double curE = Energy(curX);
            double candE = Energy(candX);
            double dE = candE - curE;
            double prob = dE <= 0 ? 1.0 : Math.Exp(-dE / temp);
            bool accept = i != 6 && (dE <= 0 || prob >= 0.38);

            if (i == 0)
            {
                curX = candX;
                curE = Energy(curX);
                bestX = curX;
                prob = 1.0;
                dE = 0.0;
                accept = true;
            }
            else if (accept)
            {
                curX = candX;
                if (Energy(curX) < Energy(bestX))
                    bestX = curX;
            }

            tempHist.Add((i + 1, temp));
            energyHist.Add((i + 1, Energy(curX)));

            var tSnap = tempHist.ToList();
            var eSnap = energyHist.ToList();
            double drawCurX = curX;
            double drawBestX = bestX;
            bool isFinal = i == candidates.Length - 1;
            int stepIdx = i;
            string accStr = dE <= 0 ? "dE <= 0 (P=1.00)" : $"dE={Fmt(dE)} -> P={Fmt(prob)}";

            steps.Add((isFinal ? 2500 : 1050, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Simulated Annealing", stepIdx, candidates.Length, note,
                    $"T={Fmt(temp)} | {accStr} | {(accept ? "ACCEPTED" : "REJECTED")}");
                RenderHelpers.DrawRoundedPanel(canvas, LeftMainPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, RightSidePanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, LeftMainPanel, "Energy Landscape E(x)", $"T = {Fmt(temp)}", RenderHelpers.Amber);
                var vp = new PlotViewport(new SKRect(LeftMainPanel.Left + 26, LeftMainPanel.Top + 44, LeftMainPanel.Right - 20, LeftMainPanel.Bottom - 26), 0.5, 9.5, -0.2, 4.2);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "State x", "Energy E(x)", drawZeroLines: false);
                VisualizerPrimitives.DrawCurve(canvas, vp, curve, RenderHelpers.Cyan, 2.4f);

                var pts = new List<(double X, double Y, SKColor Color, float Radius, string? Label)>
                {
                    (candX, candE, accept ? RenderHelpers.Emerald : RenderHelpers.Rose, 6f, accept ? "Cand (OK)" : "Cand (Rej)"),
                    (drawBestX, Energy(drawBestX), VisualizerPrimitives.Violet, 6f, "Best"),
                    (drawCurX, Energy(drawCurX), RenderHelpers.Amber, 7.5f, "State")
                };
                VisualizerPrimitives.DrawScatterPoints(canvas, vp, pts);

                VisualizerPrimitives.DrawPanelTitle(canvas, RightSidePanel, "Cooling & Metropolis", accept ? "ACCEPT" : "REJECT", accept ? RenderHelpers.Emerald : RenderHelpers.Rose);
                var vpCool = new PlotViewport(new SKRect(RightSidePanel.Left + 24, RightSidePanel.Top + 44, RightSidePanel.Right - 18, RightSidePanel.Top + 204), 1.0, candidates.Length, 0.0, 2.8);
                VisualizerPrimitives.DrawPlotAxes(canvas, vpCool, "Iter", "T / E", drawZeroLines: false);
                VisualizerPrimitives.DrawCurve(canvas, vpCool, tSnap, RenderHelpers.Amber, 2.2f);
                VisualizerPrimitives.DrawCurve(canvas, vpCool, eSnap, RenderHelpers.Emerald, 2.2f);

                VisualizerPrimitives.DrawKeyValueLines(canvas, RightSidePanel, RightSidePanel.Top + 236f,
                [
                    ("Temperature T", Fmt(temp), RenderHelpers.Amber),
                    ("Current E(x)", Fmt(Energy(drawCurX)), RenderHelpers.TextPrimary),
                    ("Candidate E'", Fmt(candE), accept ? RenderHelpers.Emerald : RenderHelpers.Rose),
                    ("Delta E", Fmt(dE), dE <= 0 ? RenderHelpers.Emerald : RenderHelpers.Amber),
                    ("exp(-dE/T)", Fmt(prob), RenderHelpers.Cyan),
                    ("Global Best", $"x={Fmt(drawBestX)}, E*={Fmt(Energy(drawBestX))}", RenderHelpers.Emerald)
                ], 23f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Amber, "Current State / Temp T"),
                    (RenderHelpers.Emerald, "Accepted / Energy E"),
                    (RenderHelpers.Rose, "Rejected Uphill"),
                    (VisualizerPrimitives.Violet, "Best E*")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 3. Genetic Algorithm: Population bitstrings, selection, crossover, mutation
    private static void GenerateGeneticAlgorithm(string outputPath)
    {
        const string target = "10110110";
        static int Fitness(string bits)
        {
            int score = 0;
            for (int i = 0; i < target.Length; i++)
                if (bits[i] == target[i]) score++;
            return score;
        }

        var generations = new (string Phase, string Detail, string[] Pop, int CutPos, int MutRow, int MutBit, int[] SelPair)[]
        {
            ("Init Generation 0", "Random 6-chromosome population (target 10110110)", ["01100011", "10011010", "00110101", "11001100", "01010010", "10100101"], -1, -1, -1, []),
            ("Tournament Selection", "Select top parents P0 (fit=5) and P1 (fit=5)", ["10100101", "10011010", "01100011", "00110101", "11001100", "01010010"], -1, -1, -1, [0, 1]),
            ("1-Point Crossover", "Swap tails after bit index 4 between P0 & P1", ["10101010", "10010101", "10100101", "00110101", "01100011", "10011010"], 4, -1, -1, [0, 1]),
            ("Bit-Flip Mutation", "Flip bit [3] in offspring #0: 10101010 -> 10111010", ["10111010", "10010101", "10100101", "00110101", "01100011", "10011010"], -1, 0, 3, [0]),
            ("Gen 2 Crossover", "Recombine 10111010 x 10100101 at cut index 5", ["10111101", "10100010", "10111010", "10100101", "10010101", "00110101"], 5, -1, -1, [0, 1]),
            ("Elitism & Mutation", "Mutate bit [4] of 10111101 -> 10110101 (fit=7)", ["10110101", "10111010", "10100101", "10111101", "10010101", "10100010"], -1, 0, 4, [0]),
            ("Gen 3 Crossover", "Cross 10110101 x 10100010 at cut index 6", ["10110110", "10100001", "10110101", "10111010", "10100101", "10111101"], 6, -1, -1, [0, 1]),
            ("Target Converged", "Optimal chromosome 10110110 achieves 8/8 fitness", ["10110110", "10110101", "10111010", "10111101", "10100101", "10100001"], -1, -1, -1, [0])
        };

        var avgFitHistory = new List<(double X, double Y)>();
        var maxFitHistory = new List<(double X, double Y)>();
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();

        for (int s = 0; s < generations.Length; s++)
        {
            var g = generations[s];
            int[] fits = g.Pop.Select(Fitness).ToArray();
            double avg = fits.Average();
            int max = fits.Max();
            avgFitHistory.Add((s, avg));
            maxFitHistory.Add((s, max));

            var avgSnap = avgFitHistory.ToList();
            var maxSnap = maxFitHistory.ToList();
            bool isFinal = s == generations.Length - 1;
            int stepIdx = s;

            steps.Add((isFinal ? 2500 : 1050, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Genetic Algorithm", stepIdx, generations.Length, g.Phase, g.Detail);
                RenderHelpers.DrawRoundedPanel(canvas, LeftMainPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, RightSidePanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, LeftMainPanel, "Chromosome Population (Target: 10110110)", $"Max={max}/8", max == 8 ? RenderHelpers.Emerald : RenderHelpers.Cyan);

                for (int r = 0; r < g.Pop.Length; r++)
                {
                    float rowY = LeftMainPanel.Top + 46f + r * 52f;
                    var stripRect = new SKRect(LeftMainPanel.Left + 44, rowY, LeftMainPanel.Right - 72, rowY + 38f);
                    string[] labels = g.Pop[r].Select(c => c.ToString()).ToArray();
                    var fills = new SKColor[labels.Length];
                    for (int b = 0; b < labels.Length; b++)
                    {
                        if (r == g.MutRow && b == g.MutBit)
                            fills[b] = RenderHelpers.Rose;
                        else if (g.CutPos > 0 && g.SelPair.Contains(r) && b >= g.CutPos)
                            fills[b] = RenderHelpers.Amber;
                        else if (g.Pop[r][b] == target[b])
                            fills[b] = SKColor.Parse("#065F46");
                        else
                            fills[b] = RenderHelpers.NodeDefault;
                    }
                    VisualizerPrimitives.DrawCellStrip(canvas, stripRect, labels, fills);

                    using var lblFont = new SKFont(bold, 11.5f);
                    using var pPaint = new SKPaint { Color = g.SelPair.Contains(r) ? RenderHelpers.Cyan : RenderHelpers.TextMuted, IsAntialias = true };
                    canvas.DrawText($"C{r}", LeftMainPanel.Left + 18, rowY + 24f, SKTextAlign.Left, lblFont, pPaint);

                    using var fPaint = new SKPaint { Color = fits[r] == 8 ? RenderHelpers.Emerald : RenderHelpers.TextPrimary, IsAntialias = true };
                    canvas.DrawText($"f={fits[r]}/8", LeftMainPanel.Right - 16, rowY + 24f, SKTextAlign.Right, lblFont, fPaint);
                }

                if (g.CutPos > 0)
                {
                    float cutX = LeftMainPanel.Left + 44 + (LeftMainPanel.Width - 116) * (g.CutPos / 8f);
                    using var dash = SKPathEffect.CreateDash([5f, 4f], 0);
                    using var cutPaint = new SKPaint { Color = RenderHelpers.Amber, StrokeWidth = 2f, PathEffect = dash, IsAntialias = true };
                    canvas.DrawLine(cutX, LeftMainPanel.Top + 42f, cutX, LeftMainPanel.Top + 152f, cutPaint);
                }

                VisualizerPrimitives.DrawPanelTitle(canvas, RightSidePanel, "Fitness Progress", $"Avg={Fmt(avg)}", RenderHelpers.Emerald);
                var vp = new PlotViewport(new SKRect(RightSidePanel.Left + 24, RightSidePanel.Top + 44, RightSidePanel.Right - 18, RightSidePanel.Top + 216), 0, generations.Length - 1, 2, 8.5);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "Step", "Fit", drawZeroLines: false);
                VisualizerPrimitives.DrawCurve(canvas, vp, maxSnap, RenderHelpers.Emerald, 2.5f);
                VisualizerPrimitives.DrawCurve(canvas, vp, avgSnap, RenderHelpers.Cyan, 2.0f, dashed: true);

                VisualizerPrimitives.DrawKeyValueLines(canvas, RightSidePanel, RightSidePanel.Top + 250f,
                [
                    ("Best String", g.Pop[Array.IndexOf(fits, max)], RenderHelpers.Emerald),
                    ("Max Fitness", $"{max} / 8", RenderHelpers.Emerald),
                    ("Mean Fitness", Fmt(avg), RenderHelpers.Cyan),
                    ("Operator", g.Phase, RenderHelpers.Amber),
                    ("Cut / Mut", g.CutPos > 0 ? $"cut@{g.CutPos}" : (g.MutBit >= 0 ? $"flip[{g.MutBit}]" : "none"), RenderHelpers.TextPrimary)
                ], 23f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (SKColor.Parse("#065F46"), "Matched Gene"),
                    (RenderHelpers.Amber, "Crossover Tail"),
                    (RenderHelpers.Rose, "Mutated Bit"),
                    (RenderHelpers.Emerald, "Best Fitness")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 4. Genetic Programming: Expression AST subtree crossover + symbolic regression curve
    private static void GenerateGeneticProgramming(string outputPath)
    {
        static double TargetFn(double x) => x * x + x + 1.0;

        static double Rmse(Func<double, double> f)
        {
            double sum = 0;
            int n = 21;
            for (int i = 0; i < n; i++)
            {
                double x = -2.0 + 4.0 * i / (n - 1);
                double d = f(x) - TargetFn(x);
                sum += d * d;
            }
            return Math.Sqrt(sum / n);
        }

        var targetPts = SampleFunction(TargetFn, -2.0, 2.0, 80);

        TreeNodeVis[] BuildParentA(NodeVisState subState) =>
        [
            new(175, 148, "+", null, NodeVisState.Default),
            new(115, 224, "*", null, NodeVisState.Visited, 0),
            new(235, 224, "2", null, subState, 0),
            new(80, 300, "x", null, NodeVisState.Visited, 1),
            new(150, 300, "x", null, NodeVisState.Visited, 1)
        ];

        TreeNodeVis[] BuildParentB(NodeVisState subState) =>
        [
            new(415, 148, "*", null, NodeVisState.Default),
            new(355, 224, "+", null, subState, 0),
            new(475, 224, "x", null, NodeVisState.Default, 0),
            new(320, 300, "x", null, subState, 1),
            new(390, 300, "1", null, subState, 1)
        ];

        TreeNodeVis[] BuildChild(string rightOp, NodeVisState rightState, bool solved) =>
        [
            new(295, 142, "+", null, solved ? NodeVisState.Path : NodeVisState.Active),
            new(195, 222, "*", null, solved ? NodeVisState.Path : NodeVisState.Visited, 0),
            new(395, 222, rightOp, null, rightState, 0),
            new(150, 306, "x", null, solved ? NodeVisState.Path : NodeVisState.Visited, 1),
            new(240, 306, "x", null, solved ? NodeVisState.Path : NodeVisState.Visited, 1),
            new(350, 306, "x", null, rightState, 2),
            new(440, 306, "1", null, rightState, 2)
        ];

        var stages = new (string Title, string Detail, string Expr, Func<double, double> CandFn, int Mode)[]
        {
            ("Gen 0 Population", "Evaluate random trees: A=(x*x)+2 vs B=(x+1)*x", "(x * x) + 2", x => x * x + 2.0, 0),
            ("Tournament Select", "Select Parent A and Parent B for subtree recombination", "(x * x) + 2", x => x * x + 2.0, 1),
            ("Pick Crossover Nodes", "Mark leaf '2' in A and subtree '(x+1)' in B", "(x + 1) * x", x => (x + 1.0) * x, 2),
            ("Subtree Crossover", "Replace '2' in A with '(x - 1)' variant -> (x*x)+(x-1)", "(x * x) + (x - 1)", x => x * x + (x - 1.0), 3),
            ("Subtree Mutation", "Point-mutate '-' -> '+' in right branch: (x*x)+(x+1)", "(x * x) + (x + 1)", x => x * x + x + 1.0, 4),
            ("Exact Symbolic Fit", "Offspring AST matches f(x) = x^2 + x + 1 with RMSE = 0.00", "(x * x) + (x + 1)", x => x * x + x + 1.0, 5)
        };

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int i = 0; i < stages.Length; i++)
        {
            var st = stages[i];
            double err = Rmse(st.CandFn);
            var candPts = SampleFunction(st.CandFn, -2.0, 2.0, 80);
            bool isFinal = i == stages.Length - 1;
            int idx = i;

            steps.Add((isFinal ? 2500 : 1100, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Genetic Programming", idx, stages.Length, st.Title, st.Detail);
                RenderHelpers.DrawRoundedPanel(canvas, LeftMainPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, RightSidePanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, LeftMainPanel, "Expression AST Evolution", st.Expr, isFinal ? RenderHelpers.Emerald : RenderHelpers.Cyan);

                if (st.Mode <= 2)
                {
                    var pA = BuildParentA(st.Mode == 2 ? NodeVisState.Queued : NodeVisState.Default);
                    var pB = BuildParentB(st.Mode == 2 ? NodeVisState.Highlight : NodeVisState.Default);
                    VisualizerPrimitives.DrawTree(canvas, LeftMainPanel, pA, 18f);
                    VisualizerPrimitives.DrawTree(canvas, LeftMainPanel, pB, 18f);

                    using var lblFont = new SKFont(bold, 12f);
                    using var pPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };
                    canvas.DrawText("Parent A: (x*x)+2", 175, 360, SKTextAlign.Center, lblFont, pPaint);
                    canvas.DrawText("Parent B: (x+1)*x", 415, 360, SKTextAlign.Center, lblFont, pPaint);
                }
                else
                {
                    string op = st.Mode == 3 ? "-" : "+";
                    var cNodes = BuildChild(op, st.Mode >= 4 ? NodeVisState.Path : NodeVisState.Active, isFinal);
                    VisualizerPrimitives.DrawTree(canvas, LeftMainPanel, cNodes, 20f);
                }

                VisualizerPrimitives.DrawPanelTitle(canvas, RightSidePanel, "Symbolic Regression Fit", $"RMSE={Fmt(err)}", err < 0.01 ? RenderHelpers.Emerald : RenderHelpers.Amber);
                var vp = new PlotViewport(new SKRect(RightSidePanel.Left + 24, RightSidePanel.Top + 44, RightSidePanel.Right - 18, RightSidePanel.Top + 236), -2.0, 2.0, -1.0, 7.5);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "x", "y");
                VisualizerPrimitives.DrawCurve(canvas, vp, targetPts, RenderHelpers.Emerald, 2.5f, dashed: true);
                VisualizerPrimitives.DrawCurve(canvas, vp, candPts, RenderHelpers.Cyan, 2.4f);

                VisualizerPrimitives.DrawKeyValueLines(canvas, RightSidePanel, RightSidePanel.Top + 270f,
                [
                    ("Target", "x^2 + x + 1", RenderHelpers.Emerald),
                    ("Best AST", st.Expr, RenderHelpers.Cyan),
                    ("RMSE Error", Fmt(err, 3), err < 0.01 ? RenderHelpers.Emerald : RenderHelpers.Amber),
                    ("Function Set", "{+, -, *, /}", RenderHelpers.TextMuted),
                    ("Terminal Set", "{x, 1, 2}", RenderHelpers.TextMuted)
                ], 23f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Emerald, "Target x^2+x+1"),
                    (RenderHelpers.Cyan, "Candidate AST"),
                    (RenderHelpers.Amber, "Crossover Donor"),
                    (VisualizerPrimitives.Violet, "Subtree Swap")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 5. Holland's Schema Theorem: Building-block schema H = 1*0*1* growth bound
    private static void GenerateHollandsSchemaTheorem(string outputPath)
    {
        const string schema = "1*0*1*"; // L=6, order o(H)=3, defining length delta(H)=4
        const int L = 6;
        const int order = 3;
        const int delta = 4;
        const double pc = 0.70;
        const double pm = 0.02;

        static bool MatchesSchema(string s) => s[0] == '1' && s[2] == '0' && s[4] == '1';
        static int PopFitness(string s)
        {
            int f = 1 + s.Count(c => c == '1');
            if (MatchesSchema(s)) f += 4;
            return f;
        }

        var gens = new string[][]
        {
            ["110010", "011011", "001100", "100111", "010101", "111001", "001010", "101100"],
            ["110010", "100111", "110110", "011011", "100010", "001100", "110011", "010101"],
            ["110010", "110110", "100010", "110011", "100111", "110111", "100011", "011011"],
            ["110010", "110110", "110011", "110111", "100010", "100111", "100011", "110110"],
            ["110010", "110110", "110011", "110111", "100010", "100011", "110111", "110010"],
            ["110110", "110111", "110011", "110010", "110110", "110111", "100111", "110111"]
        };

        var actualCounts = new List<(double X, double Y)>();
        var lowerBounds = new List<(double X, double Y)>();
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();

        for (int t = 0; t < gens.Length; t++)
        {
            var pop = gens[t];
            var fits = pop.Select(PopFitness).ToArray();
            var matched = pop.Select(MatchesSchema).ToArray();
            int mH = matched.Count(b => b);
            double fAvg = fits.Average();
            double fH = mH > 0 ? fits.Where((_, idx) => matched[idx]).Average() : 0;
            double survivalFactor = 1.0 - pc * delta / (L - 1.0) - order * pm;
            double expNext = mH * (fH / Math.Max(0.01, fAvg)) * survivalFactor;

            actualCounts.Add((t, mH));
            lowerBounds.Add((t, t == 0 ? mH : Math.Min(8.0, expNext)));

            var actSnap = actualCounts.ToList();
            var bndSnap = lowerBounds.ToList();
            bool isFinal = t == gens.Length - 1;
            int stepIdx = t;

            steps.Add((isFinal ? 2500 : 1100, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Holland's Schema Theorem", stepIdx, gens.Length, $"Generation t = {stepIdx}",
                    $"Schema H={schema} (o=3, delta=4) | m(H,t)={mH}/8 | E[m(t+1)] >= {Fmt(expNext)}");
                RenderHelpers.DrawRoundedPanel(canvas, LeftMainPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, RightSidePanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, LeftMainPanel, $"Population Strings vs Schema H = {schema}", $"Matches: {mH}/8", RenderHelpers.Emerald);

                var templateRect = new SKRect(LeftMainPanel.Left + 80, LeftMainPanel.Top + 42, LeftMainPanel.Right - 90, LeftMainPanel.Top + 76);
                VisualizerPrimitives.DrawCellStrip(canvas, templateRect, ["1", "*", "0", "*", "1", "*"],
                    [RenderHelpers.Amber, RenderHelpers.NodeDefault, RenderHelpers.Amber, RenderHelpers.NodeDefault, RenderHelpers.Amber, RenderHelpers.NodeDefault]);

                for (int r = 0; r < pop.Length; r++)
                {
                    float y = LeftMainPanel.Top + 92f + r * 43f;
                    var rowRect = new SKRect(LeftMainPanel.Left + 80, y, LeftMainPanel.Right - 90, y + 32f);
                    bool isM = matched[r];
                    string[] chars = pop[r].Select(c => c.ToString()).ToArray();
                    var fills = new SKColor[L];
                    for (int b = 0; b < L; b++)
                    {
                        bool fixedPos = b == 0 || b == 2 || b == 4;
                        fills[b] = isM
                            ? (fixedPos ? RenderHelpers.Emerald : SKColor.Parse("#065F46"))
                            : (fixedPos ? RenderHelpers.Rose : RenderHelpers.NodeDefault);
                    }
                    VisualizerPrimitives.DrawCellStrip(canvas, rowRect, chars, fills);

                    using var font = new SKFont(bold, 11.5f);
                    using var lblP = new SKPaint { Color = isM ? RenderHelpers.Emerald : RenderHelpers.TextMuted, IsAntialias = true };
                    canvas.DrawText($"x{r}", LeftMainPanel.Left + 24, y + 20f, SKTextAlign.Left, font, lblP);
                    canvas.DrawText($"f={fits[r]}", LeftMainPanel.Right - 20, y + 20f, SKTextAlign.Right, font, lblP);
                }

                VisualizerPrimitives.DrawPanelTitle(canvas, RightSidePanel, "Schema Growth Trajectory", "Observed vs Bound", RenderHelpers.Cyan);
                var vp = new PlotViewport(new SKRect(RightSidePanel.Left + 24, RightSidePanel.Top + 44, RightSidePanel.Right - 18, RightSidePanel.Top + 216), 0, gens.Length - 1, 0, 8.5);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "Gen t", "Count", drawZeroLines: false);
                VisualizerPrimitives.DrawCurve(canvas, vp, actSnap, RenderHelpers.Emerald, 2.5f);
                VisualizerPrimitives.DrawCurve(canvas, vp, bndSnap, RenderHelpers.Amber, 2.0f, dashed: true);

                VisualizerPrimitives.DrawKeyValueLines(canvas, RightSidePanel, RightSidePanel.Top + 250f,
                [
                    ("Order o(H)", "3 fixed bits", RenderHelpers.Amber),
                    ("Def. Len delta", "4 (pos 5 - pos 1)", RenderHelpers.Amber),
                    ("f(H) / f_avg", $"{Fmt(fH)} / {Fmt(fAvg)} = {Fmt(fH / fAvg)}", RenderHelpers.Emerald),
                    ("Survival Prob", Fmt(survivalFactor, 3), RenderHelpers.Cyan),
                    ("m(H,t) -> Bound", $"{mH} -> >= {Fmt(expNext)}", RenderHelpers.Emerald)
                ], 23f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Amber, "Fixed Schema Bits"),
                    (RenderHelpers.Emerald, "Observed m(H,t)"),
                    (RenderHelpers.Rose, "Schema Mismatch"),
                    (RenderHelpers.Cyan, "Building Block Ratio")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 6. Differential Evolution: DE/rand/1/bin vector mutation, binomial crossover, greedy selection
    private static void GenerateDifferentialEvolution(string outputPath)
    {
        static double Loss(double x, double y) => (x - 1.2) * (x - 1.2) + 1.4 * (y + 0.6) * (y + 0.6);

        var pop = new (double X, double Y)[]
        {
            (-2.4, 2.1), (-1.8, -1.9), (2.7, 2.3), (2.4, -2.2),
            (-0.6, 2.5), (0.3, -2.4), (-2.6, 0.4), (3.1, 0.7)
        };

        const double F = 0.75;
        const double CR = 0.7;
        var rng = new Random(17);

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        int totalFrames = 8;

        for (int frame = 0; frame < totalFrames; frame++)
        {
            int targetIdx = frame % pop.Length;
            int r1 = (targetIdx + 1) % pop.Length;
            int r2 = (targetIdx + 3) % pop.Length;
            int r3 = (targetIdx + 5) % pop.Length;

            var xT = pop[targetIdx];
            var a = pop[r1];
            var b = pop[r2];
            var c = pop[r3];

            double vx = Math.Clamp(a.X + F * (b.X - c.X), -3.2, 3.4);
            double vy = Math.Clamp(a.Y + F * (b.Y - c.Y), -2.8, 2.8);
            double ux = (frame % 2 == 0 || rng.NextDouble() < CR) ? vx : xT.X;
            double uy = (frame % 2 == 1 || rng.NextDouble() < CR) ? vy : xT.Y;

            double fTarget = Loss(xT.X, xT.Y);
            double fTrial = Loss(ux, uy);
            bool improved = fTrial <= fTarget;

            var popSnap = pop.ToArray();
            if (improved)
                pop[targetIdx] = (ux, uy);

            var best = pop.OrderBy(p => Loss(p.X, p.Y)).First();
            double bestLoss = Loss(best.X, best.Y);
            bool isFinal = frame == totalFrames - 1;
            int stepIdx = frame;

            steps.Add((isFinal ? 2500 : 1050, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Differential Evolution", stepIdx, totalFrames,
                    $"DE/rand/1/bin Target x[{targetIdx}]",
                    $"v = x[{r1}] + {F:F2}(x[{r2}]-x[{r3}]) | f(u)={Fmt(fTrial)} vs f(x)={Fmt(fTarget)} -> {(improved ? "ACCEPT" : "KEEP")}");
                RenderHelpers.DrawRoundedPanel(canvas, LeftMainPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, RightSidePanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, LeftMainPanel, "2D Search Space (Target Optimum: 1.2, -0.6)", $"Best f={Fmt(bestLoss)}", RenderHelpers.Emerald);
                var vp = new PlotViewport(new SKRect(LeftMainPanel.Left + 26, LeftMainPanel.Top + 44, LeftMainPanel.Right - 20, LeftMainPanel.Bottom - 26), -3.5, 3.8, -3.0, 3.0);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "x1", "x2");
                VisualizerPrimitives.DrawContourRings(canvas, vp, 1.2, -0.6, 0.75, 0.62, [0.8, 1.6, 2.5, 3.6, 4.8], VisualizerPrimitives.Slate);

                // Difference vector r3 -> r2 and donor construction from r1 -> v
                DrawArrowScreen(canvas, vp.MapX(c.X), vp.MapY(c.Y), vp.MapX(b.X), vp.MapY(b.Y), RenderHelpers.Amber, 1.8f);
                DrawArrowScreen(canvas, vp.MapX(a.X), vp.MapY(a.Y), vp.MapX(vx), vp.MapY(vy), VisualizerPrimitives.Violet, 2.2f);

                var scatter = new List<(double X, double Y, SKColor Color, float Radius, string? Label)>();
                for (int i = 0; i < popSnap.Length; i++)
                {
                    if (i == targetIdx) scatter.Add((popSnap[i].X, popSnap[i].Y, RenderHelpers.Cyan, 6.5f, $"x{i}"));
                    else if (i == r1 || i == r2 || i == r3) scatter.Add((popSnap[i].X, popSnap[i].Y, RenderHelpers.Amber, 5.5f, $"r{(i == r1 ? 1 : i == r2 ? 2 : 3)}"));
                    else scatter.Add((popSnap[i].X, popSnap[i].Y, VisualizerPrimitives.Slate, 4.5f, null));
                }
                scatter.Add((vx, vy, VisualizerPrimitives.Violet, 6.0f, "donor v"));
                scatter.Add((ux, uy, improved ? RenderHelpers.Emerald : RenderHelpers.Rose, 6.5f, "trial u"));
                scatter.Add((1.2, -0.6, RenderHelpers.Emerald, 5.0f, "opt"));
                VisualizerPrimitives.DrawScatterPoints(canvas, vp, scatter);

                VisualizerPrimitives.DrawPanelTitle(canvas, RightSidePanel, "Mutation & Crossover", improved ? "u replaces x" : "keep x", improved ? RenderHelpers.Emerald : RenderHelpers.Rose);
                VisualizerPrimitives.DrawKeyValueLines(canvas, RightSidePanel, RightSidePanel.Top + 56f,
                [
                    ("Base x[r1]", $"({Fmt(a.X)}, {Fmt(a.Y)})", RenderHelpers.Amber),
                    ("Diff (r2-r3)", $"({Fmt(b.X - c.X)}, {Fmt(b.Y - c.Y)})", RenderHelpers.Amber),
                    ("Donor v", $"({Fmt(vx)}, {Fmt(vy)})", VisualizerPrimitives.Violet),
                    ("Trial u", $"({Fmt(ux)}, {Fmt(uy)})", improved ? RenderHelpers.Emerald : RenderHelpers.Rose),
                    ("f(x_target)", Fmt(fTarget, 3), RenderHelpers.Cyan),
                    ("f(u_trial)", Fmt(fTrial, 3), improved ? RenderHelpers.Emerald : RenderHelpers.Rose),
                    ("Best f*", Fmt(bestLoss, 3), RenderHelpers.Emerald),
                    ("Hyperparams", $"NP={pop.Length}, F={F:F2}, CR={CR:F1}", RenderHelpers.TextMuted)
                ], 28f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Target x_i"),
                    (RenderHelpers.Amber, "r1, r2, r3 Vectors"),
                    (VisualizerPrimitives.Violet, "Donor v"),
                    (RenderHelpers.Emerald, "Accepted Trial u")
                ]);
            }));

            // Advance remaining population slightly between frames so swarm visibly contracts toward optimum
            for (int j = 0; j < pop.Length; j++)
            {
                if (j == targetIdx) continue;
                var p = pop[j];
                double nx = p.X + 0.22 * (best.X - p.X) + (rng.NextDouble() - 0.5) * 0.25;
                double ny = p.Y + 0.22 * (best.Y - p.Y) + (rng.NextDouble() - 0.5) * 0.25;
                if (Loss(nx, ny) < Loss(p.X, p.Y))
                    pop[j] = (nx, ny);
            }
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 7. Particle Swarm Optimization: Velocities pulled by pBest and gBest
    private static void GenerateParticleSwarmOptimization(string outputPath)
    {
        static double Cost(double x, double y) => (x - 1.5) * (x - 1.5) + (y - 1.0) * (y - 1.0) + 0.35 * Math.Sin(2.2 * x) * Math.Cos(2.2 * y);

        var pos = new (double X, double Y)[]
        {
            (-2.4, -2.0), (-1.9, 2.2), (2.9, -1.8), (-0.4, -2.3), (3.1, 2.4), (0.2, 2.6)
        };
        var vel = new (double X, double Y)[]
        {
            (0.4, 0.3), (0.3, -0.4), (-0.3, 0.4), (0.2, 0.5), (-0.4, -0.3), (0.2, -0.4)
        };
        var pBest = pos.ToArray();
        var gBest = pBest.OrderBy(p => Cost(p.X, p.Y)).First();

        const double w = 0.58;
        const double c1 = 0.85;
        const double c2 = 1.15;
        var rng = new Random(29);
        var gHist = new List<(double X, double Y)>();
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();

        for (int iter = 0; iter < 8; iter++)
        {
            var posSnap = pos.ToArray();
            var velSnap = vel.ToArray();
            var gSnap = gBest;
            double gCost = Cost(gSnap.X, gSnap.Y);
            gHist.Add((iter, gCost));
            var gHistSnap = gHist.ToList();
            bool isFinal = iter == 7;
            int stepIdx = iter;

            steps.Add((isFinal ? 2500 : 1000, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Particle Swarm Optimization", stepIdx, 8, $"Iteration {stepIdx}",
                    $"v = {w:F2}v + c1*r1*(pBest-x) + c2*r2*(gBest-x) | gBest=({Fmt(gSnap.X)}, {Fmt(gSnap.Y)}) f={Fmt(gCost)}");
                RenderHelpers.DrawRoundedPanel(canvas, LeftMainPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, RightSidePanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, LeftMainPanel, "Swarm Positions & Velocity Vectors", $"gBest f={Fmt(gCost, 3)}", RenderHelpers.Emerald);
                var vp = new PlotViewport(new SKRect(LeftMainPanel.Left + 26, LeftMainPanel.Top + 44, LeftMainPanel.Right - 20, LeftMainPanel.Bottom - 26), -3.2, 3.6, -2.8, 3.2);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "x", "y");
                VisualizerPrimitives.DrawContourRings(canvas, vp, 1.5, 1.0, 0.7, 0.7, [0.7, 1.5, 2.4, 3.4, 4.5], VisualizerPrimitives.Slate);

                var pts = new List<(double X, double Y, SKColor Color, float Radius, string? Label)>();
                for (int i = 0; i < posSnap.Length; i++)
                {
                    float sx = vp.MapX(posSnap[i].X);
                    float sy = vp.MapY(posSnap[i].Y);
                    float vx = vp.MapX(posSnap[i].X + velSnap[i].X * 0.8);
                    float vy = vp.MapY(posSnap[i].Y + velSnap[i].Y * 0.8);
                    DrawArrowScreen(canvas, sx, sy, vx, vy, RenderHelpers.Amber, 2f);
                    pts.Add((posSnap[i].X, posSnap[i].Y, RenderHelpers.Cyan, 5.5f, $"P{i}"));
                }
                pts.Add((gSnap.X, gSnap.Y, RenderHelpers.Emerald, 7.5f, "gBest"));
                VisualizerPrimitives.DrawScatterPoints(canvas, vp, pts);

                VisualizerPrimitives.DrawPanelTitle(canvas, RightSidePanel, "Global Best Convergence", $"Iter {stepIdx}/7", RenderHelpers.Cyan);
                var vpErr = new PlotViewport(new SKRect(RightSidePanel.Left + 24, RightSidePanel.Top + 44, RightSidePanel.Right - 18, RightSidePanel.Top + 206), 0, 7, 0, Math.Max(4.0, gHistSnap[0].Y + 0.5));
                VisualizerPrimitives.DrawPlotAxes(canvas, vpErr, "Iter", "f(gBest)", drawZeroLines: false);
                VisualizerPrimitives.DrawCurve(canvas, vpErr, gHistSnap, RenderHelpers.Emerald, 2.4f);

                var rows = new List<(string Label, string Value, SKColor? Color)>
                {
                    ("gBest Pos", $"({Fmt(gSnap.X)}, {Fmt(gSnap.Y)})", RenderHelpers.Emerald),
                    ("gBest Cost", Fmt(gCost, 3), RenderHelpers.Emerald),
                    ("Inertia w", Fmt(w), RenderHelpers.Amber)
                };
                for (int i = 0; i < 4; i++)
                    rows.Add(($"Particle P{i}", $"({Fmt(posSnap[i].X)}, {Fmt(posSnap[i].Y)})", RenderHelpers.Cyan));
                VisualizerPrimitives.DrawKeyValueLines(canvas, RightSidePanel, RightSidePanel.Top + 236f, rows, 21f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Particles x_i"),
                    (RenderHelpers.Amber, "Velocity v_i"),
                    (RenderHelpers.Emerald, "Global Best gBest"),
                    (VisualizerPrimitives.Slate, "Cost Contours")
                ]);
            }));

            for (int i = 0; i < pos.Length; i++)
            {
                double r1 = 0.4 + 0.5 * rng.NextDouble();
                double r2 = 0.5 + 0.5 * rng.NextDouble();
                double nvx = w * vel[i].X + c1 * r1 * (pBest[i].X - pos[i].X) + c2 * r2 * (gBest.X - pos[i].X);
                double nvy = w * vel[i].Y + c1 * r1 * (pBest[i].Y - pos[i].Y) + c2 * r2 * (gBest.Y - pos[i].Y);
                vel[i] = (Math.Clamp(nvx, -1.6, 1.6), Math.Clamp(nvy, -1.6, 1.6));
                pos[i] = (pos[i].X + vel[i].X, pos[i].Y + vel[i].Y);

                if (Cost(pos[i].X, pos[i].Y) < Cost(pBest[i].X, pBest[i].Y))
                    pBest[i] = pos[i];
                if (Cost(pBest[i].X, pBest[i].Y) < Cost(gBest.X, gBest.Y))
                    gBest = pBest[i];
            }
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 8. Ant Colony Optimization: Pheromone trail updates on 5-city TSP graph
    private static void GenerateAntColonyOptimization(string outputPath)
    {
        var cityCoords = new (float X, float Y, string Name)[]
        {
            (130, 260, "A"), (250, 145, "B"), (430, 155, "C"), (475, 325, "D"), (245, 375, "E")
        };

        var edges = new (int U, int V, int Dist)[]
        {
            (0, 1, 4), (1, 2, 5), (2, 3, 4), (3, 4, 5), (4, 0, 4),
            (0, 2, 9), (1, 3, 8), (1, 4, 7), (2, 4, 9), (0, 3, 10)
        };

        double[] tau = Enumerable.Repeat(1.0, edges.Length).ToArray();
        int[][] tours =
        [
            [0, 2, 1, 3, 4, 0], // length 9+5+8+5+4 = 31
            [0, 1, 3, 2, 4, 0], // length 4+8+4+9+4 = 29
            [0, 1, 2, 4, 3, 0], // length 4+5+9+5+10 = 33
            [0, 1, 2, 3, 4, 0], // optimal 4+5+4+5+4 = 22
            [0, 1, 2, 3, 4, 0],
            [0, 1, 2, 3, 4, 0],
            [0, 1, 2, 3, 4, 0]
        ];

        int EdgeIdx(int a, int b)
        {
            for (int i = 0; i < edges.Length; i++)
                if ((edges[i].U == a && edges[i].V == b) || (edges[i].U == b && edges[i].V == a))
                    return i;
            return -1;
        }

        int TourLen(int[] tour)
        {
            int sum = 0;
            for (int i = 0; i + 1 < tour.Length; i++)
                sum += edges[EdgeIdx(tour[i], tour[i + 1])].Dist;
            return sum;
        }

        int bestLen = int.MaxValue;
        int[] bestTour = tours[0];
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();

        for (int iter = 0; iter < tours.Length; iter++)
        {
            int[] antTour = tours[iter];
            int len = TourLen(antTour);
            if (len < bestLen)
            {
                bestLen = len;
                bestTour = antTour;
            }

            // Evaporate and deposit pheromone
            for (int e = 0; e < tau.Length; e++)
                tau[e] *= 0.72;
            double deposit = 32.0 / len;
            var activeEdges = new HashSet<int>();
            for (int k = 0; k + 1 < antTour.Length; k++)
            {
                int ei = EdgeIdx(antTour[k], antTour[k + 1]);
                tau[ei] += deposit;
                activeEdges.Add(ei);
            }

            var tauSnap = tau.ToArray();
            var tourSnap = antTour.ToArray();
            var bestSnap = bestTour.ToArray();
            int snapBestLen = bestLen;
            bool isFinal = iter == tours.Length - 1;
            int stepIdx = iter;
            string tourText = string.Join("->", tourSnap.Select(i => cityCoords[i].Name));

            steps.Add((isFinal ? 2500 : 1050, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Ant Colony Optimization", stepIdx, tours.Length,
                    $"Colony Iteration {stepIdx + 1}",
                    $"Ant Tour: {tourText} (L={len}) | Evaporate rho=0.28, Deposit +{Fmt(deposit)}");
                RenderHelpers.DrawRoundedPanel(canvas, LeftMainPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, RightSidePanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, LeftMainPanel, "Pheromone Trails tau(i,j)", $"Best L*={snapBestLen}", RenderHelpers.Emerald);

                var gNodes = cityCoords.Select((c, idx) =>
                    new GraphNode(c.Name, c.X, c.Y, c.Name, null, idx == 0 ? NodeVisState.Active : NodeVisState.Visited)).ToList();
                var gEdges = new List<GraphEdge>(edges.Length);
                for (int e = 0; e < edges.Length; e++)
                {
                    var state = activeEdges.Contains(e)
                        ? (isFinal ? EdgeVisState.Path : EdgeVisState.Active)
                        : (tauSnap[e] >= 1.5 ? EdgeVisState.Relaxed : EdgeVisState.Default);
                    gEdges.Add(new GraphEdge(edges[e].U, edges[e].V, $"d{edges[e].Dist}|t{Fmt(tauSnap[e], 1)}", state, Directed: false));
                }
                VisualizerPrimitives.DrawGraph(canvas, LeftMainPanel, gNodes, gEdges, 21f);

                VisualizerPrimitives.DrawPanelTitle(canvas, RightSidePanel, "Trail Reinforcement", $"Best: {string.Join("-", bestSnap.Select(i => cityCoords[i].Name))}", RenderHelpers.Cyan);
                var rows = new List<(string Label, string Value, SKColor? Color)>
                {
                    ("Current Tour", tourText, RenderHelpers.Cyan),
                    ("Tour Length", len.ToString(), len == snapBestLen ? RenderHelpers.Emerald : RenderHelpers.Amber),
                    ("Best Length", snapBestLen.ToString(), RenderHelpers.Emerald),
                    ("Evaporation", "rho = 0.28", RenderHelpers.TextMuted)
                };
                for (int e = 0; e < 5; e++)
                {
                    string lbl = $"Edge {cityCoords[edges[e].U].Name}-{cityCoords[edges[e].V].Name}";
                    rows.Add((lbl, $"tau={Fmt(tauSnap[e])} (d={edges[e].Dist})", tauSnap[e] > 2.0 ? RenderHelpers.Emerald : RenderHelpers.TextPrimary));
                }
                VisualizerPrimitives.DrawKeyValueLines(canvas, RightSidePanel, RightSidePanel.Top + 56f, rows, 26f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Current Ant Tour"),
                    (RenderHelpers.Amber, "Warm Pheromone"),
                    (RenderHelpers.Emerald, "Optimal Tour L*=22"),
                    (VisualizerPrimitives.Slate, "Low Pheromone")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 9. Bees Algorithm: Scout exploration, elite/selected patch recruitment, neighborhood shrinking
    private static void GenerateBeesAlgorithm(string outputPath)
    {
        static double Nectar(double x, double y) =>
            3.2 * Math.Exp(-((x - 1.6) * (x - 1.6) + (y - 1.2) * (y - 1.2)) / 1.4) +
            2.1 * Math.Exp(-((x + 1.8) * (x + 1.8) + (y + 1.0) * (y + 1.0)) / 1.8);

        var scouts = new (double X, double Y)[]
        {
            (-1.9, -0.8), (1.1, 0.7), (2.2, 1.8), (-2.6, 2.1), (0.1, -2.1), (2.9, -1.5), (-0.8, 1.9), (0.7, -0.4)
        };

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        double ngh = 0.85;
        var rng = new Random(53);

        for (int cycle = 0; cycle < 7; cycle++)
        {
            var ranked = scouts.OrderByDescending(s => Nectar(s.X, s.Y)).ToArray();
            var elite = ranked[..2];
            var selected = ranked[2..4];

            var recruits = new List<(double X, double Y, bool IsElite)>();
            for (int e = 0; e < elite.Length; e++)
            {
                for (int r = 0; r < 5; r++)
                {
                    double fx = elite[e].X + (rng.NextDouble() * 2 - 1) * ngh;
                    double fy = elite[e].Y + (rng.NextDouble() * 2 - 1) * ngh;
                    recruits.Add((fx, fy, true));
                }
            }
            for (int s = 0; s < selected.Length; s++)
            {
                for (int r = 0; r < 2; r++)
                {
                    double fx = selected[s].X + (rng.NextDouble() * 2 - 1) * ngh;
                    double fy = selected[s].Y + (rng.NextDouble() * 2 - 1) * ngh;
                    recruits.Add((fx, fy, false));
                }
            }

            var eliteSnap = elite.ToArray();
            var selSnap = selected.ToArray();
            var recSnap = recruits.ToList();
            var restSnap = ranked[4..].ToArray();
            double nghSnap = ngh;
            double bestVal = Nectar(eliteSnap[0].X, eliteSnap[0].Y);
            bool isFinal = cycle == 6;
            int stepIdx = cycle;

            steps.Add((isFinal ? 2500 : 1050, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Bees Algorithm", stepIdx, 7, $"Foraging Cycle {stepIdx + 1}",
                    $"Elite(ne=2): 5 foragers | Best(nb-ne=2): 2 foragers | Patch radius ngh={Fmt(nghSnap)}");
                RenderHelpers.DrawRoundedPanel(canvas, LeftMainPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, RightSidePanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, LeftMainPanel, "Flower Patches & Forager Recruitment", $"Max f={Fmt(bestVal)}", RenderHelpers.Emerald);
                var vp = new PlotViewport(new SKRect(LeftMainPanel.Left + 26, LeftMainPanel.Top + 44, LeftMainPanel.Right - 20, LeftMainPanel.Bottom - 26), -3.4, 3.4, -2.8, 2.8);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "x1", "x2");
                VisualizerPrimitives.DrawContourRings(canvas, vp, 1.6, 1.2, 0.7, 0.7, [0.5, 1.1, 1.8], VisualizerPrimitives.Slate);
                VisualizerPrimitives.DrawContourRings(canvas, vp, -1.8, -1.0, 0.8, 0.8, [0.6, 1.3], VisualizerPrimitives.Slate);

                // Draw patch radii around elite & selected sites
                float pxPerX = Math.Abs(vp.MapX(1.0) - vp.MapX(0.0));
                using var eliteRing = new SKPaint { Color = RenderHelpers.Emerald.WithAlpha(160), Style = SKPaintStyle.Stroke, StrokeWidth = 1.8f, IsAntialias = true };
                using var selRing = new SKPaint { Color = RenderHelpers.Amber.WithAlpha(140), Style = SKPaintStyle.Stroke, StrokeWidth = 1.4f, IsAntialias = true };
                foreach (var e in eliteSnap)
                    canvas.DrawCircle(vp.MapX(e.X), vp.MapY(e.Y), (float)(nghSnap * pxPerX), eliteRing);
                foreach (var s in selSnap)
                    canvas.DrawCircle(vp.MapX(s.X), vp.MapY(s.Y), (float)(nghSnap * pxPerX), selRing);

                var pts = new List<(double X, double Y, SKColor Color, float Radius, string? Label)>();
                foreach (var r in restSnap)
                    pts.Add((r.X, r.Y, VisualizerPrimitives.Slate, 4.2f, null));
                foreach (var rec in recSnap)
                    pts.Add((rec.X, rec.Y, rec.IsElite ? RenderHelpers.Cyan : RenderHelpers.Amber, 3.5f, null));
                foreach (var s in selSnap)
                    pts.Add((s.X, s.Y, RenderHelpers.Amber, 5.8f, "Sel"));
                for (int e = 0; e < eliteSnap.Length; e++)
                    pts.Add((eliteSnap[e].X, eliteSnap[e].Y, RenderHelpers.Emerald, 7.0f, e == 0 ? "Elite*" : "Elite"));
                VisualizerPrimitives.DrawScatterPoints(canvas, vp, pts);

                VisualizerPrimitives.DrawPanelTitle(canvas, RightSidePanel, "Site Ranking & Shrink", $"ngh = {Fmt(nghSnap)}", RenderHelpers.Amber);
                VisualizerPrimitives.DrawKeyValueLines(canvas, RightSidePanel, RightSidePanel.Top + 56f,
                [
                    ("Elite #1", $"({Fmt(eliteSnap[0].X)}, {Fmt(eliteSnap[0].Y)}) f={Fmt(Nectar(eliteSnap[0].X, eliteSnap[0].Y))}", RenderHelpers.Emerald),
                    ("Elite #2", $"({Fmt(eliteSnap[1].X)}, {Fmt(eliteSnap[1].Y)}) f={Fmt(Nectar(eliteSnap[1].X, eliteSnap[1].Y))}", RenderHelpers.Emerald),
                    ("Selected #3", $"({Fmt(selSnap[0].X)}, {Fmt(selSnap[0].Y)}) f={Fmt(Nectar(selSnap[0].X, selSnap[0].Y))}", RenderHelpers.Amber),
                    ("Selected #4", $"({Fmt(selSnap[1].X)}, {Fmt(selSnap[1].Y)}) f={Fmt(Nectar(selSnap[1].X, selSnap[1].Y))}", RenderHelpers.Amber),
                    ("Patch Radius", $"ngh = {Fmt(nghSnap)} (x0.76)", RenderHelpers.Cyan),
                    ("Global Scouts", "4 random restarts", RenderHelpers.TextMuted),
                    ("Evals / Cycle", "2*5 + 2*2 + 4 = 18", RenderHelpers.TextPrimary)
                ], 30f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Emerald, "Elite Patches (ne=2)"),
                    (RenderHelpers.Amber, "Selected Patches"),
                    (RenderHelpers.Cyan, "Recruited Foragers"),
                    (VisualizerPrimitives.Slate, "Random Scouts")
                ]);
            }));

            // Update elite & selected sites to best local recruit, re-randomize non-selected scouts, shrink ngh
            for (int e = 0; e < 2; e++)
            {
                var bestRec = recruits.Where(r => r.IsElite && Math.Abs(r.X - elite[e].X) <= ngh * 1.1 && Math.Abs(r.Y - elite[e].Y) <= ngh * 1.1)
                    .Append((elite[e].X, elite[e].Y, true))
                    .OrderByDescending(r => Nectar(r.X, r.Y)).First();
                ranked[e] = (bestRec.X, bestRec.Y);
            }
            for (int s = 0; s < 2; s++)
            {
                var bestRec = recruits.Where(r => !r.IsElite && Math.Abs(r.X - selected[s].X) <= ngh * 1.1 && Math.Abs(r.Y - selected[s].Y) <= ngh * 1.1)
                    .Append((selected[s].X, selected[s].Y, false))
                    .OrderByDescending(r => Nectar(r.X, r.Y)).First();
                ranked[2 + s] = (bestRec.X, bestRec.Y);
            }
            for (int r = 4; r < ranked.Length; r++)
                ranked[r] = (rng.NextDouble() * 6.0 - 3.0, rng.NextDouble() * 5.0 - 2.5);

            scouts = ranked;
            ngh *= 0.76;
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 10. Swarm Intelligence: Decentralized Boids (Separation, Alignment, Cohesion) converging to target
    private static void GenerateSwarmIntelligence(string outputPath)
    {
        var agents = new (double X, double Y, double Vx, double Vy)[]
        {
            (-2.7, 2.0, 0.2, -0.4), (-2.1, -2.1, 0.5, 0.2), (-0.8, 2.4, -0.3, -0.3), (-0.2, -2.4, 0.4, 0.4),
            (0.9, 2.2, 0.1, -0.5), (1.7, -2.0, -0.2, 0.5), (-2.9, 0.1, 0.5, 0.1), (-1.4, 0.8, 0.3, -0.2),
            (0.4, 0.6, 0.3, 0.2), (1.8, 1.5, -0.3, -0.3), (-1.1, -1.0, 0.4, 0.3), (2.4, -0.5, -0.4, 0.2)
        };

        const double goalX = 1.9;
        const double goalY = 0.5;
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();

        for (int t = 0; t < 8; t++)
        {
            var snap = agents.ToArray();
            double cx = snap.Average(a => a.X);
            double cy = snap.Average(a => a.Y);
            double avgVx = snap.Average(a => a.Vx);
            double avgVy = snap.Average(a => a.Vy);
            double normSum = snap.Sum(a => Math.Sqrt(a.Vx * a.Vx + a.Vy * a.Vy));
            double alignmentOrder = normSum > 1e-6 ? Math.Sqrt(avgVx * avgVx + avgVy * avgVy) * snap.Length / normSum : 0;
            double spread = Math.Sqrt(snap.Average(a => (a.X - cx) * (a.X - cx) + (a.Y - cy) * (a.Y - cy)));
            bool isFinal = t == 7;
            int stepIdx = t;

            steps.Add((isFinal ? 2500 : 950, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Swarm Intelligence", stepIdx, 8, $"Decentralized Step t = {stepIdx}",
                    $"Local rules: Separation + Alignment + Cohesion -> Order={Fmt(alignmentOrder)}, Spread={Fmt(spread)}");
                RenderHelpers.DrawRoundedPanel(canvas, LeftMainPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, RightSidePanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, LeftMainPanel, "Emergent Collective Flocking", $"Order={Fmt(alignmentOrder)}", RenderHelpers.Emerald);
                var vp = new PlotViewport(new SKRect(LeftMainPanel.Left + 26, LeftMainPanel.Top + 44, LeftMainPanel.Right - 20, LeftMainPanel.Bottom - 26), -3.5, 3.5, -2.8, 2.8);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "x", "y");

                // Draw neighborhood circle on agent 0
                float rPx = Math.Abs(vp.MapX(1.3) - vp.MapX(0.0));
                using var nbrPaint = new SKPaint { Color = RenderHelpers.Cyan.WithAlpha(80), Style = SKPaintStyle.Stroke, StrokeWidth = 1.4f, IsAntialias = true };
                canvas.DrawCircle(vp.MapX(snap[0].X), vp.MapY(snap[0].Y), rPx, nbrPaint);

                var pts = new List<(double X, double Y, SKColor Color, float Radius, string? Label)>
                {
                    (goalX, goalY, RenderHelpers.Emerald, 7.0f, "Attractor"),
                    (cx, cy, VisualizerPrimitives.Violet, 6.0f, "Centroid")
                };

                for (int i = 0; i < snap.Length; i++)
                {
                    var a = snap[i];
                    DrawArrowScreen(canvas, vp.MapX(a.X), vp.MapY(a.Y), vp.MapX(a.X + a.Vx * 0.75), vp.MapY(a.Y + a.Vy * 0.75), RenderHelpers.Amber, 1.8f);
                    pts.Add((a.X, a.Y, i == 0 ? RenderHelpers.Cyan : RenderHelpers.TextPrimary, i == 0 ? 5.8f : 4.5f, i == 0 ? "A0" : null));
                }
                VisualizerPrimitives.DrawScatterPoints(canvas, vp, pts);

                VisualizerPrimitives.DrawPanelTitle(canvas, RightSidePanel, "Local Rules -> Global Order", "No Central Ctrl", RenderHelpers.Cyan);
                VisualizerPrimitives.DrawKeyValueLines(canvas, RightSidePanel, RightSidePanel.Top + 56f,
                [
                    ("Rule 1: Separation", "Repel if dist < 0.55", RenderHelpers.Rose),
                    ("Rule 2: Alignment", "Match neighbor vel", RenderHelpers.Amber),
                    ("Rule 3: Cohesion", "Steer to local mean", RenderHelpers.Cyan),
                    ("Centroid", $"({Fmt(cx)}, {Fmt(cy)})", VisualizerPrimitives.Violet),
                    ("Order Metric", Fmt(alignmentOrder, 3), RenderHelpers.Emerald),
                    ("Swarm Spread", Fmt(spread, 3), RenderHelpers.TextPrimary),
                    ("Agents N", snap.Length.ToString(), RenderHelpers.TextMuted)
                ], 30f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Agent + Neighbor Radius"),
                    (RenderHelpers.Amber, "Heading Velocity"),
                    (VisualizerPrimitives.Violet, "Swarm Centroid"),
                    (RenderHelpers.Emerald, "Target Attractor")
                ]);
            }));

            // Step boids
            var next = new (double X, double Y, double Vx, double Vy)[agents.Length];
            for (int i = 0; i < agents.Length; i++)
            {
                double sx = 0, sy = 0, ax = 0, ay = 0, cxN = 0, cyN = 0;
                int cnt = 0;
                for (int j = 0; j < agents.Length; j++)
                {
                    if (i == j) continue;
                    double dx = agents[j].X - agents[i].X;
                    double dy = agents[j].Y - agents[i].Y;
                    double d = Math.Sqrt(dx * dx + dy * dy);
                    if (d < 1.6)
                    {
                        cnt++;
                        ax += agents[j].Vx;
                        ay += agents[j].Vy;
                        cxN += agents[j].X;
                        cyN += agents[j].Y;
                        if (d < 0.55 && d > 1e-4)
                        {
                            sx -= dx / d;
                            sy -= dy / d;
                        }
                    }
                }
                double nvx = agents[i].Vx * 0.65 + sx * 0.16 + 0.18 * (goalX - agents[i].X);
                double nvy = agents[i].Vy * 0.65 + sy * 0.16 + 0.18 * (goalY - agents[i].Y);
                if (cnt > 0)
                {
                    nvx += 0.22 * (ax / cnt) + 0.18 * (cxN / cnt - agents[i].X);
                    nvy += 0.22 * (ay / cnt) + 0.18 * (cyN / cnt - agents[i].Y);
                }
                double speed = Math.Sqrt(nvx * nvx + nvy * nvy);
                if (speed > 0.75) { nvx = nvx / speed * 0.75; nvy = nvy / speed * 0.75; }
                next[i] = (agents[i].X + nvx, agents[i].Y + nvy, nvx, nvy);
            }
            agents = next;
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 11. Metaheuristic: Diversification (Exploration) vs Intensification (Exploitation) schedule
    private static void GenerateMetaheuristic(string outputPath)
    {
        static double Rugged(double x) =>
            2.4 - 1.3 * Math.Exp(-Math.Pow(x - 6.8, 2) / 0.55)
                - 0.75 * Math.Exp(-Math.Pow(x - 2.3, 2) / 0.65)
                + 0.22 * Math.Sin(3.2 * x);

        var curve = SampleFunction(Rugged, 0.0, 10.0, 160);
        var phases = new (string Mode, double Radius, double[] Probes, double BestX, string Detail)[]
        {
            ("Diversify (Global)", 3.5, [1.2, 4.7, 8.6], 1.2, "Wide jumps probe multiple basins across [0, 10]"),
            ("Diversify (Basin Probe)", 2.8, [2.1, 5.4, 7.3], 7.3, "Detect promising deep valley near x=6.8"),
            ("Balance (Transition)", 1.6, [5.9, 6.4, 7.5], 6.4, "Shrink perturbation radius toward elite basin"),
            ("Intensify (Local)", 0.9, [6.35, 6.65, 7.15], 6.65, "Focus search around x=6.8 inside deep minimum"),
            ("Intensify (Refine)", 0.4, [6.68, 6.81, 6.95], 6.81, "Fine-grained neighborhood refinement"),
            ("Converged Optimum", 0.15, [6.76, 6.80, 6.84], 6.80, "Metaheuristic reaches global minimum f*=0.89")
        };

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int i = 0; i < phases.Length; i++)
        {
            var ph = phases[i];
            double bestF = Rugged(ph.BestX);
            double explPct = Math.Clamp(ph.Radius / 3.5 * 100.0, 5.0, 100.0);
            double intPct = 100.0 - explPct;
            bool isFinal = i == phases.Length - 1;
            int stepIdx = i;

            steps.Add((isFinal ? 2500 : 1100, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Metaheuristic", stepIdx, phases.Length, ph.Mode, ph.Detail);
                RenderHelpers.DrawRoundedPanel(canvas, LeftMainPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, RightSidePanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, LeftMainPanel, "Search Budget: Exploration -> Exploitation", $"Best f*={Fmt(bestF)}", RenderHelpers.Emerald);
                var vp = new PlotViewport(new SKRect(LeftMainPanel.Left + 26, LeftMainPanel.Top + 44, LeftMainPanel.Right - 20, LeftMainPanel.Bottom - 26), 0.0, 10.0, 0.5, 3.0);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "Domain x", "Objective f(x)", drawZeroLines: false);
                VisualizerPrimitives.DrawCurve(canvas, vp, curve, RenderHelpers.Cyan, 2.4f);

                // Shaded search window around bestX
                float wx1 = vp.MapX(Math.Max(0, ph.BestX - ph.Radius));
                float wx2 = vp.MapX(Math.Min(10, ph.BestX + ph.Radius));
                using var winPaint = new SKPaint { Color = RenderHelpers.Amber.WithAlpha(35), IsAntialias = true };
                canvas.DrawRect(wx1, vp.Bounds.Top, wx2 - wx1, vp.Bounds.Height, winPaint);

                var pts = ph.Probes.Select((p, idx) => (p, Rugged(p), RenderHelpers.Amber, 5.5f, (string?)$"S{idx + 1}")).ToList();
                pts.Add((ph.BestX, bestF, RenderHelpers.Emerald, 7.5f, "Best"));
                VisualizerPrimitives.DrawScatterPoints(canvas, vp, pts);

                VisualizerPrimitives.DrawPanelTitle(canvas, RightSidePanel, "Strategy Balance", ph.Mode, RenderHelpers.Amber);
                VisualizerPrimitives.DrawBarArray(canvas, new SKRect(RightSidePanel.Left + 14, RightSidePanel.Top + 42, RightSidePanel.Right - 14, RightSidePanel.Top + 215),
                    [(int)Math.Round(explPct), (int)Math.Round(intPct)], 100,
                    [BarCellState.Active, BarCellState.Sorted],
                    ["Explore%", "Exploit%"]);

                VisualizerPrimitives.DrawKeyValueLines(canvas, RightSidePanel, RightSidePanel.Top + 236f,
                [
                    ("Phase", ph.Mode, RenderHelpers.Cyan),
                    ("Search Radius", Fmt(ph.Radius), RenderHelpers.Amber),
                    ("Best x*", Fmt(ph.BestX), RenderHelpers.Emerald),
                    ("Best Cost f*", Fmt(bestF, 3), RenderHelpers.Emerald),
                    ("NFL Principle", "Match operator to landscape", RenderHelpers.TextMuted)
                ], 23f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Amber, "Diversify Probes / Window"),
                    (RenderHelpers.Emerald, "Intensify Best x*"),
                    (RenderHelpers.Cyan, "Rugged Landscape")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 12. Heuristic: Informed A* (g + h) vs Uninformed BFS/UCS on a 5x5 obstacle grid
    private static void GenerateHeuristic(string outputPath)
    {
        const int rows = 5;
        const int cols = 5;
        var walls = new HashSet<(int R, int C)> { (1, 1), (2, 1), (3, 1), (1, 3), (2, 3) };
        var start = (R: 2, C: 0);
        var goal = (R: 2, C: 4);

        static int Manhattan((int R, int C) a, (int R, int C) b) => Math.Abs(a.R - b.R) + Math.Abs(a.C - b.C);

        // Run real BFS and A* step logs
        var dirs = new (int Dr, int Dc)[] { (-1, 0), (0, 1), (1, 0), (0, -1) };

        var bfsVisited = new List<(int R, int C)>();
        var bfsSeen = new HashSet<(int R, int C)> { start };
        var bfsQ = new Queue<(int R, int C)>();
        bfsQ.Enqueue(start);
        while (bfsQ.Count > 0)
        {
            var cur = bfsQ.Dequeue();
            bfsVisited.Add(cur);
            if (cur == goal) break;
            foreach (var (dr, dc) in dirs)
            {
                var nxt = (R: cur.R + dr, C: cur.C + dc);
                if (nxt.R >= 0 && nxt.R < rows && nxt.C >= 0 && nxt.C < cols && !walls.Contains(nxt) && bfsSeen.Add(nxt))
                    bfsQ.Enqueue(nxt);
            }
        }

        var astarVisited = new List<(int R, int C)>();
        var astarParent = new Dictionary<(int R, int C), (int R, int C)>();
        var gScore = new Dictionary<(int R, int C), int> { [start] = 0 };
        var pq = new PriorityQueue<(int R, int C), int>();
        pq.Enqueue(start, Manhattan(start, goal));
        var astarClosed = new HashSet<(int R, int C)>();
        while (pq.Count > 0)
        {
            var cur = pq.Dequeue();
            if (!astarClosed.Add(cur)) continue;
            astarVisited.Add(cur);
            if (cur == goal) break;
            foreach (var (dr, dc) in dirs)
            {
                var nxt = (R: cur.R + dr, C: cur.C + dc);
                if (nxt.R < 0 || nxt.R >= rows || nxt.C < 0 || nxt.C >= cols || walls.Contains(nxt)) continue;
                int tg = gScore[cur] + 1;
                if (!gScore.TryGetValue(nxt, out int oldG) || tg < oldG)
                {
                    gScore[nxt] = tg;
                    astarParent[nxt] = cur;
                    pq.Enqueue(nxt, tg + Manhattan(nxt, goal));
                }
            }
        }

        var astarPath = new HashSet<(int R, int C)>();
        var pCur = goal;
        while (astarParent.TryGetValue(pCur, out var prev))
        {
            astarPath.Add(pCur);
            pCur = prev;
        }
        astarPath.Add(start);

        int totalFrames = 8;
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();

        for (int f = 0; f < totalFrames; f++)
        {
            int bfsCount = Math.Min(bfsVisited.Count, (int)Math.Ceiling((f + 1) / (double)totalFrames * bfsVisited.Count));
            int astarCount = Math.Min(astarVisited.Count, (int)Math.Ceiling((f + 1) / (double)totalFrames * astarVisited.Count));
            bool isFinal = f == totalFrames - 1;
            int stepIdx = f;

            var bfsSet = bfsVisited.Take(bfsCount).ToHashSet();
            var astarSet = astarVisited.Take(astarCount).ToHashSet();
            var astarCur = astarVisited[astarCount - 1];

            steps.Add((isFinal ? 2500 : 1000, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Heuristic Search (A* vs Blind)", stepIdx, totalFrames,
                    $"Expansion Step {stepIdx + 1}",
                    $"Admissible h(n)=|dr|+|dc| | Blind explored={bfsCount} vs Heuristic A* explored={astarCount}");

                var leftBox = new SKRect(24, 86, 442, 450);
                var rightBox = new SKRect(458, 86, 876, 450);
                RenderHelpers.DrawRoundedPanel(canvas, leftBox, 10);
                RenderHelpers.DrawRoundedPanel(canvas, rightBox, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftBox, "Uninformed BFS (h = 0)", $"Explored: {bfsCount}", RenderHelpers.Amber);
                VisualizerPrimitives.DrawPanelTitle(canvas, rightBox, "Informed A* (f = g + h)", $"Explored: {astarCount}", RenderHelpers.Emerald);

                void DrawSearchGrid(SKRect panel, HashSet<(int R, int C)> explored, bool showHeuristic, bool showFinalPath)
                {
                    var colors = new SKColor[rows, cols];
                    var labels = new string?[rows, cols];
                    for (int r = 0; r < rows; r++)
                    {
                        for (int c = 0; c < cols; c++)
                        {
                            var cell = (r, c);
                            if (walls.Contains(cell))
                            {
                                colors[r, c] = DarkSurface;
                                labels[r, c] = "#";
                            }
                            else if (cell == start)
                            {
                                colors[r, c] = RenderHelpers.Cyan;
                                labels[r, c] = "S";
                            }
                            else if (cell == goal)
                            {
                                colors[r, c] = RenderHelpers.Emerald;
                                labels[r, c] = "G";
                            }
                            else if (showFinalPath && astarPath.Contains(cell))
                            {
                                colors[r, c] = RenderHelpers.Emerald;
                                labels[r, c] = showHeuristic ? $"h={Manhattan(cell, goal)}" : "*";
                            }
                            else if (showHeuristic && cell == astarCur && !isFinal)
                            {
                                colors[r, c] = RenderHelpers.Cyan;
                                labels[r, c] = $"h={Manhattan(cell, goal)}";
                            }
                            else if (explored.Contains(cell))
                            {
                                colors[r, c] = showHeuristic ? SKColor.Parse("#065F46") : SKColor.Parse("#78350F");
                                labels[r, c] = showHeuristic ? $"h={Manhattan(cell, goal)}" : "v";
                            }
                            else
                            {
                                colors[r, c] = RenderHelpers.NodeDefault;
                                labels[r, c] = showHeuristic ? $"h={Manhattan(cell, goal)}" : "";
                            }
                        }
                    }

                    var gridRect = new SKRect(panel.Left + 26, panel.Top + 48, panel.Right - 26, panel.Bottom - 44);
                    VisualizerPrimitives.DrawPixelGrid(canvas, gridRect, rows, cols, colors, labels);

                    using var font = new SKFont(regular, 12f);
                    using var txtP = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };
                    string footer = showHeuristic
                        ? $"Admissible h(n) <= h*(n) saves {Math.Max(0, bfsCount - astarCount)} expansions"
                        : "Expands uniformly in all directions";
                    canvas.DrawText(footer, panel.MidX, panel.Bottom - 16f, SKTextAlign.Center, font, txtP);
                }

                DrawSearchGrid(leftBox, bfsSet, showHeuristic: false, showFinalPath: false);
                DrawSearchGrid(rightBox, astarSet, showHeuristic: true, showFinalPath: isFinal);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Start / Active"),
                    (SKColor.Parse("#78350F"), "Blind Explored"),
                    (SKColor.Parse("#065F46"), "Heuristic Explored"),
                    (RenderHelpers.Emerald, "Goal / Optimal Path")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 13. Quantum Annealing: Transverse-field tunneling through tall narrow barrier vs classical trapping
    private static void GenerateQuantumAnnealing(string outputPath)
    {
        static double Potential(double x)
        {
            double baseWell = 0.25 * Math.Pow(x * x - 2.25, 2) - 0.22 * x; // local min at x=-1.5 (~0.33), global min at x=+1.5 (~-0.33)
            double barrier = 2.6 * Math.Exp(-Math.Pow(x / 0.22, 2)); // tall, narrow spike at x=0
            return baseWell + barrier + 0.5;
        }

        var vCurve = SampleFunction(Potential, -2.5, 2.5, 160);
        var framesData = new (string Phase, double A, double B, double LeftMass, double RightMass, double ClassicalX, string Note)[]
        {
            ("t=0.0: Equal Superposition", 1.00, 0.05, 0.50, 0.50, -1.50, "A(0)>>B(0): Transverse field H_D spreads |psi|^2 across both wells"),
            ("t=0.2: Ramp H_P", 0.82, 0.22, 0.58, 0.42, -1.50, "Classical state trapped at x=-1.5; quantum state retains width"),
            ("t=0.4: Barrier Tunneling", 0.60, 0.45, 0.44, 0.56, -1.48, "Wavefunction tunnels through narrow barrier (w << dV) into deeper well"),
            ("t=0.6: Probability Shift", 0.38, 0.70, 0.24, 0.76, -1.50, "Adiabatic evolution concentrates amplitude in global ground state"),
            ("t=0.8: Freeze-Out", 0.16, 0.90, 0.08, 0.92, -1.50, "B(t) dominates; classical thermal hop exp(-dV/T) << 0.01"),
            ("t=1.0: Ground State Measured", 0.02, 1.00, 0.02, 0.98, -1.50, "Measurement collapses to global minimum x=+1.5 (E=0.17)")
        };

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int i = 0; i < framesData.Length; i++)
        {
            var fd = framesData[i];
            var psiCurve = SampleFunction(x =>
            {
                double left = fd.LeftMass * Math.Exp(-Math.Pow((x + 1.5) / (0.35 + 0.45 * fd.A), 2));
                double right = fd.RightMass * Math.Exp(-Math.Pow((x - 1.5) / (0.35 + 0.45 * fd.A), 2));
                double bridge = fd.A * 0.25 * Math.Exp(-Math.Pow(x / 0.55, 2));
                return 0.3 + 2.1 * (left + right + bridge);
            }, -2.5, 2.5, 160);

            bool isFinal = i == framesData.Length - 1;
            int stepIdx = i;

            steps.Add((isFinal ? 2500 : 1100, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Quantum Annealing", stepIdx, framesData.Length, fd.Phase, fd.Note);
                RenderHelpers.DrawRoundedPanel(canvas, LeftMainPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, RightSidePanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, LeftMainPanel, "Double-Well Potential V(x) & |psi(x)|^2", $"A={Fmt(fd.A)}, B={Fmt(fd.B)}", RenderHelpers.Cyan);
                var vp = new PlotViewport(new SKRect(LeftMainPanel.Left + 26, LeftMainPanel.Top + 44, LeftMainPanel.Right - 20, LeftMainPanel.Bottom - 26), -2.5, 2.5, 0.0, 4.6);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "Spin / State x", "Energy / Density");
                VisualizerPrimitives.DrawCurve(canvas, vp, vCurve, RenderHelpers.Amber, 2.5f);
                VisualizerPrimitives.DrawCurve(canvas, vp, psiCurve, RenderHelpers.Cyan, 2.6f);

                VisualizerPrimitives.DrawScatterPoints(canvas, vp,
                [
                    (fd.ClassicalX, Potential(fd.ClassicalX), RenderHelpers.Rose, 6.5f, "Classical (stuck)"),
                    (1.5, Potential(1.5), RenderHelpers.Emerald, 6.5f, "Ground State")
                ]);

                VisualizerPrimitives.DrawPanelTitle(canvas, RightSidePanel, "Adiabatic Schedule", "H(t) = A(t)Hd + B(t)Hp", VisualizerPrimitives.Violet);
                VisualizerPrimitives.DrawBarArray(canvas, new SKRect(RightSidePanel.Left + 14, RightSidePanel.Top + 42, RightSidePanel.Right - 14, RightSidePanel.Top + 215),
                    [(int)Math.Round(fd.A * 100), (int)Math.Round(fd.B * 100), (int)Math.Round(fd.RightMass * 100)], 100,
                    [BarCellState.Active, BarCellState.Pivot, BarCellState.Sorted],
                    ["A(t)%", "B(t)%", "P(glob)%"]);

                VisualizerPrimitives.DrawKeyValueLines(canvas, RightSidePanel, RightSidePanel.Top + 236f,
                [
                    ("Driver A(t)", Fmt(fd.A), RenderHelpers.Amber),
                    ("Problem B(t)", Fmt(fd.B), RenderHelpers.Cyan),
                    ("P(Local Well)", $"{Fmt(fd.LeftMass * 100, 0)}%", RenderHelpers.Rose),
                    ("P(Global Well)", $"{Fmt(fd.RightMass * 100, 0)}%", RenderHelpers.Emerald),
                    ("Tunnel Rate", "exp(-w*sqrt(dV)/Gamma)", VisualizerPrimitives.Violet)
                ], 23f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Amber, "Potential V(x) Barrier"),
                    (RenderHelpers.Cyan, "Quantum Density |psi|^2"),
                    (RenderHelpers.Rose, "Classical SA Stuck"),
                    (RenderHelpers.Emerald, "Global Minimum")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 14. Branch and Bound: 0/1 Knapsack W=7 fractional upper bound & subtree pruning
    private static void GenerateBranchAndBound(string outputPath)
    {
        // Items sorted by v/w: A(v=9,w=3), B(v=5,w=2), C(v=8,w=4), D(v=4,w=3); Cap W=7
        var treeCoords = new (float X, float Y, string Lbl, string Sub, int? Parent, string? Edge)[]
        {
            (295, 130, "Root", "UB=19.5", null, null),          // 0
            (175, 205, "+A", "w3 v9 UB19", 0, "take A"),        // 1
            (425, 205, "-A", "w0 v0 UB14", 0, "skip A"),        // 2 (pruned later when Best=17)
            (105, 285, "+B", "w5 v14 UB18", 1, "take B"),       // 3
            (245, 285, "-B", "w3 v9 UB17", 1, "skip B"),        // 4
            (60, 368, "+C", "w9 > W!", 3, "take C"),            // 5 (infeasible w=9 > 7)
            (165, 368, "-C+D", "w5 v14+3*", 3, "skip C"),       // 6 (or leaf v=14, wait +C infeasible, -C -> v=14, then +D w=8>7 -> v=14)
            (290, 368, "+C", "w7 v17*", 4, "take C")            // 7 (optimal feasible v=17, w=7!)
        };

        var frameStates = new (string Title, string Detail, NodeVisState[] States, string BestVal, string BoundRule)[]
        {
            ("Root Relaxation", "Compute fractional LP bound UB=19.5 (Best=0)", [NodeVisState.Active, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default], "0", "Branch on Item A (v=9, w=3)"),
            ("Branch on Item A", "+A: w=3,v=9,UB=19 vs -A: w=0,v=0,UB=14.3", [NodeVisState.Visited, NodeVisState.Active, NodeVisState.Queued, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default], "0", "Best-first expands +A (UB=19)"),
            ("Branch on Item B", "Under +A: +B has UB=18, -B has UB=17", [NodeVisState.Visited, NodeVisState.Visited, NodeVisState.Queued, NodeVisState.Active, NodeVisState.Queued, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default], "0", "Expand +A+B (UB=18)"),
            ("Infeasible +C Pruned", "+A+B+C needs w=9 > W=7 -> pruned infeasible", [NodeVisState.Visited, NodeVisState.Visited, NodeVisState.Queued, NodeVisState.Visited, NodeVisState.Queued, NodeVisState.Rejected, NodeVisState.Active, NodeVisState.Default], "14", "Feasible leaf -C gives Best=14"),
            ("Backtrack to -B", "Explore +A-B (UB=17 > Best=14)", [NodeVisState.Visited, NodeVisState.Visited, NodeVisState.Queued, NodeVisState.Visited, NodeVisState.Active, NodeVisState.Rejected, NodeVisState.Visited, NodeVisState.Default], "14", "Check +A-B+C"),
            ("New Incumbent Best=17", "+A-B+C uses w=3+4=7, value=9+8=17!", [NodeVisState.Visited, NodeVisState.Visited, NodeVisState.Queued, NodeVisState.Visited, NodeVisState.Path, NodeVisState.Rejected, NodeVisState.Visited, NodeVisState.Path], "17", "Best updated to 17"),
            ("Prune -A by Bound!", "-A has UB=14.3 <= Best=17 -> prune entire subtree!", [NodeVisState.Path, NodeVisState.Path, NodeVisState.Rejected, NodeVisState.Visited, NodeVisState.Path, NodeVisState.Rejected, NodeVisState.Visited, NodeVisState.Path], "17", "Optimal {A, C} proven!")
        };

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int i = 0; i < frameStates.Length; i++)
        {
            var fs = frameStates[i];
            bool isFinal = i == frameStates.Length - 1;
            int stepIdx = i;

            steps.Add((isFinal ? 2500 : 1100, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Branch and Bound", stepIdx, frameStates.Length, fs.Title, fs.Detail);
                RenderHelpers.DrawRoundedPanel(canvas, LeftMainPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, RightSidePanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, LeftMainPanel, "0/1 Knapsack B&B Tree (Cap W=7)", $"Incumbent={fs.BestVal}", RenderHelpers.Emerald);

                var visMap = new Dictionary<int, int>();
                var nodes = new List<TreeNodeVis>(treeCoords.Length);
                for (int n = 0; n < treeCoords.Length; n++)
                {
                    if (fs.States[n] == NodeVisState.Default && n > 0) continue;
                    var tc = treeCoords[n];
                    int? pIdx = tc.Parent.HasValue && visMap.TryGetValue(tc.Parent.Value, out int pi) ? pi : null;
                    visMap[n] = nodes.Count;
                    nodes.Add(new TreeNodeVis(tc.X, tc.Y, tc.Lbl, tc.Sub, fs.States[n], pIdx, tc.Edge));
                }
                VisualizerPrimitives.DrawTree(canvas, LeftMainPanel, nodes, 21f);

                VisualizerPrimitives.DrawPanelTitle(canvas, RightSidePanel, "Items & Bounding Rules", $"Best={fs.BestVal}", RenderHelpers.Cyan);
                VisualizerPrimitives.DrawKeyValueLines(canvas, RightSidePanel, RightSidePanel.Top + 56f,
                [
                    ("Capacity W", "7", RenderHelpers.TextPrimary),
                    ("Item A (v/w=3.0)", "v=9, w=3", RenderHelpers.Emerald),
                    ("Item B (v/w=2.5)", "v=5, w=2", RenderHelpers.Cyan),
                    ("Item C (v/w=2.0)", "v=8, w=4", RenderHelpers.Emerald),
                    ("Item D (v/w=1.3)", "v=4, w=3", RenderHelpers.TextMuted),
                    ("Incumbent Best", fs.BestVal, RenderHelpers.Emerald),
                    ("Prune Rule", "UB <= Best or w > W", RenderHelpers.Rose),
                    ("Status", fs.BoundRule, RenderHelpers.Amber)
                ], 29f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Active Node"),
                    (RenderHelpers.Amber, "Queued Frontier"),
                    (RenderHelpers.Rose, "Pruned (Bound/Infeas)"),
                    (RenderHelpers.Emerald, "Optimal Incumbent")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 15. Backtracking: 4-vertex graph 3-coloring with conflict detection & undo
    private static void GenerateBacktracking(string outputPath)
    {
        // Graph: 0(A)-1(B), 0(A)-2(C), 1(B)-2(C), 1(B)-3(D), 2(C)-3(D)
        var gCoords = new (float X, float Y, string Name)[]
        {
            (728, 155, "A"), (650, 250, "B"), (806, 250, "C"), (728, 345, "D")
        };
        var gEdges = new (int U, int V)[] { (0, 1), (0, 2), (1, 2), (1, 3), (2, 3) };

        // State tree positions in LeftMainPanel
        var treeDefs = new (float X, float Y, string Lbl, string Sub, int? Parent, string? Edge)[]
        {
            (295, 132, "{}", "start", null, null),          // 0
            (295, 204, "A=R", "ok", 0, "R"),                // 1
            (175, 278, "B=R", "A-B clash!", 1, "R"),        // 2 (conflict)
            (355, 278, "B=G", "ok", 1, "G"),                // 3
            (225, 358, "C=R", "A-C clash!", 3, "R"),        // 4 (conflict)
            (355, 358, "C=G", "B-C clash!", 3, "G"),        // 5 (conflict)
            (480, 358, "C=B", "ok", 3, "B"),                // 6
            (480, 424, "D=R", "VALID!", 6, "R")             // 7 (solved)
        };

        var frames = new (string Title, string Detail, string[] Colors, int ActiveNode, int ConflictEdge, NodeVisState[] TreeStates)[]
        {
            ("Initialize Empty", "Assign {R, G, B} to vertices A, B, C, D with no adjacent match", ["?", "?", "?", "?"], 0, -1,
                [NodeVisState.Active, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default]),
            ("Assign A = R", "Vertex A colored Red; advance to vertex B", ["R", "?", "?", "?"], 0, -1,
                [NodeVisState.Visited, NodeVisState.Active, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default]),
            ("Try B = R (Conflict!)", "Edge A-B violates constraint (R==R) -> prune branch", ["R", "R", "?", "?"], 1, 0,
                [NodeVisState.Visited, NodeVisState.Visited, NodeVisState.Rejected, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default]),
            ("Backtrack -> Try B = G", "Undo B=R, try next domain color B=G (valid)", ["R", "G", "?", "?"], 1, -1,
                [NodeVisState.Visited, NodeVisState.Visited, NodeVisState.Rejected, NodeVisState.Active, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default]),
            ("Try C = R (Conflict!)", "Edge A-C clashes (R==R) -> prune C=R", ["R", "G", "R", "?"], 2, 1,
                [NodeVisState.Visited, NodeVisState.Visited, NodeVisState.Rejected, NodeVisState.Visited, NodeVisState.Rejected, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default]),
            ("Try C = G (Conflict!)", "Edge B-C clashes (G==G) -> prune C=G", ["R", "G", "G", "?"], 2, 2,
                [NodeVisState.Visited, NodeVisState.Visited, NodeVisState.Rejected, NodeVisState.Visited, NodeVisState.Rejected, NodeVisState.Rejected, NodeVisState.Default, NodeVisState.Default]),
            ("Backtrack -> C = B", "C=B satisfies A-C and B-C; advance to vertex D", ["R", "G", "B", "?"], 2, -1,
                [NodeVisState.Visited, NodeVisState.Visited, NodeVisState.Rejected, NodeVisState.Visited, NodeVisState.Rejected, NodeVisState.Rejected, NodeVisState.Active, NodeVisState.Default]),
            ("Solved: D = R", "D=R satisfies B-D (G!=R) and C-D (B!=R) -> Solution!", ["R", "G", "B", "R"], 3, -1,
                [NodeVisState.Path, NodeVisState.Path, NodeVisState.Rejected, NodeVisState.Path, NodeVisState.Rejected, NodeVisState.Rejected, NodeVisState.Path, NodeVisState.Path])
        };

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int i = 0; i < frames.Length; i++)
        {
            var fr = frames[i];
            bool isFinal = i == frames.Length - 1;
            int stepIdx = i;

            steps.Add((isFinal ? 2500 : 1050, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Backtracking (3-Coloring)", stepIdx, frames.Length, fr.Title, fr.Detail);
                RenderHelpers.DrawRoundedPanel(canvas, LeftMainPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, RightSidePanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, LeftMainPanel, "DFS State-Space Tree", fr.ConflictEdge >= 0 ? "CONFLICT -> UNDO" : "EXPLORE", fr.ConflictEdge >= 0 ? RenderHelpers.Rose : RenderHelpers.Cyan);

                var visibleIdx = new Dictionary<int, int>();
                var tNodes = new List<TreeNodeVis>();
                for (int n = 0; n < treeDefs.Length; n++)
                {
                    if (fr.TreeStates[n] == NodeVisState.Default) continue;
                    var td = treeDefs[n];
                    int? mappedParent = td.Parent.HasValue && visibleIdx.TryGetValue(td.Parent.Value, out int pi) ? pi : null;
                    visibleIdx[n] = tNodes.Count;
                    tNodes.Add(new TreeNodeVis(td.X, td.Y, td.Lbl, td.Sub, fr.TreeStates[n], mappedParent, td.Edge));
                }
                VisualizerPrimitives.DrawTree(canvas, LeftMainPanel, tNodes, 18f);

                VisualizerPrimitives.DrawPanelTitle(canvas, RightSidePanel, "Constraint Graph", isFinal ? "ALL VALID" : "Colors: R, G, B", isFinal ? RenderHelpers.Emerald : RenderHelpers.Amber);
                var gNodes = new List<GraphNode>();
                for (int v = 0; v < gCoords.Length; v++)
                {
                    string c = fr.Colors[v];
                    NodeVisState st = c switch
                    {
                        "?" => NodeVisState.Default,
                        _ when fr.ConflictEdge >= 0 && v == fr.ActiveNode => NodeVisState.Rejected,
                        _ when isFinal => NodeVisState.Path,
                        "R" => NodeVisState.Rejected,
                        "G" => NodeVisState.Visited,
                        _ => NodeVisState.Active
                    };
                    if (c == "R" && fr.ConflictEdge < 0 && !isFinal) st = NodeVisState.Queued;
                    gNodes.Add(new GraphNode(gCoords[v].Name, gCoords[v].X, gCoords[v].Y, $"{gCoords[v].Name}:{c}", null, st));
                }
                var edges = gEdges.Select((e, ei) => new GraphEdge(e.U, e.V, null, ei == fr.ConflictEdge ? EdgeVisState.Rejected : (isFinal ? EdgeVisState.Path : EdgeVisState.Default), Directed: false)).ToList();
                VisualizerPrimitives.DrawGraph(canvas, RightSidePanel, gNodes, edges, 22f);

                using var font = new SKFont(bold, 12.5f);
                using var txtP = new SKPaint { Color = isFinal ? RenderHelpers.Emerald : RenderHelpers.TextPrimary, IsAntialias = true };
                canvas.DrawText($"Assign: [{string.Join(", ", fr.Colors)}]", RightSidePanel.MidX, RightSidePanel.Bottom - 26f, SKTextAlign.Center, font, txtP);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Active Assignment"),
                    (RenderHelpers.Rose, "Constraint Clash -> Undo"),
                    (RenderHelpers.Emerald, "Valid Complete Solution")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 16. Alpha-Beta Pruning: Minimax game tree [alpha, beta] bounds and cutoffs
    private static void GenerateAlphaBetaPruning(string outputPath)
    {
        // Tree: 0=A(MAX), 1=B(MIN), 2=C(MIN), 3=D(MAX), 4=E(MAX), 5=F(MAX), 6=G(MAX)
        // Leaves (7..14): [3, 5, 6, 9, 1, 2, 0, -1]
        var coords = new (float X, float Y, string Role, int? Parent)[]
        {
            (305, 120, "MAX A", null),  // 0
            (165, 198, "MIN B", 0),     // 1
            (445, 198, "MIN C", 0),     // 2
            (95, 282, "MAX D", 1),      // 3
            (235, 282, "MAX E", 1),     // 4
            (375, 282, "MAX F", 2),     // 5
            (515, 282, "MAX G", 2),     // 6
            (60, 378, "3", 3), (130, 378, "5", 3),   // 7, 8
            (200, 378, "6", 4), (270, 378, "9", 4),  // 9, 10 (10 pruned by beta-cutoff!)
            (340, 378, "1", 5), (410, 378, "2", 5),  // 11, 12
            (480, 378, "0", 6), (550, 378, "-1", 6)  // 13, 14 (6,13,14 pruned by alpha-cutoff!)
        };

        var stages = new (string Title, string Detail, string[] Vals, NodeVisState[] States, string Alpha, string Beta, string CutNote)[]
        {
            ("Init Root A (MAX)", "Start DFS with window [alpha=-inf, beta=+inf]",
                ["?", "?", "?", "?", "?", "?", "?", "3", "5", "6", "9", "1", "2", "0", "-1"],
                [NodeVisState.Active, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default],
                "-inf", "+inf", "Descend left to B -> D"),
            ("Evaluate MAX D", "Leaves 3 and 5 -> MAX D returns 5 to MIN B",
                ["?", "?", "?", "5", "?", "?", "?", "3", "5", "6", "9", "1", "2", "0", "-1"],
                [NodeVisState.Queued, NodeVisState.Active, NodeVisState.Default, NodeVisState.Visited, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default, NodeVisState.Visited, NodeVisState.Visited, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default],
                "-inf", "5", "B updates beta = min(+inf, 5) = 5"),
            ("Explore MAX E -> Leaf 6", "E sees child 6 >= B's beta=5 -> BETA CUTOFF!",
                ["?", "5", "?", "5", ">=6", "?", "?", "3", "5", "6", "9", "1", "2", "0", "-1"],
                [NodeVisState.Queued, NodeVisState.Visited, NodeVisState.Default, NodeVisState.Visited, NodeVisState.Active, NodeVisState.Default, NodeVisState.Default, NodeVisState.Visited, NodeVisState.Visited, NodeVisState.Active, NodeVisState.Rejected, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default],
                "-inf", "5", "Prune leaf 9 (v=6 >= beta=5)"),
            ("Root A Updates alpha=5", "MIN B returns 5; Root A sets alpha=5, descends to MIN C",
                ["5", "5", "?", "5", "6*", "?", "?", "3", "5", "6", "X", "1", "2", "0", "-1"],
                [NodeVisState.Active, NodeVisState.Path, NodeVisState.Active, NodeVisState.Path, NodeVisState.Visited, NodeVisState.Default, NodeVisState.Default, NodeVisState.Visited, NodeVisState.Path, NodeVisState.Visited, NodeVisState.Rejected, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default, NodeVisState.Default],
                "5", "+inf", "C inherits window [5, +inf]"),
            ("Evaluate MAX F", "Leaves 1 and 2 -> MAX F returns 2 to MIN C",
                ["5", "5", "2", "5", "6*", "2", "?", "3", "5", "6", "X", "1", "2", "0", "-1"],
                [NodeVisState.Queued, NodeVisState.Path, NodeVisState.Active, NodeVisState.Path, NodeVisState.Visited, NodeVisState.Visited, NodeVisState.Default, NodeVisState.Visited, NodeVisState.Path, NodeVisState.Visited, NodeVisState.Rejected, NodeVisState.Visited, NodeVisState.Visited, NodeVisState.Default, NodeVisState.Default],
                "5", "2", "C updates beta = min(+inf, 2) = 2"),
            ("ALPHA CUTOFF at C!", "At MIN C: beta=2 <= alpha=5 -> Prune entire subtree G!",
                ["5", "5", "2", "5", "6*", "2", "X", "3", "5", "6", "X", "1", "2", "X", "X"],
                [NodeVisState.Path, NodeVisState.Path, NodeVisState.Visited, NodeVisState.Path, NodeVisState.Visited, NodeVisState.Visited, NodeVisState.Rejected, NodeVisState.Visited, NodeVisState.Path, NodeVisState.Visited, NodeVisState.Rejected, NodeVisState.Visited, NodeVisState.Visited, NodeVisState.Rejected, NodeVisState.Rejected],
                "5", "2", "3 leaves pruned (9, 0, -1)"),
            ("Optimal Minimax = 5", "Root A chooses B (score 5) with 37.5% leaves pruned",
                ["5", "5", "2", "5", "6*", "2", "X", "3", "5", "6", "X", "1", "2", "X", "X"],
                [NodeVisState.Path, NodeVisState.Path, NodeVisState.Visited, NodeVisState.Path, NodeVisState.Visited, NodeVisState.Visited, NodeVisState.Rejected, NodeVisState.Visited, NodeVisState.Path, NodeVisState.Visited, NodeVisState.Rejected, NodeVisState.Visited, NodeVisState.Visited, NodeVisState.Rejected, NodeVisState.Rejected],
                "5", "+inf", "Exact same value as full Minimax")
        };

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int i = 0; i < stages.Length; i++)
        {
            var st = stages[i];
            bool isFinal = i == stages.Length - 1;
            int stepIdx = i;

            steps.Add((isFinal ? 2500 : 1150, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Alpha-Beta Pruning", stepIdx, stages.Length, st.Title, st.Detail);
                RenderHelpers.DrawRoundedPanel(canvas, WideLeftPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, NarrowRightPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, WideLeftPanel, "Adversarial Minimax Game Tree", $"Window [{st.Alpha}, {st.Beta}]", RenderHelpers.Amber);

                var nodes = new List<TreeNodeVis>(coords.Length);
                for (int n = 0; n < coords.Length; n++)
                {
                    var c = coords[n];
                    string lbl = n <= 6 ? st.Vals[n] : c.Role;
                    string? sub = n <= 6 ? c.Role : (st.States[n] == NodeVisState.Rejected ? "PRUNED" : null);
                    nodes.Add(new TreeNodeVis(c.X, c.Y, lbl, sub, st.States[n], c.Parent));
                }
                VisualizerPrimitives.DrawTree(canvas, WideLeftPanel, nodes, 17f);

                VisualizerPrimitives.DrawPanelTitle(canvas, NarrowRightPanel, "Bounds & Cutoffs", st.States.Contains(NodeVisState.Rejected) ? "PRUNED" : "SEARCHING", st.States.Contains(NodeVisState.Rejected) ? RenderHelpers.Rose : RenderHelpers.Cyan);
                VisualizerPrimitives.DrawKeyValueLines(canvas, NarrowRightPanel, NarrowRightPanel.Top + 56f,
                [
                    ("Alpha (MAX best)", st.Alpha, RenderHelpers.Emerald),
                    ("Beta (MIN best)", st.Beta, RenderHelpers.Amber),
                    ("Beta Cutoff", "at MAX: v >= beta", RenderHelpers.Rose),
                    ("Alpha Cutoff", "at MIN: v <= alpha", RenderHelpers.Rose),
                    ("Pruned Nodes", st.States.Count(x => x == NodeVisState.Rejected).ToString(), RenderHelpers.Rose),
                    ("Event", st.CutNote, RenderHelpers.Cyan),
                    ("Root Value", st.Vals[0], RenderHelpers.Emerald)
                ], 30f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Active Search"),
                    (RenderHelpers.Emerald, "Optimal PV Path"),
                    (RenderHelpers.Rose, "Alpha/Beta Pruned"),
                    (VisualizerPrimitives.Slate, "Unvisited")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 17. State Space Search: Implicit Water-Jug (4L, 3L) -> Target 2L via BFS state graph
    private static void GenerateStateSpaceSearch(string outputPath)
    {
        // Real BFS on Water-Jug (capA=4, capB=3, goal: a==2)
        var stateList = new List<(int A, int B)> { (0, 0) };
        var indexMap = new Dictionary<(int A, int B), int> { [(0, 0)] = 0 };
        var parentMap = new Dictionary<int, (int Parent, string Action)>();
        var edgesList = new List<(int From, int To, string Label)>();
        var expandedOrder = new List<int>();
        var q = new Queue<int>();
        q.Enqueue(0);
        int goalIdx = -1;

        IEnumerable<(int A, int B, string Act)> Transitions((int A, int B) s)
        {
            yield return (4, s.B, "Fill 4L");
            yield return (s.A, 3, "Fill 3L");
            yield return (0, s.B, "Empty 4L");
            yield return (s.A, 0, "Empty 3L");
            int pourAB = Math.Min(s.A, 3 - s.B);
            if (pourAB > 0) yield return (s.A - pourAB, s.B + pourAB, "4->3");
            int pourBA = Math.Min(s.B, 4 - s.A);
            if (pourBA > 0) yield return (s.A + pourBA, s.B - pourBA, "3->4");
        }

        while (q.Count > 0 && expandedOrder.Count < 10)
        {
            int u = q.Dequeue();
            expandedOrder.Add(u);
            var st = stateList[u];
            if (st.A == 2) { goalIdx = u; break; }

            foreach (var (na, nb, act) in Transitions(st))
            {
                if (!indexMap.TryGetValue((na, nb), out int v))
                {
                    if (stateList.Count >= 11) continue;
                    v = stateList.Count;
                    stateList.Add((na, nb));
                    indexMap[(na, nb)] = v;
                    parentMap[v] = (u, act);
                    edgesList.Add((u, v, act));
                    q.Enqueue(v);
                }
            }
        }

        // Fixed clean positions for discovered states (0..9)
        var pos = new (float X, float Y)[]
        {
            (95, 250),   // 0: (0,0)
            (200, 155),  // 1: (4,0)
            (200, 345),  // 2: (0,3)
            (315, 145),  // 3: (4,3)
            (315, 230),  // 4: (1,3)
            (315, 345),  // 5: (3,0)
            (420, 230),  // 6: (1,0)
            (420, 345),  // 7: (3,3)
            (510, 185),  // 8: (0,1)
            (510, 300),  // 9: (4,2) or (4,1)
            (510, 405)   // 10
        };

        var pathSet = new HashSet<int>();
        if (goalIdx >= 0)
        {
            int c = goalIdx;
            while (true)
            {
                pathSet.Add(c);
                if (!parentMap.TryGetValue(c, out var p)) break;
                c = p.Parent;
            }
        }

        int frameCount = Math.Min(8, expandedOrder.Count);
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();

        for (int f = 0; f < frameCount; f++)
        {
            int expCount = f + 1;
            var expanded = expandedOrder.Take(expCount).ToHashSet();
            int active = expandedOrder[f];
            bool isFinal = f == frameCount - 1;
            int stepIdx = f;

            // Nodes discovered so far: 0 plus any neighbor of expanded[0..f-1] (or 0..f)
            var discovered = new HashSet<int> { 0 };
            foreach (var e in edgesList)
                if (expanded.Contains(e.From)) discovered.Add(e.To);

            steps.Add((isFinal ? 2500 : 1050, (canvas, regular, bold) =>
            {
                var curS = stateList[active];
                VisualizerPrimitives.DrawTitleHeader(canvas, "State Space Search", stepIdx, frameCount,
                    $"Expand State ({curS.A}, {curS.B})",
                    $"Implicit 4L & 3L Jug Graph | Discovered={discovered.Count} states | Goal: Jug4L == 2");
                RenderHelpers.DrawRoundedPanel(canvas, LeftMainPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, RightSidePanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, LeftMainPanel, "Implicit Transition Graph", $"Explored={expanded.Count}", RenderHelpers.Cyan);

                var idxMapVis = new Dictionary<int, int>();
                var gNodes = new List<GraphNode>();
                for (int n = 0; n < stateList.Count && n < pos.Length; n++)
                {
                    if (!discovered.Contains(n)) continue;
                    idxMapVis[n] = gNodes.Count;
                    var st = stateList[n];
                    NodeVisState ns = (isFinal && pathSet.Contains(n)) ? NodeVisState.Path
                        : n == active ? NodeVisState.Active
                        : expanded.Contains(n) ? NodeVisState.Visited
                        : NodeVisState.Queued;
                    gNodes.Add(new GraphNode($"S{n}", pos[n].X, pos[n].Y, $"{st.A},{st.B}", st.A == 2 ? "GOAL" : null, ns));
                }

                var gEdges = new List<GraphEdge>();
                foreach (var e in edgesList)
                {
                    if (!idxMapVis.TryGetValue(e.From, out int uf) || !idxMapVis.TryGetValue(e.To, out int vt)) continue;
                    EdgeVisState es = (isFinal && pathSet.Contains(e.From) && pathSet.Contains(e.To)) ? EdgeVisState.Path
                        : e.From == active ? EdgeVisState.Active
                        : EdgeVisState.Default;
                    gEdges.Add(new GraphEdge(uf, vt, e.Label, es, Directed: true));
                }
                VisualizerPrimitives.DrawGraph(canvas, LeftMainPanel, gNodes, gEdges, 20f);

                VisualizerPrimitives.DrawPanelTitle(canvas, RightSidePanel, "Current State & Frontier", $"({curS.A}L, {curS.B}L)", curS.A == 2 ? RenderHelpers.Emerald : RenderHelpers.Amber);
                VisualizerPrimitives.DrawBarArray(canvas, new SKRect(RightSidePanel.Left + 24, RightSidePanel.Top + 44, RightSidePanel.Right - 24, RightSidePanel.Top + 215),
                    [curS.A, curS.B], 4,
                    [curS.A == 2 ? BarCellState.Sorted : BarCellState.Pivot, BarCellState.Active],
                    ["4L Jug", "3L Jug"]);

                var frontierStates = discovered.Except(expanded).Take(3).Select(i => $"({stateList[i].A},{stateList[i].B})");
                VisualizerPrimitives.DrawKeyValueLines(canvas, RightSidePanel, RightSidePanel.Top + 236f,
                [
                    ("Current State", $"({curS.A}, {curS.B})", RenderHelpers.Cyan),
                    ("Goal Test", curS.A == 2 ? "2 == 2 (SOLVED!)" : $"{curS.A} != 2", curS.A == 2 ? RenderHelpers.Emerald : RenderHelpers.Amber),
                    ("Discovered", $"{discovered.Count} states", RenderHelpers.TextPrimary),
                    ("Frontier", string.Join(" ", frontierStates), RenderHelpers.Amber),
                    ("Model", "<S, Actions, Result, Goal>", RenderHelpers.TextMuted)
                ], 24f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Active State"),
                    (RenderHelpers.Amber, "Frontier Queue"),
                    (SKColor.Parse("#065F46"), "Expanded"),
                    (RenderHelpers.Emerald, "Goal / Shortest Path")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 18. Brute-Force Search: Exhaustive sequential candidate enumeration without pruning
    private static void GenerateBruteForceSearch(string outputPath)
    {
        const int targetVal = 11; // 1011
        var checks = new int[] { 0, 1, 2, 3, 5, 7, 9, 10, 11 }; // sample checkpoints across 0..11 (shows sequential index)
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();

        for (int f = 0; f < checks.Length; f++)
        {
            int cur = checks[f];
            bool found = cur == targetVal;
            string bits = Convert.ToString(cur, 2).PadLeft(4, '0');
            bool isFinal = found;
            int stepIdx = f;

            steps.Add((isFinal ? 2500 : 850, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Brute-Force Search", stepIdx, checks.Length,
                    found ? $"Match Found at #{cur + 1}" : $"Test Candidate {bits} (dec {cur})",
                    $"Generate & Test all 2^4 = 16 combinations sequentially | Pruned = 0 | {(found ? "VALID!" : "Mismatch -> next()")}");
                RenderHelpers.DrawRoundedPanel(canvas, LeftMainPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, RightSidePanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, LeftMainPanel, "4-Bit Search Space [0000..1111]", $"Checked {cur + 1}/16", found ? RenderHelpers.Emerald : RenderHelpers.Cyan);

                var cells = new string[4, 4];
                var fills = new SKColor[4, 4];
                for (int idx = 0; idx < 16; idx++)
                {
                    int r = idx / 4;
                    int c = idx % 4;
                    cells[r, c] = Convert.ToString(idx, 2).PadLeft(4, '0');
                    if (idx == cur) fills[r, c] = found ? RenderHelpers.Emerald : RenderHelpers.Cyan;
                    else if (idx < cur) fills[r, c] = SKColor.Parse("#4C0519"); // tested & rejected
                    else fills[r, c] = RenderHelpers.NodeDefault;
                }
                VisualizerPrimitives.DrawMatrixGrid(canvas, LeftMainPanel,
                    ["00xx", "01xx", "10xx", "11xx"], ["xx00", "xx01", "xx10", "xx11"],
                    cells, fills, (cur / 4, cur % 4));

                VisualizerPrimitives.DrawPanelTitle(canvas, RightSidePanel, "Valid(c) Comparison", found ? "MATCH!" : "NO MATCH", found ? RenderHelpers.Emerald : RenderHelpers.Rose);
                var candRect = new SKRect(RightSidePanel.Left + 24, RightSidePanel.Top + 58, RightSidePanel.Right - 24, RightSidePanel.Top + 114);
                var tgtRect = new SKRect(RightSidePanel.Left + 24, RightSidePanel.Top + 132, RightSidePanel.Right - 24, RightSidePanel.Top + 188);

                string[] candBits = bits.Select(ch => ch.ToString()).ToArray();
                string[] tgtBits = "1011".Select(ch => ch.ToString()).ToArray();
                var candFills = candBits.Select((b, bi) => b == tgtBits[bi] ? RenderHelpers.Emerald : RenderHelpers.Rose).ToArray();
                var tgtFills = Enumerable.Repeat(SKColor.Parse("#065F46"), 4).ToArray();

                VisualizerPrimitives.DrawCellStrip(canvas, candRect, candBits, candFills, ["cand", null, null, null]);
                VisualizerPrimitives.DrawCellStrip(canvas, tgtRect, tgtBits, tgtFills, ["target", null, null, null]);

                VisualizerPrimitives.DrawKeyValueLines(canvas, RightSidePanel, RightSidePanel.Top + 216f,
                [
                    ("Candidate c", $"{bits} ({cur})", RenderHelpers.Cyan),
                    ("Target", "1011 (11)", RenderHelpers.Emerald),
                    ("Evaluations", $"{cur + 1} / 16", RenderHelpers.Amber),
                    ("Branches Pruned", "0 (Exhaustive)", RenderHelpers.TextMuted),
                    ("Complexity", "O(2^n) time, O(1) space", RenderHelpers.TextPrimary)
                ], 27f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (SKColor.Parse("#4C0519"), "Tested & Rejected"),
                    (RenderHelpers.Cyan, "Current next(c)"),
                    (RenderHelpers.NodeDefault, "Untested"),
                    (RenderHelpers.Emerald, "Exact Match Found")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 19. British Museum Algorithm: Breadth-first size-ordered enumeration until hitting valid solution
    private static void GenerateBritishMuseumAlgorithm(string outputPath)
    {
        // Enumerate expressions by size k=1, 2, 3 searching for value == 9 using atoms {1,2,3} and {+,*}
        var nodesDef = new (float X, float Y, string Lbl, string Sub, int? Parent, int SizeLevel)[]
        {
            (295, 118, "Root", "size=0", null, 0),          // 0
            (130, 195, "1", "val=1", 0, 1),                 // 1
            (295, 195, "2", "val=2", 0, 1),                 // 2
            (460, 195, "3", "val=3", 0, 1),                 // 3
            (75, 282, "1+2", "val=3", 1, 2),                // 4
            (165, 282, "1*3", "val=3", 1, 2),               // 5
            (255, 282, "2+3", "val=5", 2, 2),               // 6
            (345, 282, "2*3", "val=6", 2, 2),               // 7
            (460, 282, "3*3", "no!", 3, 2),                 // 8 (skip or 3+3=6)
            (75, 376, "(1+2)*3", "val=9!", 4, 3),           // 9 -> HIT!
            (175, 376, "(1+2)+3", "val=6", 4, 3)            // 10
        };

        // Re-label node 8 to "3+3" (val=6) so all generated trees are valid expressions
        nodesDef[8] = (460, 282, "3+3", "val=6", 3, 2);

        var phases = new (string Title, string Detail, int MaxLevel, int ActiveNode, int TestedCount, bool Solved)[]
        {
            ("Size k = 1 Atoms", "Generate all size-1 expressions: 1, 2, 3 (none == 9)", 1, 3, 3, false),
            ("Size k = 2 Level", "Exhaustively generate size-2 trees: 1+2=3, 1*3=3...", 2, 4, 4, false),
            ("Continue Size k = 2", "Test remaining size-2 structures: 2+3=5, 2*3=6, 3+3=6", 2, 8, 8, false),
            ("Advance to Size k = 3", "No size-2 match; expand breadth-first to size-3 trees", 3, 10, 9, false),
            ("Test (1+2)*3", "Evaluate size-3 expression (1+2)*3 = 9 == Target!", 3, 9, 10, true),
            ("Complete & Size-Optimal", "British Museum guarantees shortest/smallest solution first", 3, 9, 10, true)
        };

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int i = 0; i < phases.Length; i++)
        {
            var ph = phases[i];
            bool isFinal = i == phases.Length - 1;
            int stepIdx = i;

            steps.Add((isFinal ? 2500 : 1100, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "British Museum Algorithm", stepIdx, phases.Length, ph.Title, ph.Detail);
                RenderHelpers.DrawRoundedPanel(canvas, LeftMainPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, RightSidePanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, LeftMainPanel, "Size-Ordered BFS Enumeration (Target = 9)", $"Size k <= {ph.MaxLevel}", ph.Solved ? RenderHelpers.Emerald : RenderHelpers.Amber);

                var visIdx = new Dictionary<int, int>();
                var tNodes = new List<TreeNodeVis>();
                for (int n = 0; n < nodesDef.Length; n++)
                {
                    var nd = nodesDef[n];
                    if (nd.SizeLevel > ph.MaxLevel) continue;
                    if (ph.Solved && n == 10) continue; // stop once found at 9
                    int? pIdx = nd.Parent.HasValue && visIdx.TryGetValue(nd.Parent.Value, out int pi) ? pi : null;
                    visIdx[n] = tNodes.Count;

                    NodeVisState ns = (ph.Solved && (n == 9 || n == 4 || n == 1 || n == 0)) ? NodeVisState.Path
                        : n == ph.ActiveNode ? NodeVisState.Active
                        : nd.SizeLevel < ph.MaxLevel ? NodeVisState.Visited
                        : NodeVisState.Queued;
                    tNodes.Add(new TreeNodeVis(nd.X, nd.Y, nd.Lbl, nd.Sub, ns, pIdx));
                }
                VisualizerPrimitives.DrawTree(canvas, LeftMainPanel, tNodes, 19f);

                VisualizerPrimitives.DrawPanelTitle(canvas, RightSidePanel, "Blind Level-Order Trace", ph.Solved ? "FOUND!" : "SEARCHING", ph.Solved ? RenderHelpers.Emerald : RenderHelpers.Cyan);
                VisualizerPrimitives.DrawKeyValueLines(canvas, RightSidePanel, RightSidePanel.Top + 56f,
                [
                    ("Order Metric", "Tree Size k = 1, 2, 3...", RenderHelpers.Amber),
                    ("Current Level", $"k = {ph.MaxLevel}", RenderHelpers.Cyan),
                    ("Tested Trees", ph.TestedCount.ToString(), RenderHelpers.TextPrimary),
                    ("Target Value", "9", RenderHelpers.Emerald),
                    ("Current Test", nodesDef[ph.ActiveNode].Lbl, ph.Solved ? RenderHelpers.Emerald : RenderHelpers.Cyan),
                    ("Completeness", "Guaranteed (BFS order)", RenderHelpers.Emerald),
                    ("Drawback", "O(b^d) exponential blowup", RenderHelpers.Rose)
                ], 29f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (SKColor.Parse("#065F46"), "Tested Smaller Size"),
                    (RenderHelpers.Amber, "Current Size Frontier"),
                    (RenderHelpers.Cyan, "Active Test"),
                    (RenderHelpers.Emerald, "Shortest Valid Hit")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 20. Eight Queens Puzzle: Real 8x8 backtracking solver snapshots
    private static void GenerateEightQueensPuzzle(string outputPath)
    {
        // Execute real 8-queens backtracking solver and record key snapshots
        int[] cols = Enumerable.Repeat(-1, 8).ToArray();
        var snapshots = new List<(string Title, string Detail, int[] Board, (int R, int C)? Conflict, bool Solved)>();

        bool IsSafe(int r, int c)
        {
            for (int pr = 0; pr < r; pr++)
            {
                int pc = cols[pr];
                if (pc == c || Math.Abs(pr - r) == Math.Abs(pc - c))
                    return false;
            }
            return true;
        }

        int backtracks = 0;
        bool solved = false;
        bool capturedEarly = false;
        bool capturedBacktrack = false;
        bool capturedDeep = false;

        void Solve(int r)
        {
            if (solved) return;
            if (r == 8)
            {
                snapshots.Add(("8-Queens Solved!", $"Valid placement found after {backtracks} backtracks", cols.ToArray(), null, true));
                solved = true;
                return;
            }

            if (r == 3 && !capturedEarly)
            {
                capturedEarly = true;
                snapshots.Add(("Place Rows 0..2", $"Queens placed at cols [{cols[0]}, {cols[1]}, {cols[2]}]; testing row 3", cols.ToArray(), null, false));
            }
            if (r == 6 && !capturedDeep)
            {
                capturedDeep = true;
                snapshots.Add(("Deep Search Row 6", $"6 queens placed safely; probing remaining rows", cols.ToArray(), null, false));
            }

            for (int c = 0; c < 8; c++)
            {
                if (IsSafe(r, c))
                {
                    cols[r] = c;
                    Solve(r + 1);
                    if (solved) return;
                    cols[r] = -1;
                }
                else if (r == 2 && c == 2 && !capturedBacktrack)
                {
                    capturedBacktrack = true;
                    snapshots.Add(("Conflict Detected!", $"Row 2 Col 2 attacked diagonally/column -> skip & backtrack", cols.ToArray(), (2, 2), false));
                }
            }
            backtracks++;
            if (backtracks == 4 || backtracks == 12)
            {
                snapshots.Add(("Backtrack Recovery", $"Dead end after {backtracks} backtracks -> undo row {r - 1} and try next col", cols.ToArray(), null, false));
            }
        }

        snapshots.Add(("Empty 8x8 Board", "Place 8 queens one per row with no shared col or diagonal", cols.ToArray(), null, false));
        Solve(0);

        // Ensure at least 6 clean ordered snapshots
        if (snapshots.Count < 6)
        {
            snapshots.Insert(1, ("Row 0 Placed", "Queen placed at (0, 0); move to row 1", [0, -1, -1, -1, -1, -1, -1, -1], null, false));
        }

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int s = 0; s < snapshots.Count; s++)
        {
            var snap = snapshots[s];
            bool isFinal = snap.Solved;
            int stepIdx = s;

            steps.Add((isFinal ? 2600 : 1050, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Eight Queens Puzzle", stepIdx, snapshots.Count, snap.Title, snap.Detail);
                RenderHelpers.DrawRoundedPanel(canvas, LeftMainPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, RightSidePanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, LeftMainPanel, "8x8 Chessboard", snap.Solved ? "8 / 8 QUEENS" : "Backtracking", snap.Solved ? RenderHelpers.Emerald : RenderHelpers.Cyan);

                var colors = new SKColor[8, 8];
                var text = new string?[8, 8];
                for (int r = 0; r < 8; r++)
                {
                    for (int c = 0; c < 8; c++)
                    {
                        bool darkSq = (r + c) % 2 == 1;
                        colors[r, c] = darkSq ? SKColor.Parse("#1E293B") : SKColor.Parse("#334155");

                        // Tint squares attacked by placed queens
                        for (int pr = 0; pr < 8; pr++)
                        {
                            int pc = snap.Board[pr];
                            if (pc >= 0 && (pc == c || pr == r || Math.Abs(pr - r) == Math.Abs(pc - c)))
                            {
                                colors[r, c] = darkSq ? SKColor.Parse("#172554") : SKColor.Parse("#1E3A8A");
                                break;
                            }
                        }

                        if (snap.Board[r] == c)
                        {
                            colors[r, c] = snap.Solved ? RenderHelpers.Emerald : RenderHelpers.Cyan;
                            text[r, c] = "Q";
                        }
                        if (snap.Conflict.HasValue && snap.Conflict.Value == (r, c))
                        {
                            colors[r, c] = RenderHelpers.Rose;
                            text[r, c] = "X";
                        }
                    }
                }

                var boardRect = new SKRect(LeftMainPanel.Left + 88, LeftMainPanel.Top + 42, LeftMainPanel.Right - 88, LeftMainPanel.Bottom - 16);
                VisualizerPrimitives.DrawPixelGrid(canvas, boardRect, 8, 8, colors, text);

                VisualizerPrimitives.DrawPanelTitle(canvas, RightSidePanel, "Row Placements", $"Placed: {snap.Board.Count(c => c >= 0)}/8", RenderHelpers.Amber);
                var rows = new List<(string Label, string Value, SKColor? Color)>();
                for (int r = 0; r < 8; r++)
                {
                    int colVal = snap.Board[r];
                    rows.Add(($"Row {r}", colVal >= 0 ? $"Col {colVal}" : "empty", colVal >= 0 ? (snap.Solved ? RenderHelpers.Emerald : RenderHelpers.Cyan) : RenderHelpers.TextMuted));
                }
                rows.Add(("Total Backtracks", backtracks.ToString(), RenderHelpers.Amber));
                VisualizerPrimitives.DrawKeyValueLines(canvas, RightSidePanel, RightSidePanel.Top + 56f, rows, 30f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Placed Queen Q"),
                    (SKColor.Parse("#1E3A8A"), "Attacked Line/Diag"),
                    (RenderHelpers.Rose, "Conflict X -> Backtrack"),
                    (RenderHelpers.Emerald, "Valid 8-Queen Solution")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 21. Optimal Solutions for Rubik's Cube: Real 54-sticker cube state + Kociemba 2-phase reduction (G0 -> G1 -> Solved)
    private static void GenerateOptimalRubiksCube(string outputPath)
    {
        // Faces: 0=U(White), 1=L(Orange), 2=F(Green), 3=R(Red), 4=B(Blue), 5=D(Yellow)
        static char[] CreateSolvedCube()
        {
            char[] f = ['W', 'O', 'G', 'R', 'B', 'Y'];
            var s = new char[54];
            for (int face = 0; face < 6; face++)
                for (int i = 0; i < 9; i++)
                    s[face * 9 + i] = f[face];
            return s;
        }

        static void RotateFaceCw(char[] s, int face)
        {
            int o = face * 9;
            char t0 = s[o + 0], t1 = s[o + 1], t2 = s[o + 2], t3 = s[o + 3];
            char t5 = s[o + 5], t6 = s[o + 6], t7 = s[o + 7], t8 = s[o + 8];
            s[o + 0] = t6; s[o + 1] = t3; s[o + 2] = t0;
            s[o + 3] = t7; s[o + 5] = t1;
            s[o + 6] = t8; s[o + 7] = t5; s[o + 8] = t2;
        }

        static void Cycle4(char[] s, int a, int b, int c, int d)
        {
            char tmp = s[d];
            s[d] = s[c];
            s[c] = s[b];
            s[b] = s[a];
            s[a] = tmp;
        }

        static void ApplyCw(char[] s, char face)
        {
            switch (face)
            {
                case 'U':
                    RotateFaceCw(s, 0);
                    for (int i = 0; i < 3; i++) Cycle4(s, 18 + i, 9 + i, 36 + i, 27 + i); // F->L->B->R->F
                    break;
                case 'D':
                    RotateFaceCw(s, 5);
                    for (int i = 0; i < 3; i++) Cycle4(s, 24 + i, 33 + i, 42 + i, 15 + i); // F->R->B->L->F
                    break;
                case 'R':
                    RotateFaceCw(s, 3);
                    Cycle4(s, 2, 36 + 6, 45 + 8, 18 + 2);
                    Cycle4(s, 5, 36 + 3, 45 + 5, 18 + 5);
                    Cycle4(s, 8, 36 + 0, 45 + 2, 18 + 8);
                    break;
                case 'L':
                    RotateFaceCw(s, 1);
                    Cycle4(s, 0, 18 + 0, 45 + 0, 36 + 8);
                    Cycle4(s, 3, 18 + 3, 45 + 3, 36 + 5);
                    Cycle4(s, 6, 18 + 6, 45 + 6, 36 + 2);
                    break;
                case 'F':
                    RotateFaceCw(s, 2);
                    Cycle4(s, 6, 27 + 0, 45 + 2, 9 + 8);
                    Cycle4(s, 7, 27 + 3, 45 + 1, 9 + 5);
                    Cycle4(s, 8, 27 + 6, 45 + 0, 9 + 2);
                    break;
                case 'B':
                    RotateFaceCw(s, 4);
                    Cycle4(s, 2, 9 + 0, 45 + 6, 27 + 8);
                    Cycle4(s, 1, 9 + 3, 45 + 7, 27 + 5);
                    Cycle4(s, 0, 9 + 6, 45 + 8, 27 + 2);
                    break;
            }
        }

        static void ApplyMove(char[] s, string move)
        {
            char f = move[0];
            int reps = move.Length == 1 ? 1 : (move[1] == '2' ? 2 : 3);
            for (int i = 0; i < reps; i++) ApplyCw(s, f);
        }

        static SKColor StickerColor(char c) => c switch
        {
            'W' => SKColor.Parse("#F8FAFC"),
            'O' => SKColor.Parse("#F97316"),
            'G' => SKColor.Parse("#10B981"),
            'R' => SKColor.Parse("#EF4444"),
            'B' => SKColor.Parse("#3B82F6"),
            _ => SKColor.Parse("#FACC15")
        };

        // Scramble with G1 moves (U, R2, D') then G0 quarter turns (F, R) -> exact 5-move 2-phase solve: R' F' (to G1), then D R2 U' (to Solved)
        var cube = CreateSolvedCube();
        foreach (var m in new[] { "U", "R2", "D'", "F", "R" })
            ApplyMove(cube, m);

        var solveSteps = new (string Move, string Phase, string Detail, int G, int H)[]
        {
            ("Scrambled (G0)", "Phase 1: G0 -> G1", "Scrambled state in full group G0; IDA* bound f = 5", 0, 5),
            ("R'", "Phase 1: G0 -> G1", "Apply R' (90 deg CCW) reducing corner/edge twist", 1, 4),
            ("F'", "Phase 1: G1 Reached!", "Apply F' -> Cube now in subgroup G1 = <U, D, R2, L2, F2, B2>", 2, 3),
            ("D", "Phase 2: G1 -> Solved", "Apply D (only G1 moves allowed: U/D/R2/L2/F2/B2)", 3, 2),
            ("R2", "Phase 2: G1 -> Solved", "Apply R2 half-turn preserving edge orientation", 4, 1),
            ("U'", "Solved (Identity)", "Apply U' -> All 54 stickers solved in 5 HTM (<= 20 God's #)", 5, 0)
        };

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int i = 0; i < solveSteps.Length; i++)
        {
            var ss = solveSteps[i];
            if (i > 0) ApplyMove(cube, ss.Move);
            var cubeSnap = cube.ToArray();
            int solvedStickers = 0;
            var solvedRef = CreateSolvedCube();
            for (int k = 0; k < 54; k++)
                if (cubeSnap[k] == solvedRef[k]) solvedStickers++;

            bool isFinal = i == solveSteps.Length - 1;
            int stepIdx = i;

            steps.Add((isFinal ? 2600 : 1100, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Optimal Rubik's Cube (Kociemba 2-Phase)", stepIdx, solveSteps.Length,
                    $"{ss.Move} ({ss.Phase})", ss.Detail);
                RenderHelpers.DrawRoundedPanel(canvas, LeftMainPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, RightSidePanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, LeftMainPanel, "2D Unfolded Cube Net (U / L F R B / D)", $"{solvedStickers}/54 Solved", solvedStickers == 54 ? RenderHelpers.Emerald : RenderHelpers.Cyan);

                // Draw 4x3 face net: U at (1,0), L(0,1), F(1,1), R(2,1), B(3,1), D(1,2)
                var facePos = new (int Fc, int Gx, int Gy, string Name)[]
                {
                    (0, 1, 0, "U"), (1, 0, 1, "L"), (2, 1, 1, "F"), (3, 2, 1, "R"), (4, 3, 1, "B"), (5, 1, 2, "D")
                };

                float faceSize = 94f;
                float gap = 6f;
                float startX = LeftMainPanel.Left + 74f;
                float startY = LeftMainPanel.Top + 50f;
                float cell = (faceSize - 4f) / 3f;

                using var faceLblFont = new SKFont(bold, 11f);
                foreach (var (fc, gx, gy, _) in facePos)
                {
                    float fx = startX + gx * (faceSize + gap);
                    float fy = startY + gy * (faceSize + gap);
                    for (int r = 0; r < 3; r++)
                    {
                        for (int c = 0; c < 3; c++)
                        {
                            char ch = cubeSnap[fc * 9 + r * 3 + c];
                            var rect = new SKRect(fx + c * cell + 1f, fy + r * cell + 1f, fx + (c + 1) * cell - 1f, fy + (r + 1) * cell - 1f);
                            using var p = new SKPaint { Color = StickerColor(ch), IsAntialias = true };
                            using var b = new SKPaint { Color = RenderHelpers.Bg, Style = SKPaintStyle.Stroke, StrokeWidth = 1.3f, IsAntialias = true };
                            canvas.DrawRoundRect(rect, 3, 3, p);
                            canvas.DrawRoundRect(rect, 3, 3, b);
                        }
                    }
                }

                VisualizerPrimitives.DrawPanelTitle(canvas, RightSidePanel, "IDA* & Subgroup Trace", $"f = {ss.G} + {ss.H} = {ss.G + ss.H}", RenderHelpers.Amber);
                VisualizerPrimitives.DrawKeyValueLines(canvas, RightSidePanel, RightSidePanel.Top + 56f,
                [
                    ("Current Move", ss.Move, isFinal ? RenderHelpers.Emerald : RenderHelpers.Cyan),
                    ("Active Phase", ss.Phase, RenderHelpers.Amber),
                    ("Depth g(n)", ss.G.ToString(), RenderHelpers.Cyan),
                    ("PDB Lower h(n)", ss.H.ToString(), VisualizerPrimitives.Violet),
                    ("IDA* Bound f", $"{ss.G + ss.H} HTM", RenderHelpers.Emerald),
                    ("Subgroup G1", "<U, D, R2, L2, F2, B2>", RenderHelpers.TextMuted),
                    ("God's Number", "20 HTM / 26 QTM", RenderHelpers.TextPrimary),
                    ("Matched Stickers", $"{solvedStickers} / 54", solvedStickers == 54 ? RenderHelpers.Emerald : RenderHelpers.Amber)
                ], 30f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Phase 1: G0 -> G1"),
                    (RenderHelpers.Amber, "Phase 2: <U,D,R2,L2,F2,B2>"),
                    (RenderHelpers.Emerald, "Identity Solved State")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // 22. God's Algorithm: Cayley state graph BFS distance shells from Goal discovering God's number D
    private static void GenerateGodsAlgorithm(string outputPath)
    {
        // Real Cayley graph of S_3 (all 6 permutations of 3 elements) under adjacent swaps s1=(0,1), s2=(1,2) -> exact God's number D=3
        // Plus full BFS distance shell computation in C#
        var perms = new string[] { "123", "213", "132", "231", "312", "321" };

        // Compute exact adjacency of S_3 cleanly in C#:
        string Swap(string s, int i, int j)
        {
            var a = s.ToCharArray();
            (a[i], a[j]) = (a[j], a[i]);
            return new string(a);
        }

        var exactAdj = new List<(int To, string Move)>[6];
        for (int i = 0; i < 6; i++)
        {
            exactAdj[i] =
            [
                (Array.IndexOf(perms, Swap(perms[i], 0, 1)), "s1"),
                (Array.IndexOf(perms, Swap(perms[i], 1, 2)), "s2")
            ];
        }

        // Run real BFS from Goal = 0 ("123")
        int[] dist = Enumerable.Repeat(-1, 6).ToArray();
        int[] nextToGoal = Enumerable.Repeat(-1, 6).ToArray();
        string[] optMove = new string[6];
        dist[0] = 0;
        var bfsQ = new Queue<int>();
        bfsQ.Enqueue(0);
        while (bfsQ.Count > 0)
        {
            int u = bfsQ.Dequeue();
            foreach (var (v, mv) in exactAdj[u])
            {
                if (dist[v] < 0)
                {
                    dist[v] = dist[u] + 1;
                    nextToGoal[v] = u;
                    optMove[v] = mv;
                    bfsQ.Enqueue(v);
                }
            }
        }

        var coords = new (float X, float Y)[]
        {
            (295, 132), // 0: 123 (d=0)
            (165, 222), // 1: 213 (d=1)
            (425, 222), // 2: 132 (d=1)
            (165, 336), // 3: 231 (d=2)
            (425, 336), // 4: 312 (d=2)
            (295, 412)  // 5: 321 (d=3)
        };

        // Undirected Cayley edges (unique pairs)
        var cayleyEdges = new List<(int U, int V, string Label)>();
        for (int u = 0; u < 6; u++)
        {
            foreach (var (v, mv) in exactAdj[u])
            {
                if (u < v) cayleyEdges.Add((u, v, mv));
            }
        }

        var stages = new (string Title, string Detail, int MaxBfsDist, int QueryState, int[] OptPath)[]
        {
            ("Goal State d = 0", "Initialize God's table from solved state 123 (dist=0)", 0, -1, []),
            ("Shell d = 1", "Expand 1-move neighbors of 123: 213 (s1) and 132 (s2)", 1, -1, []),
            ("Shell d = 2", "Expand 2-move states: 231 and 312", 2, -1, []),
            ("Shell d = 3 (God's # = 3)", "Antipode 321 reached at d=3 -> Diameter D = 3 moves!", 3, 5, [5]),
            ("Query Oracle at 321", "God's algorithm traces shortest path 321 -> 231 -> 213 -> 123", 3, 3, [5, 3]),
            ("Optimal Path Complete", "321 solved in exact minimum 3 moves (s1 -> s2 -> s1)", 3, 0, [5, 3, 1, 0])
        };

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int s = 0; s < stages.Length; s++)
        {
            var st = stages[s];
            bool isFinal = s == stages.Length - 1;
            int stepIdx = s;

            steps.Add((isFinal ? 2600 : 1050, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "God's Algorithm (Cayley BFS)", stepIdx, stages.Length, st.Title, st.Detail);
                RenderHelpers.DrawRoundedPanel(canvas, LeftMainPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, RightSidePanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, LeftMainPanel, "Cayley State Graph (S3 Permutations)", $"God's # D = {st.MaxBfsDist}", RenderHelpers.Emerald);

                var gNodes = new List<GraphNode>(6);
                for (int n = 0; n < 6; n++)
                {
                    bool known = dist[n] <= st.MaxBfsDist;
                    NodeVisState ns = st.OptPath.Contains(n) ? NodeVisState.Path
                        : n == st.QueryState ? NodeVisState.Active
                        : !known ? NodeVisState.Default
                        : dist[n] == st.MaxBfsDist ? NodeVisState.Queued
                        : NodeVisState.Visited;
                    string sub = known ? $"d={dist[n]}" : "d=?";
                    gNodes.Add(new GraphNode($"P{n}", coords[n].X, coords[n].Y, perms[n], sub, ns));
                }

                var gEdges = new List<GraphEdge>(cayleyEdges.Count);
                foreach (var (u, v, lbl) in cayleyEdges)
                {
                    bool onPath = false;
                    for (int k = 0; k + 1 < st.OptPath.Length; k++)
                    {
                        if ((st.OptPath[k] == u && st.OptPath[k + 1] == v) || (st.OptPath[k] == v && st.OptPath[k + 1] == u))
                            onPath = true;
                    }
                    EdgeVisState es = onPath ? EdgeVisState.Path
                        : (dist[u] <= st.MaxBfsDist && dist[v] <= st.MaxBfsDist) ? EdgeVisState.Active
                        : EdgeVisState.Default;
                    gEdges.Add(new GraphEdge(u, v, lbl, es, Directed: false));
                }
                VisualizerPrimitives.DrawGraph(canvas, LeftMainPanel, gNodes, gEdges, 22f);

                VisualizerPrimitives.DrawPanelTitle(canvas, RightSidePanel, "Optimal Distance Oracle", $"D = 3 (Exact)", RenderHelpers.Cyan);
                var rows = new List<(string Label, string Value, SKColor? Color)>
                {
                    ("Goal State", "123 (d = 0)", RenderHelpers.Emerald)
                };
                for (int n = 1; n < 6; n++)
                {
                    bool known = dist[n] <= st.MaxBfsDist;
                    rows.Add(($"State {perms[n]}", known ? $"d={dist[n]}, opt={optMove[n]}" : "unexplored", known ? RenderHelpers.TextPrimary : RenderHelpers.TextMuted));
                }
                rows.Add(("Optimal Trace", st.OptPath.Length > 1 ? string.Join("->", st.OptPath.Select(i => perms[i])) : "Building BFS shells", RenderHelpers.Emerald));
                VisualizerPrimitives.DrawKeyValueLines(canvas, RightSidePanel, RightSidePanel.Top + 56f, rows, 32f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (SKColor.Parse("#065F46"), "Discovered Shell"),
                    (RenderHelpers.Amber, "Current BFS Frontier"),
                    (RenderHelpers.Emerald, "God's Optimal Path")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }
}
