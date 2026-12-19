using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using SkiaSharp;

namespace GenerateAlgorithmGifs;

internal static class NumericalSignalVisionVisualizers
{
    private static readonly SKColor DarkFill = SKColor.Parse("#0F172A");
    private static readonly SKColor ActiveFill = SKColor.Parse("#164E63");
    private static readonly SKColor DoneFill = SKColor.Parse("#064E3B");
    private static readonly SKColor WarnFill = SKColor.Parse("#78350F");
    private static readonly SKColor RejectFill = SKColor.Parse("#4C0519");
    private static readonly SKColor VioletFill = SKColor.Parse("#3B0764");

    internal static IReadOnlyList<VisualizerEntry> All { get; } =
    [
        new("matrix-multiplication", "matrix-multiplication.gif", GenerateMatrixMultiplication),
        new("strassen-algorithm", "strassen-algorithm.gif", GenerateStrassen),
        new("coppersmith-winograd-algorithm", "coppersmith-winograd-algorithm.gif", GenerateCoppersmithWinograd),
        new("booths-multiplication-algorithm", "booths-multiplication-algorithm.gif", GenerateBooth),
        new("fast-fourier-transform", "fast-fourier-transform.gif", GenerateFft),
        new("butterfly-diagram", "butterfly-diagram.gif", GenerateButterflyDiagram),
        new("discrete-cosine-transform", "discrete-cosine-transform.gif", GenerateDct),
        new("cordic", "cordic.gif", GenerateCordic),
        new("sieve-of-eratosthenes", "sieve-of-eratosthenes.gif", GenerateSieveOfEratosthenes),
        new("berlekamps-algorithm", "berlekamps-algorithm.gif", GenerateBerlekamp),
        new("berlekamp-massey-algorithm", "berlekamp-massey-algorithm.gif", GenerateBerlekampMassey),
        new("risch-algorithm", "risch-algorithm.gif", GenerateRisch),
        new("predictor-corrector-method", "predictor-corrector-method.gif", GeneratePredictorCorrector),
        new("expectation-maximization-algorithm", "expectation-maximization-algorithm.gif", GenerateExpectationMaximization),
        new("gibbs-sampling", "gibbs-sampling.gif", GenerateGibbsSampling),
        new("viterbi-algorithm", "viterbi-algorithm.gif", GenerateViterbi),
        new("apriori-algorithm", "apriori-algorithm.gif", GenerateApriori),
        new("affinity-analysis", "affinity-analysis.gif", GenerateAffinityAnalysis),
        new("hough-transform", "hough-transform.gif", GenerateHoughTransform),
        new("otsus-method", "otsus-method.gif", GenerateOtsu),
        new("balanced-histogram-thresholding", "balanced-histogram-thresholding.gif", GenerateBalancedHistogram),
        new("flood-fill", "flood-fill.gif", GenerateFloodFill),
        new("viola-jones-object-detection-framework", "viola-jones-object-detection-framework.gif", GenerateViolaJones),
        new("lucas-kanade-method", "lucas-kanade-method.gif", GenerateLucasKanade),
        new("iterative-closest-point", "iterative-closest-point.gif", GenerateIcp),
        new("ramer-douglas-peucker-algorithm", "ramer-douglas-peucker-algorithm.gif", GenerateRdp),
        new("de-casteljaus-algorithm", "de-casteljaus-algorithm.gif", GenerateDeCasteljau),
        new("xiaolin-wus-line-algorithm", "xiaolin-wus-line-algorithm.gif", GenerateXiaolinWu),
        new("lubachevsky-stillinger-algorithm", "lubachevsky-stillinger-algorithm.gif", GenerateLubachevskyStillinger),
        new("numerical-signal-and-vision", "numerical-signal-and-vision.gif", GenerateNumericalSignalVisionGuide)
    ];

    private static string Fmt(double v, int decimals = 2) =>
        v.ToString(decimals switch
        {
            0 => "0",
            1 => "0.0",
            3 => "0.000",
            _ => "0.00"
        }, CultureInfo.InvariantCulture);

    private static void DrawCenteredText(SKCanvas canvas, string text, float x, float y, SKFont font, SKColor color)
    {
        using var paint = new SKPaint { Color = color, IsAntialias = true };
        canvas.DrawText(text, x, y, SKTextAlign.Center, font, paint);
    }

    private static void DrawLeftText(SKCanvas canvas, string text, float x, float y, SKFont font, SKColor color)
    {
        using var paint = new SKPaint { Color = color, IsAntialias = true };
        canvas.DrawText(text, x, y, SKTextAlign.Left, font, paint);
    }

    // =========================================================================
    // 1. Matrix Multiplication
    // =========================================================================
    private static void GenerateMatrixMultiplication(string outputPath)
    {
        int[,] A = { { 2, 1, 3 }, { 4, 0, 2 }, { 1, 5, 2 } };
        int[,] B = { { 1, 2, 0 }, { 3, 1, 4 }, { 2, 0, 1 } };
        int[,] C = new int[3, 3];
        bool[,] computed = new bool[3, 3];

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();

        void AddSnapshot(int delayMs, string stepTitle, string detail, int? activeR, int? activeC, string expr)
        {
            var cSnap = (int[,])C.Clone();
            var doneSnap = (bool[,])computed.Clone();
            int frameIdx = steps.Count;
            steps.Add((delayMs, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Matrix Multiplication", frameIdx, 11, stepTitle, detail);

                var pA = new SKRect(24, 92, 272, 316);
                var pB = new SKRect(298, 92, 546, 316);
                var pC = new SKRect(572, 92, 876, 316);
                var pInfo = new SKRect(24, 334, 876, 444);

                RenderHelpers.DrawRoundedPanel(canvas, pA, 10f);
                RenderHelpers.DrawRoundedPanel(canvas, pB, 10f);
                RenderHelpers.DrawRoundedPanel(canvas, pC, 10f);
                RenderHelpers.DrawRoundedPanel(canvas, pInfo, 10f);

                VisualizerPrimitives.DrawPanelTitle(canvas, pA, "Matrix A (3x3)", activeR.HasValue ? $"Row {activeR}" : null, RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPanelTitle(canvas, pB, "Matrix B (3x3)", activeC.HasValue ? $"Col {activeC}" : null, RenderHelpers.Amber);
                VisualizerPrimitives.DrawPanelTitle(canvas, pC, "Product C = A x B", activeR.HasValue ? $"C[{activeR},{activeC}]" : "Complete", RenderHelpers.Emerald);
                VisualizerPrimitives.DrawPanelTitle(canvas, pInfo, "Dot-Product Accumulation", "O(n^3) = 27 MACs", RenderHelpers.TextMuted);

                var aCells = new string[3, 3];
                var aFills = new SKColor[3, 3];
                var bCells = new string[3, 3];
                var bFills = new SKColor[3, 3];
                var cCells = new string[3, 3];
                var cFills = new SKColor[3, 3];

                for (int r = 0; r < 3; r++)
                {
                    for (int c = 0; c < 3; c++)
                    {
                        aCells[r, c] = A[r, c].ToString();
                        aFills[r, c] = (activeR == r) ? ActiveFill : RenderHelpers.NodeDefault;

                        bCells[r, c] = B[r, c].ToString();
                        bFills[r, c] = (activeC == c) ? WarnFill : RenderHelpers.NodeDefault;

                        cCells[r, c] = doneSnap[r, c] ? cSnap[r, c].ToString() : ".";
                        cFills[r, c] = (activeR == r && activeC == c)
                            ? RenderHelpers.Cyan
                            : (doneSnap[r, c] ? DoneFill : DarkFill);
                    }
                }

                string[] rc = ["0", "1", "2"];
                VisualizerPrimitives.DrawMatrixGrid(canvas, pA, rc, rc, aCells, aFills);
                VisualizerPrimitives.DrawMatrixGrid(canvas, pB, rc, rc, bCells, bFills);
                VisualizerPrimitives.DrawMatrixGrid(canvas, pC, rc, rc, cCells, cFills, activeR.HasValue ? (activeR.Value, activeC!.Value) : ((int, int)?)null);

                using var symFont = new SKFont(bold, 22f);
                DrawCenteredText(canvas, "x", 285f, 214f, symFont, RenderHelpers.TextMuted);
                DrawCenteredText(canvas, "=", 559f, 214f, symFont, RenderHelpers.TextMuted);

                VisualizerPrimitives.DrawKeyValueLines(canvas, pInfo, 376f, [
                    ("Current Operation", expr, RenderHelpers.Cyan),
                    ("Formula", "C[i,j] = sum_{k=0..2} A[i,k] * B[k,j]", RenderHelpers.TextPrimary),
                    ("Progress", $"{doneSnap.Cast<bool>().Count(x => x)} / 9 output entries computed", RenderHelpers.Emerald)
                ]);

                VisualizerPrimitives.DrawLegendAuto(canvas, [
                    (RenderHelpers.Cyan, "Active Row A[i,*] / Target"),
                    (RenderHelpers.Amber, "Active Col B[*,j]"),
                    (RenderHelpers.Emerald, "Computed Entry"),
                    (RenderHelpers.NodeDefault, "Unchanged")
                ]);
            }));
        }

        AddSnapshot(900, "Initialize Matrices", "Multiply 3x3 matrix A by 3x3 matrix B into C.", null, null, "Ready to sweep rows i=0..2 and cols j=0..2");

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                int sum = 0;
                var terms = new List<string>();
                for (int k = 0; k < 3; k++)
                {
                    int prod = A[i, k] * B[k, j];
                    sum += prod;
                    terms.Add($"{A[i, k]}*{B[k, j]}");
                }
                C[i, j] = sum;
                computed[i, j] = true;
                AddSnapshot(800, $"Compute C[{i},{j}]", $"Dot product of row {i} of A and column {j} of B.", i, j,
                    $"C[{i},{j}] = {string.Join(" + ", terms)} = {sum}");
            }
        }

        AddSnapshot(2400, "Multiplication Complete", "All 9 entries of C = A x B computed using 27 scalar multiplications.", null, null,
            "Result C = [[11, 5, 7], [8, 8, 2], [20, 7, 22]]");

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 2. Strassen Algorithm
    // =========================================================================
    private static void GenerateStrassen(string outputPath)
    {
        int[,] A = { { 3, 2 }, { 1, 4 } };
        int[,] B = { { 2, 5 }, { 3, 1 } };

        int a11 = A[0, 0], a12 = A[0, 1], a21 = A[1, 0], a22 = A[1, 1];
        int b11 = B[0, 0], b12 = B[0, 1], b21 = B[1, 0], b22 = B[1, 1];

        int m1 = (a11 + a22) * (b11 + b22);
        int m2 = (a21 + a22) * b11;
        int m3 = a11 * (b12 - b22);
        int m4 = a22 * (b21 - b11);
        int m5 = (a11 + a12) * b22;
        int m6 = (a21 - a11) * (b11 + b12);
        int m7 = (a12 - a22) * (b21 + b22);

        int c11 = m1 + m4 - m5 + m7;
        int c12 = m3 + m5;
        int c21 = m2 + m4;
        int c22 = m1 - m2 + m3 + m6;

        (string Name, string Expr, int Val)[] mDefs =
        [
            ("M1", $"({a11}+{a22})*({b11}+{b22})", m1),
            ("M2", $"({a21}+{a22})*{b11}", m2),
            ("M3", $"{a11}*({b12}-{b22})", m3),
            ("M4", $"{a22}*({b21}-{b11})", m4),
            ("M5", $"({a11}+{a12})*{b22}", m5),
            ("M6", $"({a21}-{a11})*({b11}+{b12})", m6),
            ("M7", $"({a12}-{a22})*({b21}+{b22})", m7)
        ];

        int totalSteps = 10;
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(totalSteps);

        for (int s = 0; s < totalSteps; s++)
        {
            int stepIdx = s;
            int delay = s == totalSteps - 1 ? 2500 : 950;
            steps.Add((delay, (canvas, regular, bold) =>
            {
                string stepTitle = stepIdx switch
                {
                    0 => "Partition 2x2 Blocks",
                    >= 1 and <= 7 => $"Compute Product M{stepIdx}",
                    8 => "Recombine Quadrants C_ij",
                    _ => "Strassen Product Verified"
                };

                string detail = stepIdx switch
                {
                    0 => "Split A and B into quadrants; reduce 8 block mults to 7 (M1..M7).",
                    >= 1 and <= 7 => $"{mDefs[stepIdx - 1].Name} = {mDefs[stepIdx - 1].Expr} = {mDefs[stepIdx - 1].Val}",
                    8 => "Combine M1..M7 using additions/subtractions into C11, C12, C21, C22.",
                    _ => "C = [[12, 17], [14, 9]] matches standard product in O(n^2.807) time."
                };

                VisualizerPrimitives.DrawTitleHeader(canvas, "Strassen Algorithm", stepIdx, totalSteps, stepTitle, detail);

                var pLeft = new SKRect(24, 92, 430, 444);
                var pRight = new SKRect(450, 92, 876, 444);
                RenderHelpers.DrawRoundedPanel(canvas, pLeft, 10f);
                RenderHelpers.DrawRoundedPanel(canvas, pRight, 10f);

                VisualizerPrimitives.DrawPanelTitle(canvas, pLeft, "7 Strassen Products (M1..M7)", "7 mults vs 8 naive", RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPanelTitle(canvas, pRight, "Block Inputs & Output C", stepIdx >= 8 ? "C Ready" : "Building M_k", RenderHelpers.Emerald);

                var mRows = new List<(string Label, string Value, SKColor? Color)>();
                for (int i = 0; i < 7; i++)
                {
                    bool ready = stepIdx >= i + 1;
                    bool active = stepIdx == i + 1;
                    string val = ready ? $"{mDefs[i].Expr} = {mDefs[i].Val}" : "pending";
                    SKColor col = active ? RenderHelpers.Cyan : (ready ? RenderHelpers.Emerald : RenderHelpers.TextMuted);
                    mRows.Add((mDefs[i].Name, val, col));
                }
                mRows.Add(("", "", null));
                mRows.Add(("Savings", "1 fewer recursive mult -> O(n^log2(7))", RenderHelpers.Amber));
                VisualizerPrimitives.DrawKeyValueLines(canvas, pLeft, 134f, mRows, 28f);

                var matA = new SKRect(466, 134, 650, 258);
                var matB = new SKRect(674, 134, 858, 258);
                var matC = new SKRect(466, 274, 858, 428);

                string[,] aStr = { { a11.ToString(), a12.ToString() }, { a21.ToString(), a22.ToString() } };
                string[,] bStr = { { b11.ToString(), b12.ToString() }, { b21.ToString(), b22.ToString() } };
                var aCol = new SKColor[,] { { ActiveFill, ActiveFill }, { ActiveFill, ActiveFill } };
                var bCol = new SKColor[,] { { WarnFill, WarnFill }, { WarnFill, WarnFill } };

                VisualizerPrimitives.DrawMatrixGrid(canvas, matA, ["A1", "A2"], ["1", "2"], aStr, aCol);
                VisualizerPrimitives.DrawMatrixGrid(canvas, matB, ["B1", "B2"], ["1", "2"], bStr, bCol);

                bool cDone = stepIdx >= 8;
                string[,] cStr = {
                    { cDone ? c11.ToString() : "M1+M4-M5+M7", cDone ? c12.ToString() : "M3+M5" },
                    { cDone ? c21.ToString() : "M2+M4", cDone ? c22.ToString() : "M1-M2+M3+M6" }
                };
                var cCol = new SKColor[,] {
                    { cDone ? DoneFill : DarkFill, cDone ? DoneFill : DarkFill },
                    { cDone ? DoneFill : DarkFill, cDone ? DoneFill : DarkFill }
                };
                VisualizerPrimitives.DrawMatrixGrid(canvas, matC, ["C1", "C2"], ["1", "2"], cStr, cCol);

                VisualizerPrimitives.DrawLegendAuto(canvas, [
                    (RenderHelpers.Cyan, "Active M_k"),
                    (RenderHelpers.Emerald, "Computed M_k / C_ij"),
                    (RenderHelpers.Amber, "Sub-block B"),
                    (RenderHelpers.NodeDefault, "Pending")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 3. Coppersmith-Winograd Algorithm
    // =========================================================================
    private static void GenerateCoppersmithWinograd(string outputPath)
    {
        (string Stage, string Detail, double Exp, int Rank, string ActiveFormula)[] phases =
        [
            ("Naive Schoolbook", "3 nested loops: tensor rank R = n^3 = 8 for 2x2.", 3.000, 8, "C_k = sum A_i * B_j (no sharing)"),
            ("Strassen (1969)", "7 bilinear products for 2x2 blocks: log2(7) = 2.807.", 2.807, 7, "Rank 7 tensor factorization"),
            ("Bilinear Tensor Setup", "Embed A, B into symmetric CW tensor T_cw with corner terms.", 2.650, 6, "T = sum x_0 y_i z_i + x_i y_0 z_i"),
            ("Salem-Spencer Primes", "Choose progression-free index set S avoiding a + b = 2c.", 2.490, 5, "Eliminate cross-term collisions"),
            ("Laser Method Step 1", "Zero out non-compatible sub-tensors via asymptotic hash.", 2.410, 4, "Block tensor -> disjoint sum"),
            ("Laser Method Step 2", "Match remaining blocks to independent matrix products.", 2.376, 3, "omega <= 2.3755 (CW-1990)"),
            ("Refined Bounds", "Stothers / Williams / Alman-Williams push omega -> 2.371.", 2.371, 3, "Theoretical galactic scaling")
        ];

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(phases.Length);
        for (int i = 0; i < phases.Length; i++)
        {
            int idx = i;
            int delay = i == phases.Length - 1 ? 2400 : 1000;
            steps.Add((delay, (canvas, regular, bold) =>
            {
                var ph = phases[idx];
                VisualizerPrimitives.DrawTitleHeader(canvas, "Coppersmith-Winograd Algorithm", idx, phases.Length, ph.Stage, ph.Detail);

                var pLeft = new SKRect(24, 92, 462, 444);
                var pRight = new SKRect(482, 92, 876, 444);
                RenderHelpers.DrawRoundedPanel(canvas, pLeft, 10f);
                RenderHelpers.DrawRoundedPanel(canvas, pRight, 10f);

                VisualizerPrimitives.DrawPanelTitle(canvas, pLeft, "Tensor Block Pruning (Laser Method)", $"omega = {Fmt(ph.Exp, 3)}", RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPanelTitle(canvas, pRight, "Asymptotic Scaling O(n^omega)", "log10 ops vs n", RenderHelpers.Emerald);

                // Draw 4x4 bilinear tensor interaction grid showing pruned cross terms
                var gridRect = new SKRect(42, 134, 444, 336);
                int n = 4;
                var cells = new string[n, n];
                var fills = new SKColor[n, n];
                for (int r = 0; r < n; r++)
                {
                    for (int c = 0; c < n; c++)
                    {
                        bool isCorner = r == 0 || c == 0 || r == c;
                        bool pruned = idx >= 3 && !isCorner && ((r + c + idx) % 2 == 1 || idx >= 4);
                        if (idx >= 5 && r != c && r != 0 && c != 0) pruned = true;
                        cells[r, c] = pruned ? "0" : (r == c ? "T_ii" : "T_0k");
                        fills[r, c] = pruned ? RejectFill : (r == c ? DoneFill : ActiveFill);
                    }
                }
                VisualizerPrimitives.DrawMatrixGrid(canvas, gridRect, ["x0", "x1", "x2", "x3"], ["y0", "y1", "y2", "y3"], cells, fills);

                VisualizerPrimitives.DrawKeyValueLines(canvas, pLeft, 356f, [
                    ("Active Rule", ph.ActiveFormula, RenderHelpers.Amber),
                    ("Exponent Bound", $"O(n^{Fmt(ph.Exp, 3)})", RenderHelpers.Emerald),
                    ("Practical Note", "Galactic constant factors; crossover n >> 10^10", RenderHelpers.TextMuted)
                ]);

                var vp = new PlotViewport(new SKRect(516, 144, 856, 408), 1, 6, 2, 18);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "log10(n)", "log10(ops)", drawZeroLines: false);

                double[] exps = [3.0, 2.807, ph.Exp];
                SKColor[] cols = [RenderHelpers.Rose, RenderHelpers.Amber, RenderHelpers.Cyan];
                for (int e = 0; e < exps.Length; e++)
                {
                    var pts = new List<(double X, double Y)>();
                    for (double lx = 1.0; lx <= 6.0; lx += 0.25)
                        pts.Add((lx, exps[e] * lx));
                    VisualizerPrimitives.DrawCurve(canvas, vp, pts, cols[e], e == 2 ? 3.0f : 2.0f, e < 2);
                }

                using var lblFont = new SKFont(bold, 11f);
                DrawLeftText(canvas, "n^3.0", 785, vp.MapY(16.8), lblFont, RenderHelpers.Rose);
                DrawLeftText(canvas, "n^2.81", 785, vp.MapY(15.2), lblFont, RenderHelpers.Amber);
                DrawLeftText(canvas, $"n^{Fmt(ph.Exp, 3)}", 755, vp.MapY(ph.Exp * 5.6) + 14f, lblFont, RenderHelpers.Cyan);

                VisualizerPrimitives.DrawLegendAuto(canvas, [
                    (RenderHelpers.Cyan, "Active CW Bound"),
                    (RenderHelpers.Amber, "Strassen n^2.81"),
                    (RenderHelpers.Rose, "Naive n^3 / Pruned"),
                    (RenderHelpers.Emerald, "Disjoint Tensor Block")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 4. Booth's Multiplication Algorithm
    // =========================================================================
    private static void GenerateBooth(string outputPath)
    {
        // Multiply M = 6 (0110) by Q = -5 (1011) in 4-bit two's complement -> -30 (11100010)
        const int M = 6;
        const int negM = -6;
        int A = 0;
        int Q = 0b1011; // -5 in 4-bit
        int Qm1 = 0;

        static string Bits4(int v) => Convert.ToString(v & 0xF, 2).PadLeft(4, '0');
        static string Bits8(int v) => Convert.ToString(v & 0xFF, 2).PadLeft(8, '0');

        var snaps = new List<(string Title, string Detail, int A, int Q, int Qm1, string Op, int Cycle)>();
        snaps.Add(("Initialize Registers", "M = +6 (0110), -M = -6 (1010), Q = -5 (1011), A = 0000, Q_-1 = 0.", A, Q, Qm1, "INIT", 0));

        for (int cycle = 1; cycle <= 4; cycle++)
        {
            int q0 = Q & 1;
            string op;
            if (q0 == 1 && Qm1 == 0)
            {
                A = (A + negM) & 0xF;
                op = "Q0Q_-1 = 10 -> A = A - M";
                snaps.Add(($"Cycle {cycle}: Subtract M", $"{op} => A = {Bits4(A)}", A, Q, Qm1, op, cycle));
            }
            else if (q0 == 0 && Qm1 == 1)
            {
                A = (A + M) & 0xF;
                op = "Q0Q_-1 = 01 -> A = A + M";
                snaps.Add(($"Cycle {cycle}: Add M", $"{op} => A = {Bits4(A)}", A, Q, Qm1, op, cycle));
            }
            else
            {
                op = $"Q0Q_-1 = {q0}{Qm1} -> No arithmetic op";
                snaps.Add(($"Cycle {cycle}: No-Op", $"{op}; proceed to shift.", A, Q, Qm1, op, cycle));
            }

            // Arithmetic right shift across (A, Q, Qm1)
            int signA = (A >> 3) & 1;
            int aLsb = A & 1;
            int qLsb = Q & 1;
            A = (signA << 3) | (A >> 1);
            Q = (aLsb << 3) | (Q >> 1);
            Qm1 = qLsb;

            snaps.Add(($"Cycle {cycle}: Arithmetic Shift Right", $"ARS(A, Q, Q_-1): A={Bits4(A)}, Q={Bits4(Q)}, Q_-1={Qm1}", A, Q, Qm1, "ARS >> 1", cycle));
        }

        int combined = ((A & 0xF) << 4) | (Q & 0xF);
        int signedResult = (combined & 0x80) != 0 ? combined - 256 : combined;
        snaps.Add(("Final Product Ready", $"8-bit [A|Q] = {Bits8(combined)} = {signedResult} (= 6 x -5).", A, Q, Qm1, $"DONE ({signedResult})", 4));

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(snaps.Count);
        for (int i = 0; i < snaps.Count; i++)
        {
            int idx = i;
            var snap = snaps[i];
            int delay = i == snaps.Count - 1 ? 2500 : 850;
            steps.Add((delay, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Booth's Multiplication Algorithm", idx, snaps.Count, snap.Title, snap.Detail);

                var pReg = new SKRect(24, 92, 876, 260);
                var pLog = new SKRect(24, 278, 876, 444);
                RenderHelpers.DrawRoundedPanel(canvas, pReg, 10f);
                RenderHelpers.DrawRoundedPanel(canvas, pLog, 10f);

                VisualizerPrimitives.DrawPanelTitle(canvas, pReg, "Signed Register State [A | Q | Q_-1]", $"Cycle {snap.Cycle}/4", RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPanelTitle(canvas, pLog, "Booth Recoding Trace", snap.Op, RenderHelpers.Amber);

                string aStr = Bits4(snap.A);
                string qStr = Bits4(snap.Q);
                string[] labels = new string[9];
                SKColor[] fills = new SKColor[9];
                string?[] topTags = new string?[9];
                for (int b = 0; b < 4; b++)
                {
                    labels[b] = aStr[b].ToString();
                    fills[b] = snap.Op.Contains("A =") ? RenderHelpers.Cyan : ActiveFill;
                    topTags[b] = $"A{3 - b}";
                }
                for (int b = 0; b < 4; b++)
                {
                    labels[4 + b] = qStr[b].ToString();
                    fills[4 + b] = (b == 3) ? RenderHelpers.Amber : DoneFill;
                    topTags[4 + b] = $"Q{3 - b}";
                }
                labels[8] = snap.Qm1.ToString();
                fills[8] = RenderHelpers.Amber;
                topTags[8] = "Q-1";

                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(60, 140, 840, 232), labels, fills, topTags);

                VisualizerPrimitives.DrawKeyValueLines(canvas, pLog, 322f, [
                    ("Multiplicand M", "0110 (+6)   |   -M = 1010 (-6)", RenderHelpers.TextPrimary),
                    ("Current Decision", snap.Op, RenderHelpers.Cyan),
                    ("Rule", "01 -> A += M | 10 -> A -= M | 00/11 -> shift only", RenderHelpers.TextMuted),
                    ("8-bit [A|Q]", $"{Bits4(snap.A)}{Bits4(snap.Q)} (signed = {(idx == snaps.Count - 1 ? signedResult.ToString() : "in progress")})", RenderHelpers.Emerald)
                ]);

                VisualizerPrimitives.DrawLegendAuto(canvas, [
                    (RenderHelpers.Cyan, "Accumulator A"),
                    (RenderHelpers.Emerald, "Multiplier / Product Q"),
                    (RenderHelpers.Amber, "Inspected Pair (Q0, Q_-1)"),
                    (RenderHelpers.NodeDefault, "Idle")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 5. Fast Fourier Transform
    // =========================================================================
    private static void GenerateFft(string outputPath)
    {
        const int N = 8;
        double[] timeSignal = new double[N];
        for (int n = 0; n < N; n++)
        {
            // Real signal with DC + k=1 + 0.6*k=3 components
            timeSignal[n] = 1.0 + 2.0 * Math.Cos(2 * Math.PI * 1 * n / N) + 1.2 * Math.Sin(2 * Math.PI * 3 * n / N);
        }

        var stages = new List<(string Title, string Detail, Complex[] Data, int StageNum)>();
        Complex[] cur = timeSignal.Select(x => new Complex(x, 0)).ToArray();
        stages.Add(("Input Time Signal x[n]", "8-sample signal composed of DC + bin 1 + bin 3 frequencies.", (Complex[])cur.Clone(), 0));

        // Bit-reversal permutation
        int[] bitRev = [0, 4, 2, 6, 1, 5, 3, 7];
        cur = bitRev.Select(i => cur[i]).ToArray();
        stages.Add(("Bit-Reversal Permutation", "Reorder indices [0..7] -> [0,4,2,6,1,5,3,7] for in-place radix-2.", (Complex[])cur.Clone(), 1));

        // Radix-2 DIT stages
        for (int s = 1; s <= 3; s++)
        {
            int m = 1 << s;
            int half = m / 2;
            double angleStep = -2.0 * Math.PI / m;
            for (int k = 0; k < N; k += m)
            {
                for (int j = 0; j < half; j++)
                {
                    Complex w = new(Math.Cos(angleStep * j), Math.Sin(angleStep * j));
                    Complex t = w * cur[k + j + half];
                    Complex u = cur[k + j];
                    cur[k + j] = u + t;
                    cur[k + j + half] = u - t;
                }
            }
            stages.Add(($"Radix-2 Stage {s} (Size {m})", $"Combine {N / m} groups of {m}-point DFTs using twiddles W_{m}^j.", (Complex[])cur.Clone(), s + 1));
        }

        // Spectrum peaks
        stages.Add(("Magnitude Spectrum |X[k]|", "Peaks detected at k=0 (DC=8), k=1,7 (mag=8), and k=3,5 (mag=4.8).", (Complex[])cur.Clone(), 5));

        // Reconstruct check
        stages.Add(("O(N log N) Complexity Gain", "8-pt FFT uses 12 butterflies vs 64 multiplies for naive DFT.", (Complex[])cur.Clone(), 6));

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(stages.Count);
        for (int i = 0; i < stages.Count; i++)
        {
            int idx = i;
            var st = stages[i];
            int delay = i == stages.Count - 1 ? 2400 : 1000;
            steps.Add((delay, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Fast Fourier Transform", idx, stages.Count, st.Title, st.Detail);

                var pTop = new SKRect(24, 92, 876, 232);
                var pLeft = new SKRect(24, 248, 442, 444);
                var pRight = new SKRect(458, 248, 876, 444);
                RenderHelpers.DrawRoundedPanel(canvas, pTop, 10f);
                RenderHelpers.DrawRoundedPanel(canvas, pLeft, 10f);
                RenderHelpers.DrawRoundedPanel(canvas, pRight, 10f);

                VisualizerPrimitives.DrawPanelTitle(canvas, pTop, "Active Array State (Real / Complex Mag)", $"Stage {idx + 1}/{stages.Count}", RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPanelTitle(canvas, pLeft, "Time-Domain Signal x[n]", "N = 8 samples", RenderHelpers.Amber);
                VisualizerPrimitives.DrawPanelTitle(canvas, pRight, "Frequency Spectrum |X[k]|", idx >= 4 ? "Resolved" : "Transforming", RenderHelpers.Emerald);

                string[] labels = new string[N];
                SKColor[] fills = new SKColor[N];
                string?[] topTags = new string?[N];
                for (int k = 0; k < N; k++)
                {
                    if (idx == 0)
                    {
                        labels[k] = Fmt(st.Data[k].Real, 1);
                        fills[k] = ActiveFill;
                        topTags[k] = $"x[{k}]";
                    }
                    else if (idx == 1)
                    {
                        labels[k] = Fmt(st.Data[k].Real, 1);
                        fills[k] = WarnFill;
                        topTags[k] = $"x[{bitRev[k]}]";
                    }
                    else
                    {
                        labels[k] = Fmt(st.Data[k].Magnitude, 1);
                        fills[k] = st.Data[k].Magnitude > 3.5 ? DoneFill : RenderHelpers.NodeDefault;
                        topTags[k] = idx >= 4 ? $"X[{k}]" : $"s{idx - 1}[{k}]";
                    }
                }
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(44, 134, 856, 214), labels, fills, topTags);

                var vpTime = new PlotViewport(new SKRect(56, 290, 424, 420), 0, 7, -2.5, 4.5);
                VisualizerPrimitives.DrawPlotAxes(canvas, vpTime, "n", "x[n]");
                var timePts = timeSignal.Select((v, n) => (X: (double)n, Y: v)).ToList();
                VisualizerPrimitives.DrawCurve(canvas, vpTime, timePts, RenderHelpers.Amber, 2.2f);
                VisualizerPrimitives.DrawScatterPoints(canvas, vpTime, timePts.Select(p => (p.X, p.Y, RenderHelpers.Amber, 4.5f, (string?)null)).ToList());

                var vpFreq = new PlotViewport(new SKRect(490, 290, 858, 420), 0, 7, 0, 10);
                VisualizerPrimitives.DrawPlotAxes(canvas, vpFreq, "bin k", "|X[k]|");
                var magPts = st.Data.Select((c, k) => ((double)k, c.Magnitude)).ToList();
                for (int k = 0; k < N; k++)
                {
                    var barCol = idx >= 4 && st.Data[k].Magnitude > 3.5 ? RenderHelpers.Emerald : RenderHelpers.Cyan;
                    VisualizerPrimitives.DrawPolyline(canvas, vpFreq, [(k, 0), (k, Math.Min(9.8, st.Data[k].Magnitude))], barCol, 6f);
                }

                VisualizerPrimitives.DrawLegendAuto(canvas, [
                    (RenderHelpers.Amber, "Time Signal x[n]"),
                    (RenderHelpers.Cyan, "Intermediate Butterfly"),
                    (RenderHelpers.Emerald, "Dominant Frequency Bin"),
                    (RenderHelpers.NodeDefault, "Zero/Small Bin")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 6. Butterfly Diagram
    // =========================================================================
    private static void GenerateButterflyDiagram(string outputPath)
    {
        const int N = 8;
        int[] bitRev = [0, 4, 2, 6, 1, 5, 3, 7];
        double[] xIn = [2, 1, 0, 1, 2, 1, 0, 1];
        Complex[][] stageVals = new Complex[4][];
        stageVals[0] = bitRev.Select(i => new Complex(xIn[i], 0)).ToArray();

        for (int s = 1; s <= 3; s++)
        {
            stageVals[s] = (Complex[])stageVals[s - 1].Clone();
            int m = 1 << s;
            int half = m / 2;
            double ang = -2.0 * Math.PI / m;
            for (int k = 0; k < N; k += m)
            {
                for (int j = 0; j < half; j++)
                {
                    Complex w = new(Math.Cos(ang * j), Math.Sin(ang * j));
                    Complex u = stageVals[s][k + j];
                    Complex t = w * stageVals[s][k + j + half];
                    stageVals[s][k + j] = u + t;
                    stageVals[s][k + j + half] = u - t;
                }
            }
        }

        (string Title, string Detail, int ActiveStage, int HighlightGroup)[] frames =
        [
            ("Bit-Reversed Inputs", "Wire inputs ordered [0,4,2,6,1,5,3,7] enter 3 butterfly stages.", 0, -1),
            ("Stage 1: 2-Point Butterflies", "Pairs (0,1),(2,3),(4,5),(6,7) combine with twiddle W_2^0 = 1.", 1, 0),
            ("Stage 1 Complete", "Each 2-point sub-DFT computed: A' = A + B, B' = A - B.", 1, -1),
            ("Stage 2: 4-Point Butterflies (Top)", "Stride-2 butterflies combine with W_4^0 = 1 and W_4^1 = -i.", 2, 0),
            ("Stage 2 Complete", "Both 4-point sub-DFTs resolved across wires 0..3 and 4..7.", 2, -1),
            ("Stage 3: 8-Point Butterflies", "Stride-4 cross-wires multiply lower half by W_8^0..W_8^3.", 3, 0),
            ("Final DFT Output X[0..7]", "Output wires yield full 8-point spectrum in 12 butterflies.", 3, -1)
        ];

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(frames.Length);
        for (int i = 0; i < frames.Length; i++)
        {
            int idx = i;
            var f = frames[i];
            int delay = i == frames.Length - 1 ? 2400 : 1000;
            steps.Add((delay, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Butterfly Diagram", idx, frames.Length, f.Title, f.Detail);

                var panel = new SKRect(24, 92, 876, 444);
                RenderHelpers.DrawRoundedPanel(canvas, panel, 10f);
                VisualizerPrimitives.DrawPanelTitle(canvas, panel, "8-Point Radix-2 DIT Signal Flow Graph", "X = A + W*B, Y = A - W*B", RenderHelpers.Cyan);

                float[] colX = [110f, 330f, 550f, 770f];
                float topY = 148f;
                float rowStep = 36f;

                using var wireFont = new SKFont(bold, 11f);
                using var nodeFont = new SKFont(bold, 11f);

                // Draw butterfly cross-wires for stages 1..3
                for (int s = 1; s <= 3; s++)
                {
                    int m = 1 << s;
                    int half = m / 2;
                    bool stageActive = f.ActiveStage == s;
                    bool stageDone = f.ActiveStage > s || (f.ActiveStage == s && f.HighlightGroup == -1);

                    for (int k = 0; k < N; k += m)
                    {
                        for (int j = 0; j < half; j++)
                        {
                            int a = k + j;
                            int b = k + j + half;
                            float x1 = colX[s - 1];
                            float x2 = colX[s];
                            float yA = topY + a * rowStep;
                            float yB = topY + b * rowStep;

                            bool isHigh = stageActive && (f.HighlightGroup == -1 || (f.HighlightGroup == 0 && k == 0));
                            SKColor cLine = isHigh ? RenderHelpers.Cyan : (stageDone ? RenderHelpers.Emerald.WithAlpha(180) : VisualizerPrimitives.Slate);
                            SKColor cCross = isHigh ? RenderHelpers.Amber : (stageDone ? RenderHelpers.Emerald.WithAlpha(150) : VisualizerPrimitives.Slate.WithAlpha(160));

                            using var pStraight = new SKPaint { Color = cLine, StrokeWidth = isHigh ? 2.4f : 1.5f, IsAntialias = true };
                            using var pCross = new SKPaint { Color = cCross, StrokeWidth = isHigh ? 2.2f : 1.3f, IsAntialias = true };

                            canvas.DrawLine(x1, yA, x2, yA, pStraight);
                            canvas.DrawLine(x1, yB, x2, yB, pStraight);
                            canvas.DrawLine(x1, yA, x2, yB, pCross);
                            canvas.DrawLine(x1, yB, x2, yA, pCross);
                        }
                    }
                }

                // Draw stage nodes with real computed magnitudes/values
                for (int s = 0; s < 4; s++)
                {
                    bool cur = s == f.ActiveStage;
                    bool done = s < f.ActiveStage;
                    for (int r = 0; r < N; r++)
                    {
                        float cx = colX[s];
                        float cy = topY + r * rowStep;
                        var val = stageVals[s][r];
                        string txt = Math.Abs(val.Imaginary) < 0.05
                            ? Fmt(val.Real, 1)
                            : $"{Fmt(val.Real, 1)}{(val.Imaginary >= 0 ? "+" : "")}{Fmt(val.Imaginary, 1)}i";

                        SKColor fill = cur ? ActiveFill : (done ? DoneFill : DarkFill);
                        SKColor border = cur ? RenderHelpers.Cyan : (done ? RenderHelpers.Emerald : RenderHelpers.PanelBorder);
                        var box = new SKRect(cx - 38f, cy - 12f, cx + 38f, cy + 12f);

                        using var bgP = new SKPaint { Color = fill, IsAntialias = true };
                        using var bdP = new SKPaint { Color = border, IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = cur ? 2f : 1.2f };
                        canvas.DrawRoundRect(box, 5, 5, bgP);
                        canvas.DrawRoundRect(box, 5, 5, bdP);

                        string fitted = VisualizerPrimitives.FitText(txt, nodeFont, 70f);
                        DrawCenteredText(canvas, fitted, cx, cy + 4f, nodeFont, RenderHelpers.TextPrimary);

                        if (s == 0)
                            DrawLeftText(canvas, $"x[{bitRev[r]}]", 40f, cy + 4f, wireFont, RenderHelpers.TextMuted);
                        if (s == 3)
                            DrawLeftText(canvas, $"X[{r}]", cx + 44f, cy + 4f, wireFont, cur ? RenderHelpers.Emerald : RenderHelpers.TextMuted);
                    }
                }

                VisualizerPrimitives.DrawLegendAuto(canvas, [
                    (RenderHelpers.Cyan, "Active Stage / Pass-through"),
                    (RenderHelpers.Amber, "Twiddle Cross-Wire (W_N^k)"),
                    (RenderHelpers.Emerald, "Resolved Stage"),
                    (RenderHelpers.NodeDefault, "Pending")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 7. Discrete Cosine Transform
    // =========================================================================
    private static void GenerateDct(string outputPath)
    {
        const int N = 8;
        double[] x = [52, 55, 61, 66, 70, 61, 50, 46];
        double[] dct = new double[N];
        for (int k = 0; k < N; k++)
        {
            double alpha = k == 0 ? Math.Sqrt(1.0 / N) : Math.Sqrt(2.0 / N);
            double sum = 0;
            for (int n = 0; n < N; n++)
                sum += x[n] * Math.Cos(Math.PI * (2 * n + 1) * k / (2.0 * N));
            dct[k] = alpha * sum;
        }

        double[] Reconstruct(int keepK)
        {
            double[] y = new double[N];
            for (int n = 0; n < N; n++)
            {
                double sum = 0;
                for (int k = 0; k < keepK; k++)
                {
                    double alpha = k == 0 ? Math.Sqrt(1.0 / N) : Math.Sqrt(2.0 / N);
                    sum += alpha * dct[k] * Math.Cos(Math.PI * (2 * n + 1) * k / (2.0 * N));
                }
                y[n] = sum;
            }
            return y;
        }

        double totalEnergy = dct.Sum(c => c * c);

        (string Title, string Detail, int HighlightK, int KeepReconstruct)[] frames =
        [
            ("Input 8-Sample Signal", "Correlated pixel/audio block [52, 55, 61, 66, 70, 61, 50, 46].", -1, 0),
            ("DC Coefficient C[0]", $"k=0 flat cosine basis captures mean energy: C[0] = {Fmt(dct[0], 1)}.", 0, 1),
            ("Low-Freq Basis C[1]", $"k=1 half-wave cosine models slope: C[1] = {Fmt(dct[1], 1)}.", 1, 2),
            ("Mid-Freq Basis C[2]", $"k=2 arch cosine captures curvature: C[2] = {Fmt(dct[2], 1)}.", 2, 3),
            ("High-Freq Coeffs C[3..7]", "Higher frequencies have near-zero energy (compact spectrum).", 3, 4),
            ("Energy Compaction Check", $"First 3 coefficients capture {Fmt(100.0 * dct.Take(3).Sum(c => c * c) / totalEnergy, 1)}% of signal energy.", 7, 3),
            ("Lossy Quantization (Keep 2)", "Discarding C[2..7] leaves smooth 2-coeff IDCT approximation.", -1, 2),
            ("High-Quality IDCT (Keep 4)", "Keeping 4 coefficients closely reconstructs the original 8 samples.", -1, 4)
        ];

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(frames.Length);
        for (int i = 0; i < frames.Length; i++)
        {
            int idx = i;
            var f = frames[i];
            int delay = i == frames.Length - 1 ? 2400 : 950;
            steps.Add((delay, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Discrete Cosine Transform", idx, frames.Length, f.Title, f.Detail);

                var pLeft = new SKRect(24, 92, 444, 444);
                var pRight = new SKRect(462, 92, 876, 444);
                RenderHelpers.DrawRoundedPanel(canvas, pLeft, 10f);
                RenderHelpers.DrawRoundedPanel(canvas, pRight, 10f);

                VisualizerPrimitives.DrawPanelTitle(canvas, pLeft, "DCT-II Spectrum |C[k]|", f.HighlightK >= 0 ? $"Basis k={f.HighlightK}" : "Compact", RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPanelTitle(canvas, pRight, "Signal & IDCT Reconstruction", $"Keep K={f.KeepReconstruct}", RenderHelpers.Emerald);

                int[] barVals = dct.Select(v => (int)Math.Round(Math.Abs(v))).ToArray();
                var barStates = new BarCellState[N];
                for (int k = 0; k < N; k++)
                {
                    if (k == f.HighlightK) barStates[k] = BarCellState.Active;
                    else if (k < f.KeepReconstruct) barStates[k] = BarCellState.Sorted;
                    else barStates[k] = BarCellState.Default;
                }
                VisualizerPrimitives.DrawBarArray(canvas, new SKRect(34, 128, 434, 432), barVals, 180, barStates);

                var vp = new PlotViewport(new SKRect(496, 144, 856, 408), 0, 7, 35, 80);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "sample n", "value");

                var origPts = x.Select((v, n) => ((double)n, v)).ToList();
                VisualizerPrimitives.DrawCurve(canvas, vp, origPts, RenderHelpers.Amber, 2.2f, dashed: true);

                if (f.KeepReconstruct > 0)
                {
                    double[] rec = Reconstruct(f.KeepReconstruct);
                    var recPts = rec.Select((v, n) => (X: (double)n, Y: v)).ToList();
                    VisualizerPrimitives.DrawCurve(canvas, vp, recPts, RenderHelpers.Emerald, 2.8f);
                    VisualizerPrimitives.DrawScatterPoints(canvas, vp, recPts.Select(p => (p.X, p.Y, RenderHelpers.Emerald, 4.5f, (string?)null)).ToList());
                }

                VisualizerPrimitives.DrawLegendAuto(canvas, [
                    (RenderHelpers.Amber, "Original Signal x[n]"),
                    (RenderHelpers.Emerald, "Kept Coeffs / IDCT"),
                    (RenderHelpers.Cyan, "Active Basis k"),
                    (RenderHelpers.NodeDefault, "Discarded High-Freq")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 8. CORDIC
    // =========================================================================
    private static void GenerateCordic(string outputPath)
    {
        const double targetDeg = 37.0;
        const double K = 0.607252935;
        double x = K, y = 0.0, z = targetDeg * Math.PI / 180.0;

        var snaps = new List<(int Iter, int Dir, double X, double Y, double ZDeg, double MicroDeg)>();
        snaps.Add((-1, 0, x, y, targetDeg, 0));

        for (int i = 0; i < 8; i++)
        {
            double stepAngle = Math.Atan(Math.Pow(2.0, -i));
            int dir = z >= 0 ? 1 : -1;
            double scale = Math.Pow(2.0, -i);
            double nx = x - dir * y * scale;
            double ny = y + dir * x * scale;
            z -= dir * stepAngle;
            x = nx;
            y = ny;
            snaps.Add((i, dir, x, y, z * 180.0 / Math.PI, stepAngle * 180.0 / Math.PI));
        }

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(snaps.Count);
        for (int i = 0; i < snaps.Count; i++)
        {
            int idx = i;
            var s = snaps[i];
            int delay = i == snaps.Count - 1 ? 2500 : 900;
            steps.Add((delay, (canvas, regular, bold) =>
            {
                string stTitle = s.Iter < 0 ? "Initialize Scaled Vector" : $"Iteration i={s.Iter} (dir={(s.Dir > 0 ? "+1" : "-1")})";
                string detail = s.Iter < 0
                    ? $"Target angle = {targetDeg} deg; start at (K, 0) = ({Fmt(K, 3)}, 0) using only bit-shifts."
                    : $"Rotate by {(s.Dir > 0 ? "+" : "-")}atan(2^-{s.Iter}) = {(s.Dir > 0 ? "+" : "-")}{Fmt(s.MicroDeg, 2)} deg; residual err = {Fmt(s.ZDeg, 2)} deg.";

                VisualizerPrimitives.DrawTitleHeader(canvas, "CORDIC", idx, snaps.Count, stTitle, detail);

                var pLeft = new SKRect(24, 92, 464, 444);
                var pRight = new SKRect(482, 92, 876, 444);
                RenderHelpers.DrawRoundedPanel(canvas, pLeft, 10f);
                RenderHelpers.DrawRoundedPanel(canvas, pRight, 10f);

                VisualizerPrimitives.DrawPanelTitle(canvas, pLeft, "Unit Circle Vector Rotation", $"cos={Fmt(s.X, 3)} sin={Fmt(s.Y, 3)}", RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPanelTitle(canvas, pRight, "Shift-Add Register State", "No hardware multiplier", RenderHelpers.Emerald);

                var vp = new PlotViewport(new SKRect(58, 136, 430, 424), -0.15, 1.15, -0.35, 0.95);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "X (cos)", "Y (sin)");

                // Unit circle arc
                var circlePts = new List<(double X, double Y)>();
                for (double deg = -20; deg <= 75; deg += 2)
                {
                    double rad = deg * Math.PI / 180.0;
                    circlePts.Add((Math.Cos(rad), Math.Sin(rad)));
                }
                VisualizerPrimitives.DrawCurve(canvas, vp, circlePts, VisualizerPrimitives.Slate, 1.6f);

                // Target ray
                double tRad = targetDeg * Math.PI / 180.0;
                VisualizerPrimitives.DrawPolyline(canvas, vp, [(0, 0), (Math.Cos(tRad), Math.Sin(tRad))], RenderHelpers.Amber, 2.0f);

                // Trail of previous vectors
                var trail = snaps.Take(idx + 1).Select(p => (p.X, p.Y, RenderHelpers.TextMuted, 3.5f, (string?)null)).ToList();
                VisualizerPrimitives.DrawScatterPoints(canvas, vp, trail);

                // Current vector
                VisualizerPrimitives.DrawPolyline(canvas, vp, [(0, 0), (s.X, s.Y)], RenderHelpers.Cyan, 3.0f);
                VisualizerPrimitives.DrawScatterPoints(canvas, vp, [(s.X, s.Y, RenderHelpers.Emerald, 6f, $"v{Math.Max(0, s.Iter)}")]);

                var rows = new List<(string Label, string Value, SKColor? Color)>
                {
                    ("Target Angle", $"{targetDeg} deg (cos={Fmt(Math.Cos(tRad), 3)}, sin={Fmt(Math.Sin(tRad), 3)})", RenderHelpers.Amber),
                    ("Current x_i", Fmt(s.X, 4), RenderHelpers.Cyan),
                    ("Current y_i", Fmt(s.Y, 4), RenderHelpers.Cyan),
                    ("Residual z_i", $"{Fmt(s.ZDeg, 3)} deg", Math.Abs(s.ZDeg) < 0.5 ? RenderHelpers.Emerald : RenderHelpers.TextPrimary),
                    ("Shift Formula", s.Iter < 0 ? "K = 0.6073 (pre-scale)" : $"shift i = {s.Iter} (2^-{s.Iter})", RenderHelpers.TextMuted),
                    ("", s.Iter < 0 ? "No multipliers needed" : $"x'=x-/+(y>>{s.Iter}), y'=y+/-(x>>{s.Iter})", RenderHelpers.TextMuted)
                };
                VisualizerPrimitives.DrawKeyValueLines(canvas, pRight, 146f, rows, 30f);

                VisualizerPrimitives.DrawLegendAuto(canvas, [
                    (RenderHelpers.Amber, "Target Angle 37 deg"),
                    (RenderHelpers.Cyan, "Rotating Vector"),
                    (RenderHelpers.Emerald, "Current Endpoint"),
                    (RenderHelpers.TextMuted, "Previous Steps")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 9. Sieve of Eratosthenes
    // =========================================================================
    private static void GenerateSieveOfEratosthenes(string outputPath)
    {
        const int maxN = 50;
        bool[] composite = new bool[maxN + 1];
        composite[0] = true;
        composite[1] = true;
        bool[] isPrimeFound = new bool[maxN + 1];

        var snaps = new List<(string Title, string Detail, int? ActiveP, int? LastCrossed, bool[] Comp, bool[] Prime, List<int> Primes)>();
        snaps.Add(("Initialize Grid 1..50", "Mark 1 as non-prime; all candidates 2..50 begin unmarked.", null, null, (bool[])composite.Clone(), (bool[])isPrimeFound.Clone(), []));

        int[] primesToSieve = [2, 3, 5, 7];
        foreach (int p in primesToSieve)
        {
            isPrimeFound[p] = true;
            snaps.Add(($"Select Next Prime p = {p}", $"Smallest unmarked number is {p}. Cross out multiples >= {p * p}.", p, null, (bool[])composite.Clone(), (bool[])isPrimeFound.Clone(), CollectPrimes(isPrimeFound)));

            for (int m = p * p; m <= maxN; m += p)
                composite[m] = true;

            snaps.Add(($"Cross Multiples of {p}", $"Marked multiples of {p} starting at {p * p} as composite.", p, p * p, (bool[])composite.Clone(), (bool[])isPrimeFound.Clone(), CollectPrimes(isPrimeFound)));
        }

        for (int n = 2; n <= maxN; n++)
        {
            if (!composite[n])
                isPrimeFound[n] = true;
        }
        var allPrimes = CollectPrimes(isPrimeFound);
        snaps.Add(("Termination (11^2 > 50)", $"Since sqrt(50) < 8, all remaining {allPrimes.Count} unmarked cells are prime!", null, null, (bool[])composite.Clone(), (bool[])isPrimeFound.Clone(), allPrimes));

        static List<int> CollectPrimes(bool[] pf)
        {
            var res = new List<int>();
            for (int i = 2; i <= maxN; i++)
                if (pf[i]) res.Add(i);
            return res;
        }

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(snaps.Count);
        for (int i = 0; i < snaps.Count; i++)
        {
            int idx = i;
            var s = snaps[i];
            int delay = i == snaps.Count - 1 ? 2500 : 950;
            steps.Add((delay, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Sieve of Eratosthenes", idx, snaps.Count, s.Title, s.Detail);

                var pGrid = new SKRect(24, 92, 608, 444);
                var pInfo = new SKRect(626, 92, 876, 444);
                RenderHelpers.DrawRoundedPanel(canvas, pGrid, 10f);
                RenderHelpers.DrawRoundedPanel(canvas, pInfo, 10f);

                VisualizerPrimitives.DrawPanelTitle(canvas, pGrid, "Candidate Grid (1..50)", s.ActiveP.HasValue ? $"p = {s.ActiveP}" : "Complete", RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPanelTitle(canvas, pInfo, "Sieve Summary", $"{s.Primes.Count} primes", RenderHelpers.Emerald);

                var colors = new SKColor[5, 10];
                var texts = new string?[5, 10];
                for (int r = 0; r < 5; r++)
                {
                    for (int c = 0; c < 10; c++)
                    {
                        int num = r * 10 + c + 1;
                        texts[r, c] = num.ToString();
                        if (num == 1)
                            colors[r, c] = DarkFill;
                        else if (s.ActiveP == num)
                            colors[r, c] = RenderHelpers.Cyan;
                        else if (s.ActiveP.HasValue && !s.Comp[num] && num >= s.ActiveP.Value * s.ActiveP.Value && num % s.ActiveP.Value == 0)
                            colors[r, c] = RenderHelpers.Amber;
                        else if (s.Prime[num])
                            colors[r, c] = RenderHelpers.Emerald;
                        else if (s.Comp[num])
                            colors[r, c] = RejectFill;
                        else
                            colors[r, c] = RenderHelpers.NodeDefault;
                    }
                }
                VisualizerPrimitives.DrawPixelGrid(canvas, new SKRect(40, 134, 592, 428), 5, 10, colors, texts);

                int compCount = s.Comp.Skip(2).Count(x => x);
                string pLine1 = string.Join(", ", s.Primes.Take(8));
                string pLine2 = string.Join(", ", s.Primes.Skip(8));
                VisualizerPrimitives.DrawKeyValueLines(canvas, pInfo, 140f, [
                    ("Bound", "sqrt(50) ~ 7.07 (p <= 7)", RenderHelpers.TextPrimary),
                    ("Active Prime", s.ActiveP.HasValue ? s.ActiveP.Value.ToString() : "Done", RenderHelpers.Cyan),
                    ("Eliminated", $"{compCount} composites", RenderHelpers.Rose),
                    ("Primes Found", $"{s.Primes.Count} primes:", RenderHelpers.Emerald),
                    ("", pLine1.Length > 0 ? pLine1 : "-", RenderHelpers.Emerald),
                    ("", pLine2, RenderHelpers.Emerald),
                    ("Complexity", "O(n log log n)", RenderHelpers.Amber)
                ], 28f);

                VisualizerPrimitives.DrawLegendAuto(canvas, [
                    (RenderHelpers.Cyan, "Active Sieve Prime p"),
                    (RenderHelpers.Emerald, "Confirmed Prime"),
                    (RejectFill, "Crossed Composite"),
                    (RenderHelpers.NodeDefault, "Unmarked Candidate")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 10. Berlekamp's Algorithm
    // =========================================================================
    private static void GenerateBerlekamp(string outputPath)
    {
        // Factor f(x) = x^5 + x^4 + 1 = (x^2 + x + 1)(x^3 + x + 1) over GF(2)
        // Degree n = 5. Bitmask poly: bit k = coeff of x^k.
        const int f = 0b110001; // x^5 + x^4 + 1
        const int degF = 5;

        static int PolyMod(int a, int mod, int modDeg)
        {
            for (int bit = 15; bit >= modDeg; bit--)
            {
                if (((a >> bit) & 1) != 0)
                    a ^= mod << (bit - modDeg);
            }
            return a;
        }

        static int PolyGcd(int a, int b)
        {
            static int Deg(int p)
            {
                for (int i = 15; i >= 0; i--)
                    if (((p >> i) & 1) != 0) return i;
                return -1;
            }
            while (b != 0)
            {
                int da = Deg(a), db = Deg(b);
                if (da < db) { (a, b) = (b, a); continue; }
                a ^= b << (da - db);
            }
            return a;
        }

        static string PolyToStr(int p)
        {
            if (p == 0) return "0";
            var terms = new List<string>();
            for (int i = 15; i >= 0; i--)
            {
                if (((p >> i) & 1) != 0)
                    terms.Add(i == 0 ? "1" : (i == 1 ? "x" : $"x^{i}"));
            }
            return string.Join(" + ", terms);
        }

        int[,] Q = new int[degF, degF];
        for (int i = 0; i < degF; i++)
        {
            int rem = PolyMod(1 << (2 * i), f, degF);
            for (int j = 0; j < degF; j++)
                Q[i, j] = (rem >> j) & 1;
        }

        int[,] QI = (int[,])Q.Clone();
        for (int i = 0; i < degF; i++)
            QI[i, i] ^= 1;

        // Find non-trivial nullspace vector v of (Q - I)^T: v * (Q - I) = 0 over GF(2)
        int vPoly = 0;
        for (int cand = 2; cand < (1 << degF); cand++)
        {
            int prod = 0;
            for (int j = 0; j < degF; j++)
            {
                int bit = 0;
                for (int i = 0; i < degF; i++)
                    bit ^= ((cand >> i) & 1) & QI[i, j];
                prod |= (bit << j);
            }
            if (prod == 0)
            {
                vPoly = cand;
                break;
            }
        }

        int g0 = PolyGcd(f, vPoly);
        int g1 = PolyGcd(f, vPoly ^ 1);

        (string Title, string Detail, int Stage)[] frames =
        [
            ("Input Polynomial over GF(2)", $"Factor f(x) = {PolyToStr(f)} (degree 5, square-free).", 0),
            ("Build Frobenius Map Q", "Row i holds x^(2i) mod f(x): rows x^0, x^2, x^4, x^6, x^8.", 1),
            ("Form Q - I Matrix", "Subtract identity over GF(2) to find f-reducing subalgebra.", 2),
            ("Solve Nullspace v(Q - I) = 0", $"Non-constant Berlekamp poly found: v(x) = {PolyToStr(vPoly)}.", 3),
            ("Split via gcd(f, v(x))", $"gcd(f, {PolyToStr(vPoly)}) = {PolyToStr(g0)}.", 4),
            ("Split via gcd(f, v(x) + 1)", $"gcd(f, {PolyToStr(vPoly ^ 1)}) = {PolyToStr(g1)}.", 5),
            ("Factorization Complete", $"f(x) = ({PolyToStr(g0)})({PolyToStr(g1)}) over GF(2).", 6)
        ];

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(frames.Length);
        for (int i = 0; i < frames.Length; i++)
        {
            int idx = i;
            var fr = frames[i];
            int delay = i == frames.Length - 1 ? 2500 : 1000;
            steps.Add((delay, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Berlekamp's Algorithm", idx, frames.Length, fr.Title, fr.Detail);

                var pLeft = new SKRect(24, 92, 434, 444);
                var pRight = new SKRect(454, 92, 876, 444);
                RenderHelpers.DrawRoundedPanel(canvas, pLeft, 10f);
                RenderHelpers.DrawRoundedPanel(canvas, pRight, 10f);

                VisualizerPrimitives.DrawPanelTitle(canvas, pLeft, fr.Stage >= 2 ? "Matrix Q - I (mod 2)" : "Frobenius Matrix Q (mod 2)", "5x5 over GF(2)", RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPanelTitle(canvas, pRight, "Algebraic Splitting Pipeline", $"Step {idx + 1}/{frames.Length}", RenderHelpers.Emerald);

                int[,] showM = fr.Stage >= 2 ? QI : Q;
                var cells = new string[degF, degF];
                var fills = new SKColor[degF, degF];
                for (int r = 0; r < degF; r++)
                {
                    for (int c = 0; c < degF; c++)
                    {
                        cells[r, c] = fr.Stage == 0 ? "." : showM[r, c].ToString();
                        fills[r, c] = fr.Stage == 0
                            ? DarkFill
                            : (r == c && fr.Stage >= 2 ? WarnFill : (showM[r, c] == 1 ? ActiveFill : RenderHelpers.NodeDefault));
                    }
                }
                string[] hdrs = ["1", "x", "x^2", "x^3", "x^4"];
                VisualizerPrimitives.DrawMatrixGrid(canvas, new SKRect(34, 134, 424, 424), hdrs, hdrs, cells, fills);

                VisualizerPrimitives.DrawKeyValueLines(canvas, pRight, 140f, [
                    ("Input f(x)", PolyToStr(f), RenderHelpers.TextPrimary),
                    ("Nullspace Dim", "k = 2 irreducible factors", RenderHelpers.Amber),
                    ("Splitting v(x)", fr.Stage >= 3 ? PolyToStr(vPoly) : "solving v(Q - I) = 0...", fr.Stage >= 3 ? RenderHelpers.Cyan : RenderHelpers.TextMuted),
                    ("gcd(f, v)", fr.Stage >= 4 ? PolyToStr(g0) : "pending", fr.Stage >= 4 ? RenderHelpers.Emerald : RenderHelpers.TextMuted),
                    ("gcd(f, v + 1)", fr.Stage >= 5 ? PolyToStr(g1) : "pending", fr.Stage >= 5 ? RenderHelpers.Emerald : RenderHelpers.TextMuted),
                    ("Result", fr.Stage >= 6 ? $"({PolyToStr(g0)})({PolyToStr(g1)})" : "in progress", fr.Stage >= 6 ? RenderHelpers.Emerald : RenderHelpers.TextMuted)
                ], 34f);

                VisualizerPrimitives.DrawLegendAuto(canvas, [
                    (RenderHelpers.Cyan, "Matrix Entry = 1 / v(x)"),
                    (RenderHelpers.Amber, "Diagonal Q - I"),
                    (RenderHelpers.Emerald, "Extracted Factor"),
                    (RenderHelpers.NodeDefault, "Entry = 0")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 11. Berlekamp-Massey Algorithm
    // =========================================================================
    private static void GenerateBerlekampMassey(string outputPath)
    {
        // Sequence generated by LFSR C(x) = 1 + x + x^3 over GF(2): [1, 0, 1, 1, 1, 0, 0, 1]
        int[] s = [1, 0, 1, 1, 1, 0, 0, 1];
        int n = s.Length;

        int[] C = new int[n + 1];
        int[] B = new int[n + 1];
        C[0] = 1;
        B[0] = 1;
        int L = 0, m = 1;

        static string FormatPoly(int[] p, int degLimit)
        {
            var terms = new List<string>();
            for (int i = 0; i <= degLimit; i++)
                if (p[i] == 1) terms.Add(i == 0 ? "1" : (i == 1 ? "x" : $"x^{i}"));
            return terms.Count == 0 ? "0" : string.Join(" + ", terms);
        }

        var snaps = new List<(int N, int D, int L, int M, string CStr, string BStr, string Note)>();
        for (int N = 0; N < n; N++)
        {
            int d = s[N];
            for (int i = 1; i <= L; i++)
                d ^= C[i] & s[N - i];

            if (d == 0)
            {
                m++;
                snaps.Add((N, d, L, m, FormatPoly(C, L), FormatPoly(B, n), $"d=0: LFSR matches s[{N}]; increment m={m}."));
            }
            else
            {
                int[] T = (int[])C.Clone();
                for (int i = 0; i + m <= n; i++)
                    C[i + m] ^= B[i];

                if (2 * L <= N)
                {
                    L = N + 1 - L;
                    B = T;
                    m = 1;
                    snaps.Add((N, d, L, m, FormatPoly(C, L), FormatPoly(B, n), $"d=1 & 2L<=N: grow L={L}, update C(x), reset B=T, m=1."));
                }
                else
                {
                    m++;
                    snaps.Add((N, d, L, m, FormatPoly(C, L), FormatPoly(B, n), $"d=1 & 2L>N: adjust C(x) += x^{m}*B(x), m={m}."));
                }
            }
        }

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(snaps.Count + 1);
        for (int i = 0; i < snaps.Count; i++)
        {
            int idx = i;
            var sn = snaps[i];
            steps.Add((900, (canvas, regular, bold) =>
            {
                DrawBmFrame(idx, snaps.Count + 1, sn.N, sn.D, sn.L, sn.M, sn.CStr, sn.BStr, sn.Note, canvas, false);
            }));
        }

        var last = snaps[^1];
        steps.Add((2500, (canvas, regular, bold) =>
        {
            DrawBmFrame(snaps.Count, snaps.Count + 1, n - 1, 0, last.L, last.M, last.CStr, last.BStr,
                $"Minimal LFSR discovered: L={last.L}, C(x) = {last.CStr}.", canvas, true);
        }));

        void DrawBmFrame(int frameIdx, int total, int curN, int d, int curL, int curM, string cStr, string bStr, string note, SKCanvas canvas, bool done)
        {
            string title = done ? "Minimal LFSR Recovered" : $"Process Bit s[{curN}] = {s[curN]}";
            VisualizerPrimitives.DrawTitleHeader(canvas, "Berlekamp-Massey Algorithm", frameIdx, total, title, note);

            var pSeq = new SKRect(24, 92, 876, 224);
            var pState = new SKRect(24, 242, 876, 444);
            RenderHelpers.DrawRoundedPanel(canvas, pSeq, 10f);
            RenderHelpers.DrawRoundedPanel(canvas, pState, 10f);

            VisualizerPrimitives.DrawPanelTitle(canvas, pSeq, "Observed Binary Stream s[0..7]", $"N = {curN}", RenderHelpers.Cyan);
            VisualizerPrimitives.DrawPanelTitle(canvas, pState, "LFSR Connection Polynomial State", $"L = {curL}", RenderHelpers.Emerald);

            string[] labels = s.Select(x => x.ToString()).ToArray();
            SKColor[] fills = new SKColor[n];
            string?[] tags = new string?[n];
            for (int k = 0; k < n; k++)
            {
                tags[k] = $"s[{k}]";
                fills[k] = k == curN && !done
                    ? (d == 1 ? RenderHelpers.Rose : RenderHelpers.Cyan)
                    : (k <= curN ? DoneFill : RenderHelpers.NodeDefault);
            }
            VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(60, 134, 840, 210), labels, fills, tags);

            VisualizerPrimitives.DrawKeyValueLines(canvas, pState, 286f, [
                ("Discrepancy d", d == 0 ? "0 (consistent)" : "1 (mismatch -> update C(x))", d == 0 ? RenderHelpers.Emerald : RenderHelpers.Rose),
                ("Linear Complexity L", curL.ToString(), RenderHelpers.Cyan),
                ("Connection C(x)", cStr, RenderHelpers.Emerald),
                ("Backup Poly B(x)", bStr, RenderHelpers.Amber),
                ("Shift Distance m", curM.ToString(), RenderHelpers.TextPrimary)
            ], 28f);

            VisualizerPrimitives.DrawLegendAuto(canvas, [
                (RenderHelpers.Cyan, "Matched Bit (d=0)"),
                (RenderHelpers.Rose, "Discrepancy Bit (d=1)"),
                (RenderHelpers.Emerald, "Processed Stream / C(x)"),
                (RenderHelpers.NodeDefault, "Future Bits")
            ]);
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 12. Risch Algorithm
    // =========================================================================
    private static void GenerateRisch(string outputPath)
    {
        (string Title, string Detail, int Stage, string ExprState, string Verdict)[] frames =
        [
            ("Differential Field Tower", "Express integrand in tower K0=Q(x) -> K1=K0(ln x) -> K2=K1(e^(x^2)).", 0, "Int( (2x*e^(x^2) + 1/x) dx )", "Building tower..."),
            ("Liouville Structure Theorem", "Elementary antiderivative must lie in K2 + sum c_i * ln(v_i).", 1, "F = P(t1, t2) + sum c_i ln(v_i)", "Splitting rational/transcendental"),
            ("Rational Base Reduction", "Hermite reduction separates polynomial vs logarithmic residue on 1/x.", 2, "Int(1/x dx) = ln(x) in K1", "1/x -> ln(x) solved"),
            ("Exponential Term Isolation", "Isolate t2 = e^(x^2) with derivative Dt2 = 2x * t2.", 3, "Int(2x * t2 dx) => y' + 2x*y = 2x", "Set up Risch ODE"),
            ("Solve Risch Differential Eq", "Match degree of y in K0(t2): constant solution y = 1 satisfies y'+2xy=2x.", 4, "y = 1 => Int(2x*e^(x^2) dx) = e^(x^2)", "Elementary match found!"),
            ("Contrast Non-Elementary Case", "Test Int(e^(-x^2) dx): Risch ODE y' - 2x*y = 1 has no rational solution.", 5, "No rational y(x) satisfies y' - 2xy = 1", "Proven non-elementary (erf)"),
            ("Complete Symbolic Result", "Elementary integral returned or impossibility rigorously certified.", 6, "Int = e^(x^2) + ln(x) + C", "Decision procedure complete")
        ];

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(frames.Length);
        for (int i = 0; i < frames.Length; i++)
        {
            int idx = i;
            var f = frames[i];
            int delay = i == frames.Length - 1 ? 2500 : 1000;
            steps.Add((delay, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Risch Algorithm", idx, frames.Length, f.Title, f.Detail);

                var pTop = new SKRect(24, 92, 876, 224);
                var pLeft = new SKRect(24, 240, 444, 444);
                var pRight = new SKRect(462, 240, 876, 444);
                RenderHelpers.DrawRoundedPanel(canvas, pTop, 10f);
                RenderHelpers.DrawRoundedPanel(canvas, pLeft, 10f);
                RenderHelpers.DrawRoundedPanel(canvas, pRight, 10f);

                VisualizerPrimitives.DrawPanelTitle(canvas, pTop, "Decision Pipeline", f.Verdict, f.Stage == 5 ? RenderHelpers.Rose : RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPanelTitle(canvas, pLeft, "Differential Tower K0 -> K1 -> K2", "Extensions", RenderHelpers.Amber);
                VisualizerPrimitives.DrawPanelTitle(canvas, pRight, "Symbolic State", "Liouville Theorem", RenderHelpers.Emerald);

                VisualizerPrimitives.DrawPipelineFlow(canvas, pTop, [
                    ("1. Tower", "Q(x)(ln x,e^x2)", f.Stage == 0, f.Stage > 0),
                    ("2. Hermite", "1/x -> ln(x)", f.Stage == 2, f.Stage > 2),
                    ("3. Risch ODE", "y' + u'y = v", f.Stage is 3 or 4, f.Stage > 4),
                    ("4. Decision", f.Stage == 5 ? "No Elem" : "e^(x^2)+ln x", f.Stage >= 5, f.Stage == 6)
                ]);

                var tree = new List<TreeNodeVis>
                {
                    new(120, 315, "K0", "Q(x)", f.Stage >= 0 ? NodeVisState.Visited : NodeVisState.Default),
                    new(235, 315, "K1", "t1=ln(x)", f.Stage >= 2 ? NodeVisState.Path : NodeVisState.Active, 0, "log"),
                    new(350, 315, "K2", "t2=e^(x^2)", f.Stage == 5 ? NodeVisState.Rejected : (f.Stage >= 4 ? NodeVisState.Path : NodeVisState.Queued), 1, "exp")
                };
                VisualizerPrimitives.DrawTree(canvas, pLeft, tree, 22f);

                VisualizerPrimitives.DrawKeyValueLines(canvas, pRight, 286f, [
                    ("Target", "Int((2x*e^(x^2) + 1/x) dx)", RenderHelpers.TextPrimary),
                    ("Active Step", f.ExprState, RenderHelpers.Cyan),
                    ("Outcome", f.Verdict, f.Stage == 5 ? RenderHelpers.Rose : RenderHelpers.Emerald),
                    ("Guarantee", "Semi-decidable only for constants; algebraic complete", RenderHelpers.TextMuted)
                ], 30f);

                VisualizerPrimitives.DrawLegendAuto(canvas, [
                    (RenderHelpers.Cyan, "Active Stage"),
                    (RenderHelpers.Emerald, "Solved Extension"),
                    (RenderHelpers.Rose, "Non-Elementary Obstruction"),
                    (RenderHelpers.Amber, "Queued Extension")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 13. Predictor-Corrector Method
    // =========================================================================
    private static void GeneratePredictorCorrector(string outputPath)
    {
        // ODE: y' = y - t^2 + 1, y(0) = 0.5 -> Exact y(t) = (t + 1)^2 - 0.5 * exp(t)
        static double F(double t, double y) => y - t * t + 1.0;
        static double Exact(double t) => (t + 1.0) * (t + 1.0) - 0.5 * Math.Exp(t);

        const double h = 0.5;
        const int nSteps = 4;
        double[] tGrid = [0.0, 0.5, 1.0, 1.5, 2.0];
        double[] yCorr = new double[nSteps + 1];
        double[] yPred = new double[nSteps + 1];
        yCorr[0] = 0.5;
        yPred[0] = 0.5;

        var frames = new List<(string Title, string Detail, int DoneCount, bool ShowPredict)>();
        frames.Add(("Initial Condition y(0) = 0.5", "Solve y' = y - t^2 + 1 with step h = 0.5 using Heun Predictor-Corrector.", 0, false));

        for (int k = 0; k < nSteps; k++)
        {
            double f0 = F(tGrid[k], yCorr[k]);
            yPred[k + 1] = yCorr[k] + h * f0;
            frames.Add(($"Step {k + 1} Predict: t={Fmt(tGrid[k + 1], 1)}",
                $"Euler predictor: y_pred = {Fmt(yCorr[k], 3)} + 0.5*{Fmt(f0, 3)} = {Fmt(yPred[k + 1], 3)}.",
                k, true));

            double f1 = F(tGrid[k + 1], yPred[k + 1]);
            yCorr[k + 1] = yCorr[k] + (h / 2.0) * (f0 + f1);
            frames.Add(($"Step {k + 1} Correct: t={Fmt(tGrid[k + 1], 1)}",
                $"Trapezoidal corrector averages slopes ({Fmt(f0, 2)}, {Fmt(f1, 2)}) -> y = {Fmt(yCorr[k + 1], 3)} (exact {Fmt(Exact(tGrid[k + 1]), 3)}).",
                k + 1, false));
        }

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(frames.Count);
        for (int i = 0; i < frames.Count; i++)
        {
            int idx = i;
            var fr = frames[i];
            int delay = i == frames.Count - 1 ? 2500 : 850;
            steps.Add((delay, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Predictor-Corrector Method", idx, frames.Count, fr.Title, fr.Detail);

                var pPlot = new SKRect(24, 92, 576, 444);
                var pInfo = new SKRect(594, 92, 876, 444);
                RenderHelpers.DrawRoundedPanel(canvas, pPlot, 10f);
                RenderHelpers.DrawRoundedPanel(canvas, pInfo, 10f);

                VisualizerPrimitives.DrawPanelTitle(canvas, pPlot, "ODE Trajectory (Heun PECE)", "h = 0.5", RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPanelTitle(canvas, pInfo, "Error & Slope Metrics", $"Step {fr.DoneCount}/{nSteps}", RenderHelpers.Emerald);

                var vp = new PlotViewport(new SKRect(62, 136, 554, 412), -0.1, 2.15, 0.2, 6.0);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "t", "y(t)");

                var exactCurve = new List<(double X, double Y)>();
                for (double t = 0; t <= 2.02; t += 0.05)
                    exactCurve.Add((t, Exact(t)));
                VisualizerPrimitives.DrawCurve(canvas, vp, exactCurve, RenderHelpers.TextMuted, 2.0f, dashed: true);

                var corrPts = new List<(double X, double Y)>();
                for (int k = 0; k <= fr.DoneCount; k++)
                    corrPts.Add((tGrid[k], yCorr[k]));
                if (corrPts.Count >= 2)
                    VisualizerPrimitives.DrawCurve(canvas, vp, corrPts, RenderHelpers.Emerald, 2.8f);

                if (fr.ShowPredict && fr.DoneCount < nSteps)
                {
                    int k = fr.DoneCount;
                    VisualizerPrimitives.DrawPolyline(canvas, vp, [(tGrid[k], yCorr[k]), (tGrid[k + 1], yPred[k + 1])], RenderHelpers.Amber, 2.4f);
                    VisualizerPrimitives.DrawScatterPoints(canvas, vp, [(tGrid[k + 1], yPred[k + 1], RenderHelpers.Amber, 5.5f, "pred")]);
                }

                VisualizerPrimitives.DrawScatterPoints(canvas, vp, corrPts.Select((p, k) => (p.X, p.Y, RenderHelpers.Emerald, 5f, (string?)$"y{k}")).ToList());

                double curT = tGrid[fr.DoneCount];
                double curErr = Math.Abs(yCorr[fr.DoneCount] - Exact(curT));
                VisualizerPrimitives.DrawKeyValueLines(canvas, pInfo, 140f, [
                    ("ODE", "y' = y - t^2 + 1", RenderHelpers.TextPrimary),
                    ("Predictor (E)", "y* = y_n + h*f(t_n, y_n)", RenderHelpers.Amber),
                    ("Corrector (C)", "y = y_n + h/2*(f_n + f*)", RenderHelpers.Emerald),
                    ("Current t", Fmt(curT, 1), RenderHelpers.Cyan),
                    ("Corrected y", Fmt(yCorr[fr.DoneCount], 4), RenderHelpers.Emerald),
                    ("Exact y(t)", Fmt(Exact(curT), 4), RenderHelpers.TextMuted),
                    ("Abs Error", Fmt(curErr, 4), RenderHelpers.Cyan)
                ], 32f);

                VisualizerPrimitives.DrawLegendAuto(canvas, [
                    (RenderHelpers.TextMuted, "Exact y(t)"),
                    (RenderHelpers.Amber, "Euler Predictor"),
                    (RenderHelpers.Emerald, "Corrected Path"),
                    (RenderHelpers.Cyan, "Active State")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 14. Expectation-Maximization Algorithm
    // =========================================================================
    private static void GenerateExpectationMaximization(string outputPath)
    {
        (double X, double Y)[] pts =
        [
            (-2.4, -1.6), (-1.9, -1.1), (-2.2, -2.0), (-1.5, -1.5),
            (-2.6, -1.2), (-1.7, -1.9), (-2.1, -0.9), (-1.4, -1.2),
            (1.6, 1.4), (2.2, 1.9), (2.5, 1.5), (1.9, 2.2),
            (2.4, 2.1), (1.5, 1.8), (2.1, 1.2), (2.7, 1.8)
        ];

        // Start deliberately misaligned
        double m1x = -0.5, m1y = 1.5, s1 = 1.6;
        double m2x = 0.6, m2y = -1.4, s2 = 1.6;
        double pi1 = 0.5, pi2 = 0.5;
        double[] resp1 = Enumerable.Repeat(0.5, pts.Length).ToArray();

        static double Gauss2D(double x, double y, double mx, double my, double sig)
        {
            double d2 = (x - mx) * (x - mx) + (y - my) * (y - my);
            return Math.Exp(-d2 / (2.0 * sig * sig)) / (2.0 * Math.PI * sig * sig);
        }

        double ComputeLogLik()
        {
            double ll = 0;
            foreach (var p in pts)
                ll += Math.Log(Math.Max(1e-12, pi1 * Gauss2D(p.X, p.Y, m1x, m1y, s1) + pi2 * Gauss2D(p.X, p.Y, m2x, m2y, s2)));
            return ll;
        }

        var snaps = new List<(string Title, string Detail, double M1x, double M1y, double S1, double M2x, double M2y, double S2, double[] R1, double LL, int Iter)>();
        snaps.Add(("Initialize 2-Component GMM", "Start with mismatched cluster means and broad variances.", m1x, m1y, s1, m2x, m2y, s2, (double[])resp1.Clone(), ComputeLogLik(), 0));

        for (int iter = 1; iter <= 4; iter++)
        {
            // E-step
            for (int i = 0; i < pts.Length; i++)
            {
                double p1 = pi1 * Gauss2D(pts[i].X, pts[i].Y, m1x, m1y, s1);
                double p2 = pi2 * Gauss2D(pts[i].X, pts[i].Y, m2x, m2y, s2);
                resp1[i] = p1 / Math.Max(1e-12, p1 + p2);
            }
            snaps.Add(($"Iter {iter} E-Step: Responsibilities", $"Assign soft posterior weights gamma_i = P(z=1 | x_i). LL = {Fmt(ComputeLogLik(), 1)}.",
                m1x, m1y, s1, m2x, m2y, s2, (double[])resp1.Clone(), ComputeLogLik(), iter));

            // M-step
            double n1 = resp1.Sum(), n2 = pts.Length - n1;
            m1x = pts.Select((p, i) => resp1[i] * p.X).Sum() / n1;
            m1y = pts.Select((p, i) => resp1[i] * p.Y).Sum() / n1;
            m2x = pts.Select((p, i) => (1 - resp1[i]) * p.X).Sum() / n2;
            m2y = pts.Select((p, i) => (1 - resp1[i]) * p.Y).Sum() / n2;

            double v1 = pts.Select((p, i) => resp1[i] * ((p.X - m1x) * (p.X - m1x) + (p.Y - m1y) * (p.Y - m1y))).Sum() / (2.0 * n1);
            double v2 = pts.Select((p, i) => (1 - resp1[i]) * ((p.X - m2x) * (p.X - m2x) + (p.Y - m2y) * (p.Y - m2y))).Sum() / (2.0 * n2);
            s1 = Math.Max(0.35, Math.Sqrt(v1));
            s2 = Math.Max(0.35, Math.Sqrt(v2));
            pi1 = n1 / pts.Length;
            pi2 = 1.0 - pi1;

            snaps.Add(($"Iter {iter} M-Step: Update Params", $"Re-estimate (mu_k, sigma_k); log-likelihood strictly rises to {Fmt(ComputeLogLik(), 1)}.",
                m1x, m1y, s1, m2x, m2y, s2, (double[])resp1.Clone(), ComputeLogLik(), iter));
        }

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(snaps.Count);
        for (int i = 0; i < snaps.Count; i++)
        {
            int idx = i;
            var s = snaps[i];
            int delay = i == snaps.Count - 1 ? 2500 : 850;
            steps.Add((delay, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Expectation-Maximization Algorithm", idx, snaps.Count, s.Title, s.Detail);

                var pPlot = new SKRect(24, 92, 576, 444);
                var pInfo = new SKRect(594, 92, 876, 444);
                RenderHelpers.DrawRoundedPanel(canvas, pPlot, 10f);
                RenderHelpers.DrawRoundedPanel(canvas, pInfo, 10f);

                VisualizerPrimitives.DrawPanelTitle(canvas, pPlot, "2D Gaussian Mixture Fit", $"Iter {s.Iter}/4", RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPanelTitle(canvas, pInfo, "EM Parameters & LL", $"LL = {Fmt(s.LL, 1)}", RenderHelpers.Emerald);

                var vp = new PlotViewport(new SKRect(62, 136, 554, 412), -3.5, 3.5, -3.0, 3.2);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "x1", "x2");

                VisualizerPrimitives.DrawContourRings(canvas, vp, s.M1x, s.M1y, s.S1, s.S1, [1.0, 1.8], RenderHelpers.Cyan);
                VisualizerPrimitives.DrawContourRings(canvas, vp, s.M2x, s.M2y, s.S2, s.S2, [1.0, 1.8], RenderHelpers.Amber);

                var scatter = new List<(double X, double Y, SKColor Color, float Radius, string? Label)>();
                for (int k = 0; k < pts.Length; k++)
                {
                    SKColor col = s.R1[k] >= 0.5 ? RenderHelpers.Cyan : RenderHelpers.Amber;
                    scatter.Add((pts[k].X, pts[k].Y, col, 4.5f, null));
                }
                scatter.Add((s.M1x, s.M1y, RenderHelpers.Emerald, 7f, "mu1"));
                scatter.Add((s.M2x, s.M2y, RenderHelpers.Rose, 7f, "mu2"));
                VisualizerPrimitives.DrawScatterPoints(canvas, vp, scatter);

                VisualizerPrimitives.DrawKeyValueLines(canvas, pInfo, 140f, [
                    ("mu1", $"({Fmt(s.M1x, 2)}, {Fmt(s.M1y, 2)})", RenderHelpers.Cyan),
                    ("sigma1", Fmt(s.S1, 2), RenderHelpers.Cyan),
                    ("mu2", $"({Fmt(s.M2x, 2)}, {Fmt(s.M2y, 2)})", RenderHelpers.Amber),
                    ("sigma2", Fmt(s.S2, 2), RenderHelpers.Amber),
                    ("Log-Likelihood", Fmt(s.LL, 2), RenderHelpers.Emerald),
                    ("Guarantee", "LL monotonically non-decreasing", RenderHelpers.TextMuted)
                ], 34f);

                VisualizerPrimitives.DrawLegendAuto(canvas, [
                    (RenderHelpers.Cyan, "Cluster 1 (gamma >= 0.5)"),
                    (RenderHelpers.Amber, "Cluster 2 (gamma < 0.5)"),
                    (RenderHelpers.Emerald, "Mean mu1"),
                    (RenderHelpers.Rose, "Mean mu2")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 15. Gibbs Sampling
    // =========================================================================
    private static void GenerateGibbsSampling(string outputPath)
    {
        // Bivariate normal (rho = 0.8) with deterministic seeded Box-Muller draws
        const double rho = 0.80;
        double condStd = Math.Sqrt(1.0 - rho * rho);
        var rng = new Random(42);

        double NextNormal()
        {
            double u1 = Math.Max(1e-9, rng.NextDouble());
            double u2 = rng.NextDouble();
            return Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2);
        }

        var path = new List<(double X, double Y, string AxisMove)>();
        double x = -2.2, y = 2.0;
        path.Add((x, y, "Start (-2.2, 2.0)"));

        for (int iter = 0; iter < 9; iter++)
        {
            x = rho * y + condStd * NextNormal();
            path.Add((x, y, $"Draw x | y={Fmt(y, 2)} -> x={Fmt(x, 2)}"));
            y = rho * x + condStd * NextNormal();
            path.Add((x, y, $"Draw y | x={Fmt(x, 2)} -> y={Fmt(y, 2)}"));
        }

        // Group into 10 keyframes (start + 9 updates)
        int[] frameIndices = [0, 1, 2, 3, 4, 6, 8, 11, 14, 18];
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(frameIndices.Length);

        for (int f = 0; f < frameIndices.Length; f++)
        {
            int idx = f;
            int upTo = frameIndices[f];
            int delay = f == frameIndices.Length - 1 ? 2500 : 900;
            steps.Add((delay, (canvas, regular, bold) =>
            {
                var cur = path[upTo];
                string stTitle = upTo == 0 ? "Initialize Markov Chain" : $"Gibbs Transition #{upTo}";
                VisualizerPrimitives.DrawTitleHeader(canvas, "Gibbs Sampling", idx, frameIndices.Length, stTitle,
                    $"Target: N(0, [[1, 0.8], [0.8, 1]]) | {cur.AxisMove}");

                var pPlot = new SKRect(24, 92, 576, 444);
                var pInfo = new SKRect(594, 92, 876, 444);
                RenderHelpers.DrawRoundedPanel(canvas, pPlot, 10f);
                RenderHelpers.DrawRoundedPanel(canvas, pInfo, 10f);

                VisualizerPrimitives.DrawPanelTitle(canvas, pPlot, "Axis-Aligned Conditional Chain", $"Samples: {upTo}", RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPanelTitle(canvas, pInfo, "Conditional Distributions", "rho = 0.80", RenderHelpers.Emerald);

                var vp = new PlotViewport(new SKRect(62, 136, 554, 412), -3.0, 3.0, -3.0, 3.0);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "x", "y");

                // Tilted covariance 1-sigma and 2-sigma ellipses
                foreach (double rScale in new[] { 1.2, 2.2 })
                {
                    var ell = new List<(double X, double Y)>();
                    for (double th = 0; th <= 2 * Math.PI + 0.1; th += 0.15)
                    {
                        double u = rScale * Math.Sqrt(1 + rho) * Math.Cos(th) / Math.Sqrt(2);
                        double v = rScale * Math.Sqrt(1 - rho) * Math.Sin(th) / Math.Sqrt(2);
                        ell.Add((u - v, u + v));
                    }
                    VisualizerPrimitives.DrawPolyline(canvas, vp, ell, VisualizerPrimitives.Slate, 1.4f, closed: true);
                }

                var poly = path.Take(upTo + 1).Select(p => (p.X, p.Y)).ToList();
                if (poly.Count >= 2)
                    VisualizerPrimitives.DrawPolyline(canvas, vp, poly, RenderHelpers.Amber, 2.0f);

                var ptsDraw = path.Take(upTo + 1).Select((p, k) => (p.X, p.Y, k == upTo ? RenderHelpers.Cyan : RenderHelpers.Emerald, k == upTo ? 6f : 3.5f, k == 0 ? "start" : (k == upTo ? "cur" : null))).ToList();
                VisualizerPrimitives.DrawScatterPoints(canvas, vp, ptsDraw);

                double meanX = poly.Average(p => p.X);
                double meanY = poly.Average(p => p.Y);
                VisualizerPrimitives.DrawKeyValueLines(canvas, pInfo, 140f, [
                    ("Rule X|Y", "x ~ N(0.8*y, 0.36)", RenderHelpers.Cyan),
                    ("Rule Y|X", "y ~ N(0.8*x, 0.36)", RenderHelpers.Amber),
                    ("Current (x,y)", $"({Fmt(cur.X, 2)}, {Fmt(cur.Y, 2)})", RenderHelpers.Emerald),
                    ("Sample Mean", $"({Fmt(meanX, 2)}, {Fmt(meanY, 2)})", RenderHelpers.TextPrimary),
                    ("Acceptance", "100% (exact conditionals)", RenderHelpers.Emerald)
                ], 34f);

                VisualizerPrimitives.DrawLegendAuto(canvas, [
                    (RenderHelpers.Amber, "Axis-Aligned Steps"),
                    (RenderHelpers.Cyan, "Current State"),
                    (RenderHelpers.Emerald, "Collected Samples"),
                    (VisualizerPrimitives.Slate, "Target Contours")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 16. Viterbi Algorithm
    // =========================================================================
    private static void GenerateViterbi(string outputPath)
    {
        string[] states = ["Rainy", "Sunny"];
        string[] obsSeq = ["Walk", "Shop", "Clean", "Clean", "Walk"];
        double[] initP = [0.6, 0.4];
        double[,] transP = { { 0.7, 0.3 }, { 0.4, 0.6 } };
        double[,] emitP =
        {
            { 0.1, 0.4, 0.5 }, // Rainy: Walk=0.1, Shop=0.4, Clean=0.5
            { 0.6, 0.3, 0.1 }  // Sunny: Walk=0.6, Shop=0.3, Clean=0.1
        };
        int ObsIdx(string o) => o switch { "Walk" => 0, "Shop" => 1, _ => 2 };

        int T = obsSeq.Length;
        double[,] v = new double[T, 2];
        int[,] bp = new int[T, 2];

        for (int s = 0; s < 2; s++)
            v[0, s] = initP[s] * emitP[s, ObsIdx(obsSeq[0])];

        for (int t = 1; t < T; t++)
        {
            int oi = ObsIdx(obsSeq[t]);
            for (int cur = 0; cur < 2; cur++)
            {
                double bestVal = -1;
                int bestPrev = 0;
                for (int prev = 0; prev < 2; prev++)
                {
                    double cand = v[t - 1, prev] * transP[prev, cur] * emitP[cur, oi];
                    if (cand > bestVal)
                    {
                        bestVal = cand;
                        bestPrev = prev;
                    }
                }
                v[t, cur] = bestVal;
                bp[t, cur] = bestPrev;
            }
        }

        int[] bestPath = new int[T];
        bestPath[T - 1] = v[T - 1, 0] >= v[T - 1, 1] ? 0 : 1;
        for (int t = T - 2; t >= 0; t--)
            bestPath[t] = bp[t + 1, bestPath[t + 1]];

        var frames = new List<(string Title, string Detail, int ActiveT, bool ShowBacktrace)>();
        frames.Add(("HMM Setup & Observations", $"Observations: [{string.Join(", ", obsSeq)}]. States: Rainy, Sunny.", -1, false));
        frames.Add(("t=0 Initialization", $"v[0,Rainy] = {Fmt(v[0, 0], 3)}, v[0,Sunny] = {Fmt(v[0, 1], 3)} for 'Walk'.", 0, false));
        for (int t = 1; t < T; t++)
        {
            frames.Add(($"t={t} Trellis Max-Product ('{obsSeq[t]}')",
                $"Best probs at t={t}: Rainy={Fmt(v[t, 0], 4)} (from {states[bp[t, 0]]}), Sunny={Fmt(v[t, 1], 4)} (from {states[bp[t, 1]]}).",
                t, false));
        }
        frames.Add(("Optimal State Backtrace", $"Most likely hidden sequence: {string.Join(" -> ", bestPath.Select(s => states[s]))}.", T - 1, true));

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(frames.Count);
        for (int f = 0; f < frames.Count; f++)
        {
            int idx = f;
            var fr = frames[f];
            int delay = f == frames.Count - 1 ? 2600 : 950;
            steps.Add((delay, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Viterbi Algorithm", idx, frames.Count, fr.Title, fr.Detail);

                var pTrellis = new SKRect(24, 92, 876, 350);
                var pInfo = new SKRect(24, 366, 876, 444);
                RenderHelpers.DrawRoundedPanel(canvas, pTrellis, 10f);
                RenderHelpers.DrawRoundedPanel(canvas, pInfo, 10f);

                VisualizerPrimitives.DrawPanelTitle(canvas, pTrellis, "2-State HMM Viterbi Trellis",
                    fr.ShowBacktrace ? "Backtrace Complete" : (fr.ActiveT >= 0 ? $"Column t={fr.ActiveT}" : "Ready"), RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPanelTitle(canvas, pInfo, "Survivor Probabilities & Path",
                    fr.ShowBacktrace ? string.Join(" -> ", bestPath.Select(s => states[s][0])) : "Forward DP", RenderHelpers.Emerald);

                var nodes = new List<GraphNode>();
                var edges = new List<GraphEdge>();
                float[] colX = [120f, 290f, 460f, 630f, 800f];
                float[] rowY = [180f, 285f];

                for (int t = 0; t < T; t++)
                {
                    for (int s = 0; s < 2; s++)
                    {
                        bool onPath = fr.ShowBacktrace && bestPath[t] == s;
                        bool active = !fr.ShowBacktrace && t == fr.ActiveT;
                        bool visited = t <= fr.ActiveT;
                        NodeVisState st = onPath
                            ? NodeVisState.Path
                            : (active ? NodeVisState.Active : (visited ? NodeVisState.Visited : NodeVisState.Default));
                        string sub = visited ? Fmt(v[t, s], 4) : obsSeq[t];
                        nodes.Add(new GraphNode($"t{t}s{s}", colX[t], rowY[s], $"{states[s][0]}{t}", sub, st));
                    }
                }

                for (int t = 1; t < T; t++)
                {
                    for (int prev = 0; prev < 2; prev++)
                    {
                        for (int cur = 0; cur < 2; cur++)
                        {
                            int fromIdx = (t - 1) * 2 + prev;
                            int toIdx = t * 2 + cur;
                            bool isSurvivor = t <= fr.ActiveT && bp[t, cur] == prev;
                            bool isOptimal = fr.ShowBacktrace && bestPath[t - 1] == prev && bestPath[t] == cur;
                            EdgeVisState eSt = isOptimal
                                ? EdgeVisState.Path
                                : (isSurvivor ? (t == fr.ActiveT ? EdgeVisState.Active : EdgeVisState.Relaxed) : EdgeVisState.Dashed);
                            edges.Add(new GraphEdge(fromIdx, toIdx, null, eSt, Directed: true));
                        }
                    }
                }

                VisualizerPrimitives.DrawGraph(canvas, pTrellis, nodes, edges, 21f);

                using var obsFont = new SKFont(bold, 11.5f);
                for (int t = 0; t < T; t++)
                {
                    SKColor oc = t == fr.ActiveT ? RenderHelpers.Cyan : RenderHelpers.TextMuted;
                    DrawCenteredText(canvas, $"t={t}: {obsSeq[t]}", colX[t], 140f, obsFont, oc);
                }

                VisualizerPrimitives.DrawKeyValueLines(canvas, pInfo, 408f, [
                    ("Recurrence", "v[t,s] = max_{p} (v[t-1,p] * P(s|p)) * P(obs_t|s)", RenderHelpers.TextPrimary),
                    ("Best Path", fr.ShowBacktrace ? $"{string.Join(" -> ", bestPath.Select(s => states[s]))} (prob={Fmt(Math.Max(v[T - 1, 0], v[T - 1, 1]), 5)})" : "Evaluating trellis columns...", RenderHelpers.Emerald)
                ], 22f);

                VisualizerPrimitives.DrawLegendAuto(canvas, [
                    (RenderHelpers.Cyan, "Active DP Column"),
                    (RenderHelpers.Amber, "Survivor Backpointer"),
                    (RenderHelpers.Emerald, "Optimal Viterbi Path"),
                    (VisualizerPrimitives.Slate, "Pruned Transition")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 17. Apriori Algorithm
    // =========================================================================
    private static void GenerateApriori(string outputPath)
    {
        string[][] txns =
        [
            ["A", "B", "C"],
            ["A", "C", "D"],
            ["B", "C", "E"],
            ["A", "B", "C", "E"],
            ["A", "B", "E"],
            ["B", "C", "E"]
        ];
        const int minSup = 3; // 50% of 6

        int Support(params string[] items) =>
            txns.Count(t => items.All(i => t.Contains(i)));

        var c1 = new[] { "A", "B", "C", "D", "E" }.Select(x => (Itemset: x, Sup: Support(x))).ToList();
        var l1 = c1.Where(x => x.Sup >= minSup).ToList();

        var c2Items = new List<string[]>();
        for (int i = 0; i < l1.Count; i++)
            for (int j = i + 1; j < l1.Count; j++)
                c2Items.Add([l1[i].Itemset, l1[j].Itemset]);
        var c2 = c2Items.Select(arr => (Itemset: string.Join(",", arr), Sup: Support(arr))).ToList();
        var l2 = c2.Where(x => x.Sup >= minSup).ToList();

        // Candidate C3 via join on L2, then downward-closure check
        var c3Cand = new[] { "A,B,C", "A,B,E", "A,C,E", "B,C,E" };
        var l2Set = new HashSet<string>(l2.Select(x => x.Itemset));
        var c3Status = c3Cand.Select(s =>
        {
            var p = s.Split(',');
            bool allSubFreq = l2Set.Contains($"{p[0]},{p[1]}") && l2Set.Contains($"{p[0]},{p[2]}") && l2Set.Contains($"{p[1]},{p[2]}");
            int sup = allSubFreq ? Support(p) : -1;
            return (Itemset: s, AllSubFreq: allSubFreq, Sup: sup);
        }).ToList();

        (string Title, string Detail, int Stage)[] phases =
        [
            ("Transaction Database (N=6)", "Scan 6 baskets over {A,B,C,D,E} with minSupport = 3 (50%).", 0),
            ("Generate C1 (1-Itemsets)", "Count individual item frequencies across all 6 transactions.", 1),
            ("Prune C1 -> L1", "Drop {D} (sup=1 < 3). Frequent L1 = {A, B, C, E}.", 2),
            ("Join L1 x L1 -> C2", "Generate all 6 pairs from frequent L1 items and scan support.", 3),
            ("Prune C2 -> L2", "Drop {A,C} (sup=2), {A,E} (sup=2). Frequent L2 = {A,B}, {B,C}, {B,E}, {C,E}.", 4),
            ("Join & Apriori Prune -> C3", "Downward closure prunes {A,B,C} & {A,B,E} & {A,C,E} before scanning!", 5),
            ("Scan Surviving C3 -> L3", "Only {B,C,E} survives subset check; scan yields sup({B,C,E}) = 3 >= 3.", 6)
        ];

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(phases.Length);
        for (int i = 0; i < phases.Length; i++)
        {
            int idx = i;
            var ph = phases[i];
            int delay = i == phases.Length - 1 ? 2500 : 1000;
            steps.Add((delay, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Apriori Algorithm", idx, phases.Length, ph.Title, ph.Detail);

                var pLeft = new SKRect(24, 92, 354, 444);
                var pRight = new SKRect(374, 92, 876, 444);
                RenderHelpers.DrawRoundedPanel(canvas, pLeft, 10f);
                RenderHelpers.DrawRoundedPanel(canvas, pRight, 10f);

                VisualizerPrimitives.DrawPanelTitle(canvas, pLeft, "Transactions (minSup=3)", "N = 6", RenderHelpers.Amber);
                VisualizerPrimitives.DrawPanelTitle(canvas, pRight, "Candidate & Frequent Itemsets", $"Pass k={(ph.Stage <= 2 ? 1 : (ph.Stage <= 4 ? 2 : 3))}", RenderHelpers.Cyan);

                var txnRows = txns.Select((t, k) => ($"T{k + 1}", "{ " + string.Join(", ", t) + " }", (SKColor?)RenderHelpers.TextPrimary)).ToList();
                txnRows.Add(("", "", null));
                txnRows.Add(("Rule", "Frequent subset closure", RenderHelpers.Amber));
                VisualizerPrimitives.DrawKeyValueLines(canvas, pLeft, 140f, txnRows, 32f);

                var rightRows = new List<(string Label, string Value, SKColor? Color)>();
                if (ph.Stage == 0)
                {
                    rightRows.Add(("Pass 1", "Ready to count 1-itemsets C1", RenderHelpers.Cyan));
                    rightRows.Add(("Threshold", "minSupport = 3 / 6 (50%)", RenderHelpers.Amber));
                }
                else if (ph.Stage is 1 or 2)
                {
                    foreach (var item in c1)
                    {
                        bool keep = item.Sup >= minSup;
                        SKColor col = ph.Stage == 1 ? RenderHelpers.Cyan : (keep ? RenderHelpers.Emerald : RenderHelpers.Rose);
                        rightRows.Add(($"{{{item.Itemset}}}", $"sup = {item.Sup}  {(ph.Stage == 2 ? (keep ? "-> KEEP (L1)" : "-> PRUNE") : "")}", col));
                    }
                }
                else if (ph.Stage is 3 or 4)
                {
                    foreach (var item in c2)
                    {
                        bool keep = item.Sup >= minSup;
                        SKColor col = ph.Stage == 3 ? RenderHelpers.Cyan : (keep ? RenderHelpers.Emerald : RenderHelpers.Rose);
                        rightRows.Add(($"{{{item.Itemset}}}", $"sup = {item.Sup}  {(ph.Stage == 4 ? (keep ? "-> KEEP (L2)" : "-> PRUNE") : "")}", col));
                    }
                }
                else
                {
                    foreach (var item in c3Status)
                    {
                        if (!item.AllSubFreq)
                            rightRows.Add(($"{{{item.Itemset}}}", "PRUNED (infrequent 2-subset)", RenderHelpers.Rose));
                        else if (ph.Stage == 5)
                            rightRows.Add(($"{{{item.Itemset}}}", "SURVIVES subset check -> scan DB", RenderHelpers.Amber));
                        else
                            rightRows.Add(($"{{{item.Itemset}}}", $"sup = {item.Sup} >= 3 -> FREQUENT L3!", RenderHelpers.Emerald));
                    }
                }
                VisualizerPrimitives.DrawKeyValueLines(canvas, pRight, 140f, rightRows, 34f);

                VisualizerPrimitives.DrawLegendAuto(canvas, [
                    (RenderHelpers.Cyan, "Candidate C_k"),
                    (RenderHelpers.Emerald, "Frequent L_k"),
                    (RenderHelpers.Rose, "Pruned (< minSup / Closure)"),
                    (RenderHelpers.Amber, "Survives Subset Check")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 18. Affinity Analysis
    // =========================================================================
    private static void GenerateAffinityAnalysis(string outputPath)
    {
        string[] items = ["Milk", "Bread", "Butter", "Eggs", "Coffee"];
        int[][] baskets =
        [
            [1, 1, 1, 0, 0],
            [1, 1, 0, 1, 0],
            [1, 1, 1, 0, 1],
            [0, 1, 1, 0, 0],
            [1, 0, 0, 1, 1],
            [1, 1, 1, 1, 0],
            [0, 1, 0, 0, 1],
            [1, 1, 1, 0, 0]
        ];
        int N = baskets.Length;
        int m = items.Length;
        int[,] coOccur = new int[m, m];
        for (int b = 0; b < N; b++)
            for (int i = 0; i < m; i++)
                for (int j = 0; j < m; j++)
                    if (baskets[b][i] == 1 && baskets[b][j] == 1)
                        coOccur[i, j]++;

        // Compute top rules X -> Y
        var rules = new List<(string Rule, double Sup, double Conf, double Lift, int I, int J)>();
        for (int i = 0; i < m; i++)
        {
            for (int j = 0; j < m; j++)
            {
                if (i == j) continue;
                double supXY = (double)coOccur[i, j] / N;
                double supX = (double)coOccur[i, i] / N;
                double supY = (double)coOccur[j, j] / N;
                double conf = supXY / supX;
                double lift = conf / supY;
                if (coOccur[i, j] >= 3)
                    rules.Add(($"{items[i]} -> {items[j]}", supXY, conf, lift, i, j));
            }
        }
        var topRules = rules.OrderByDescending(r => r.Lift).ThenByDescending(r => r.Conf).Take(5).ToList();

        (string Title, string Detail, int FocusRuleIdx)[] phases =
        [
            ("Basket Co-Occurrence Matrix", "Count how often pairs of items appear together across 8 baskets.", -1),
            ("Compute Support P(X,Y)", "Support measures overall joint frequency: sup(Milk,Bread) = 5/8 = 0.63.", 0),
            ("Compute Confidence P(Y|X)", $"Rule {topRules[0].Rule}: conf = {Fmt(topRules[0].Conf, 2)} (conditional probability).", 0),
            ("Compute Lift = Conf / P(Y)", $"Lift > 1 signals positive affinity; {topRules[0].Rule} has Lift = {Fmt(topRules[0].Lift, 2)}.", 0),
            ("Evaluate Rule #2", $"{topRules[1].Rule}: sup={Fmt(topRules[1].Sup, 2)}, conf={Fmt(topRules[1].Conf, 2)}, lift={Fmt(topRules[1].Lift, 2)}.", 1),
            ("Evaluate Rule #3", $"{topRules[2].Rule}: sup={Fmt(topRules[2].Sup, 2)}, conf={Fmt(topRules[2].Conf, 2)}, lift={Fmt(topRules[2].Lift, 2)}.", 2),
            ("Ranked Association Rules", "Strongest affinities identified for bundling & recommendations.", 99)
        ];

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(phases.Length);
        for (int p = 0; p < phases.Length; p++)
        {
            int idx = p;
            var ph = phases[p];
            int delay = p == phases.Length - 1 ? 2500 : 950;
            steps.Add((delay, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Affinity Analysis", idx, phases.Length, ph.Title, ph.Detail);

                var pLeft = new SKRect(24, 92, 464, 444);
                var pRight = new SKRect(482, 92, 876, 444);
                RenderHelpers.DrawRoundedPanel(canvas, pLeft, 10f);
                RenderHelpers.DrawRoundedPanel(canvas, pRight, 10f);

                VisualizerPrimitives.DrawPanelTitle(canvas, pLeft, "Co-Occurrence Count Matrix", "N = 8 baskets", RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPanelTitle(canvas, pRight, "Association Rule Metrics", "Lift = P(X,Y)/(P(X)P(Y))", RenderHelpers.Emerald);

                var cells = new string[m, m];
                var fills = new SKColor[m, m];
                (int R, int C)? activeCell = null;
                if (ph.FocusRuleIdx >= 0 && ph.FocusRuleIdx < topRules.Count)
                    activeCell = (topRules[ph.FocusRuleIdx].I, topRules[ph.FocusRuleIdx].J);

                for (int r = 0; r < m; r++)
                {
                    for (int c = 0; c < m; c++)
                    {
                        cells[r, c] = coOccur[r, c].ToString();
                        if (activeCell.HasValue && activeCell.Value == (r, c))
                            fills[r, c] = RenderHelpers.Cyan;
                        else if (r == c)
                            fills[r, c] = WarnFill;
                        else if (coOccur[r, c] >= 4)
                            fills[r, c] = DoneFill;
                        else
                            fills[r, c] = RenderHelpers.NodeDefault;
                    }
                }
                string[] shortHdr = ["Milk", "Brd", "But", "Egg", "Cof"];
                VisualizerPrimitives.DrawMatrixGrid(canvas, new SKRect(34, 134, 454, 430), shortHdr, shortHdr, cells, fills, activeCell);

                var rows = new List<(string Label, string Value, SKColor? Color)>();
                for (int k = 0; k < topRules.Count; k++)
                {
                    var r = topRules[k];
                    bool act = ph.FocusRuleIdx == k;
                    bool show = ph.FocusRuleIdx == 99 || k <= ph.FocusRuleIdx;
                    SKColor col = act ? RenderHelpers.Cyan : (show ? RenderHelpers.Emerald : RenderHelpers.TextMuted);
                    rows.Add((r.Rule, $"sup={Fmt(r.Sup, 2)} conf={Fmt(r.Conf, 2)} lift={Fmt(r.Lift, 2)}", col));
                }
                VisualizerPrimitives.DrawKeyValueLines(canvas, pRight, 144f, rows, 42f);

                VisualizerPrimitives.DrawLegendAuto(canvas, [
                    (RenderHelpers.Cyan, "Evaluated Pair / Rule"),
                    (RenderHelpers.Emerald, "High Affinity (>= 4)"),
                    (RenderHelpers.Amber, "Diagonal Item Support"),
                    (RenderHelpers.NodeDefault, "Low Co-occurrence")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 19. Hough Transform
    // =========================================================================
    private static void GenerateHoughTransform(string outputPath)
    {
        // Edge points along x + y = 8 (theta = 45 deg, rho = 4*sqrt(2) = 5.66) + 1 noise point
        (double X, double Y, bool IsInlier)[] edgePts =
        [
            (1.0, 7.0, true),
            (2.5, 5.5, true),
            (4.0, 4.0, true),
            (5.5, 2.5, true),
            (7.0, 1.0, true),
            (2.0, 1.5, false)
        ];

        // Accumulator grid: theta in [0, 180] step 15, rho in [-4, 10]
        double RhoAt(double x, double y, double thetaDeg)
        {
            double rad = thetaDeg * Math.PI / 180.0;
            return x * Math.Cos(rad) + y * Math.Sin(rad);
        }

        var frames = new List<(string Title, string Detail, int PlottedPts, bool ShowPeak)>();
        frames.Add(("Edge Points in Image Space (x, y)", "5 collinear edge points along x + y = 8 plus 1 outlier.", 0, false));
        for (int k = 1; k <= edgePts.Length; k++)
        {
            var pt = edgePts[k - 1];
            frames.Add(($"Vote Sinusoid for P{k} ({Fmt(pt.X, 1)}, {Fmt(pt.Y, 1)})",
                $"Map (x,y) -> rho = x*cos(theta) + y*sin(theta) across theta in [0, 180] deg.",
                k, false));
        }
        frames.Add(("Accumulator Intersection Peak", "5 curves intersect at (theta* = 45 deg, rho* = 5.66) -> 5 votes!", edgePts.Length, true));
        frames.Add(("Line Reconstructed in Image Space", "Invert peak (45 deg, 5.66) back to x*cos(45)+y*sin(45) = 5.66.", edgePts.Length, true));

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(frames.Count);
        for (int f = 0; f < frames.Count; f++)
        {
            int idx = f;
            var fr = frames[f];
            int delay = f == frames.Count - 1 ? 2500 : 850;
            steps.Add((delay, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Hough Transform", idx, frames.Count, fr.Title, fr.Detail);

                var pImg = new SKRect(24, 92, 424, 444);
                var pHough = new SKRect(444, 92, 876, 444);
                RenderHelpers.DrawRoundedPanel(canvas, pImg, 10f);
                RenderHelpers.DrawRoundedPanel(canvas, pHough, 10f);

                VisualizerPrimitives.DrawPanelTitle(canvas, pImg, "Image Space (x, y)", fr.ShowPeak ? "Detected Line" : "Edge Pixels", RenderHelpers.Amber);
                VisualizerPrimitives.DrawPanelTitle(canvas, pHough, "Hough Parameter Space (theta, rho)", fr.ShowPeak ? "Peak (45, 5.66)" : $"{fr.PlottedPts}/{edgePts.Length} curves", RenderHelpers.Cyan);

                var vpImg = new PlotViewport(new SKRect(58, 136, 404, 412), 0, 9, 0, 9);
                VisualizerPrimitives.DrawPlotAxes(canvas, vpImg, "x", "y");

                if (fr.ShowPeak)
                    VisualizerPrimitives.DrawPolyline(canvas, vpImg, [(0, 8), (8, 0)], RenderHelpers.Emerald, 3.0f);

                var imgPts = new List<(double X, double Y, SKColor Color, float Radius, string? Label)>();
                for (int i = 0; i < edgePts.Length; i++)
                {
                    SKColor col = (i == fr.PlottedPts - 1 && !fr.ShowPeak)
                        ? RenderHelpers.Cyan
                        : (edgePts[i].IsInlier ? RenderHelpers.Amber : RenderHelpers.Rose);
                    imgPts.Add((edgePts[i].X, edgePts[i].Y, col, 5.5f, $"P{i + 1}"));
                }
                VisualizerPrimitives.DrawScatterPoints(canvas, vpImg, imgPts);

                var vpHough = new PlotViewport(new SKRect(482, 136, 856, 412), 0, 180, -7, 10);
                VisualizerPrimitives.DrawPlotAxes(canvas, vpHough, "theta (deg)", "rho");

                for (int i = 0; i < fr.PlottedPts; i++)
                {
                    var curve = new List<(double X, double Y)>();
                    for (double th = 0; th <= 180; th += 3)
                        curve.Add((th, RhoAt(edgePts[i].X, edgePts[i].Y, th)));
                    SKColor col = (i == fr.PlottedPts - 1 && !fr.ShowPeak)
                        ? RenderHelpers.Cyan
                        : (edgePts[i].IsInlier ? RenderHelpers.Amber : RenderHelpers.Rose);
                    VisualizerPrimitives.DrawCurve(canvas, vpHough, curve, col, (i == fr.PlottedPts - 1 && !fr.ShowPeak) ? 2.8f : 1.7f);
                }

                if (fr.ShowPeak)
                    VisualizerPrimitives.DrawScatterPoints(canvas, vpHough, [(45.0, 5.657, RenderHelpers.Emerald, 7f, "5 votes")]);

                VisualizerPrimitives.DrawLegendAuto(canvas, [
                    (RenderHelpers.Amber, "Collinear Edge Points"),
                    (RenderHelpers.Rose, "Outlier Point"),
                    (RenderHelpers.Cyan, "Active Sinusoid"),
                    (RenderHelpers.Emerald, "Accumulator Peak / Line")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 20. Otsu's Method
    // =========================================================================
    private static void GenerateOtsu(string outputPath)
    {
        int[] hist = [4, 10, 19, 25, 16, 7, 3, 2, 2, 4, 10, 18, 26, 20, 11, 5];
        int N = hist.Length;
        double total = hist.Sum();

        double[] varB = new double[N];
        int bestT = 0;
        double bestVar = -1;

        for (int t = 0; t < N - 1; t++)
        {
            double w0 = 0, w1 = 0, s0 = 0, s1 = 0;
            for (int i = 0; i <= t; i++) { w0 += hist[i]; s0 += i * hist[i]; }
            for (int i = t + 1; i < N; i++) { w1 += hist[i]; s1 += i * hist[i]; }
            if (w0 == 0 || w1 == 0) continue;
            double mu0 = s0 / w0;
            double mu1 = s1 / w1;
            double vb = (w0 / total) * (w1 / total) * (mu0 - mu1) * (mu0 - mu1);
            varB[t] = vb;
            if (vb > bestVar)
            {
                bestVar = vb;
                bestT = t;
            }
        }

        int[] sweepTs = [1, 3, 5, 7, 8, 10, 12, bestT];
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(sweepTs.Length);

        for (int s = 0; s < sweepTs.Length; s++)
        {
            int idx = s;
            int t = sweepTs[s];
            bool isFinal = s == sweepTs.Length - 1;
            int delay = isFinal ? 2500 : 850;
            steps.Add((delay, (canvas, regular, bold) =>
            {
                string title = isFinal ? $"Optimal Otsu Threshold t* = {bestT}" : $"Test Threshold t = {t}";
                string detail = $"Between-class variance sigma_B^2({t}) = {Fmt(varB[t], 2)} (global max {Fmt(bestVar, 2)} at t*={bestT}).";
                VisualizerPrimitives.DrawTitleHeader(canvas, "Otsu's Method", idx, sweepTs.Length, title, detail);

                var pHist = new SKRect(24, 92, 464, 444);
                var pVar = new SKRect(482, 92, 876, 444);
                RenderHelpers.DrawRoundedPanel(canvas, pHist, 10f);
                RenderHelpers.DrawRoundedPanel(canvas, pVar, 10f);

                VisualizerPrimitives.DrawPanelTitle(canvas, pHist, "Bimodal Intensity Histogram (0..15)", $"Split t={t}", RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPanelTitle(canvas, pVar, "Between-Class Variance sigma_B^2(t)", $"Max={Fmt(bestVar, 1)}", RenderHelpers.Emerald);

                var barStates = new BarCellState[N];
                for (int i = 0; i < N; i++)
                    barStates[i] = i <= t ? BarCellState.Pivot : BarCellState.Active;
                VisualizerPrimitives.DrawBarArray(canvas, new SKRect(34, 130, 454, 434), hist, 28, barStates, splitAfterIdx: t);

                var vp = new PlotViewport(new SKRect(516, 138, 856, 412), 0, 14, 0, bestVar * 1.15);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "threshold t", "sigma_B^2");

                var curvePts = Enumerable.Range(0, N - 1).Select(k => ((double)k, varB[k])).ToList();
                VisualizerPrimitives.DrawCurve(canvas, vp, curvePts, RenderHelpers.Emerald, 2.4f);
                VisualizerPrimitives.DrawPolyline(canvas, vp, [(t, 0), (t, varB[t])], RenderHelpers.Rose, 2.0f);
                VisualizerPrimitives.DrawScatterPoints(canvas, vp, [(t, varB[t], isFinal ? RenderHelpers.Emerald : RenderHelpers.Rose, 6f, $"t={t}")]);

                VisualizerPrimitives.DrawLegendAuto(canvas, [
                    (RenderHelpers.Cyan, "Background Class (<= t)"),
                    (RenderHelpers.Amber, "Foreground Class (> t)"),
                    (RenderHelpers.Emerald, "sigma_B^2(t) Curve"),
                    (RenderHelpers.Rose, "Evaluated Threshold")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 21. Balanced Histogram Thresholding
    // =========================================================================
    private static void GenerateBalancedHistogram(string outputPath)
    {
        int[] hist = [3, 9, 18, 24, 16, 7, 3, 2, 2, 4, 10, 18, 25, 19, 10, 4];
        int N = hist.Length;

        int lo = 0, hi = N - 1;
        var snaps = new List<(int Lo, int Hi, int Mid, int WLeft, int WRight, string Action)>();

        while (lo < hi)
        {
            int mid = (lo + hi) / 2;
            int wL = 0, wR = 0;
            for (int i = lo; i <= mid; i++) wL += hist[i];
            for (int i = mid + 1; i <= hi; i++) wR += hist[i];
            string act = wR > wL ? $"W_R ({wR}) > W_L ({wL}) -> trim right (hi={hi - 1})" : $"W_L ({wL}) >= W_R ({wR}) -> trim left (lo={lo + 1})";
            snaps.Add((lo, hi, mid, wL, wR, act));
            if (wR > wL) hi--;
            else lo++;
        }
        snaps.Add((lo, hi, lo, 0, 0, $"Converged at balanced threshold t* = {lo}!"));

        // Sample ~9 frames evenly plus final
        int[] pick = [0, 2, 4, 6, 8, 10, 12, 14, snaps.Count - 1];
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(pick.Length);

        for (int p = 0; p < pick.Length; p++)
        {
            int idx = p;
            int sIdx = Math.Clamp(pick[p], 0, snaps.Count - 1);
            var sn = snaps[sIdx];
            bool done = sIdx == snaps.Count - 1;
            int delay = done ? 2500 : 850;
            steps.Add((delay, (canvas, regular, bold) =>
            {
                string stTitle = done ? $"Balanced Threshold Found: t* = {sn.Lo}" : $"Trim Heavier Side [{sn.Lo}..{sn.Hi}]";
                VisualizerPrimitives.DrawTitleHeader(canvas, "Balanced Histogram Thresholding", idx, pick.Length, stTitle, sn.Action);

                var pHist = new SKRect(24, 92, 608, 444);
                var pBal = new SKRect(626, 92, 876, 444);
                RenderHelpers.DrawRoundedPanel(canvas, pHist, 10f);
                RenderHelpers.DrawRoundedPanel(canvas, pBal, 10f);

                VisualizerPrimitives.DrawPanelTitle(canvas, pHist, "Iterative Tail-Trimming Bracket", $"mid = {sn.Mid}", RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPanelTitle(canvas, pBal, "Scale Balance Weights", done ? "Converged" : "Balancing", RenderHelpers.Amber);

                var states = new BarCellState[N];
                for (int i = 0; i < N; i++)
                {
                    if (done && i == sn.Lo) states[i] = BarCellState.Sorted;
                    else if (i < sn.Lo || i > sn.Hi) states[i] = BarCellState.Default;
                    else if (i <= sn.Mid) states[i] = BarCellState.Pivot;
                    else states[i] = BarCellState.Active;
                }
                VisualizerPrimitives.DrawBarArray(canvas, new SKRect(34, 134, 598, 434), hist, 28, states,
                    activeBracket: (sn.Lo, sn.Hi), splitAfterIdx: done ? null : (int?)sn.Mid);

                VisualizerPrimitives.DrawKeyValueLines(canvas, pBal, 144f, [
                    ("Active Range", $"[{sn.Lo} .. {sn.Hi}]", RenderHelpers.TextPrimary),
                    ("Pivot Midpoint", sn.Mid.ToString(), RenderHelpers.Cyan),
                    ("Left Weight W_L", sn.WLeft.ToString(), RenderHelpers.Cyan),
                    ("Right Weight W_R", sn.WRight.ToString(), RenderHelpers.Amber),
                    ("Trimmed Bins", $"{sn.Lo + (N - 1 - sn.Hi)} / {N - 1}", RenderHelpers.TextMuted),
                    ("Threshold", done ? $"t* = {sn.Lo}" : "iterating...", done ? RenderHelpers.Emerald : RenderHelpers.TextMuted)
                ], 34f);

                VisualizerPrimitives.DrawLegendAuto(canvas, [
                    (RenderHelpers.Cyan, "Left Pan [lo..mid]"),
                    (RenderHelpers.Amber, "Right Pan [mid+1..hi]"),
                    (RenderHelpers.Emerald, "Final Threshold t*"),
                    (RenderHelpers.NodeDefault, "Trimmed Out")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 22. Flood Fill
    // =========================================================================
    private static void GenerateFloodFill(string outputPath)
    {
        const int R = 9, C = 12;
        int[,] grid =
        {
            {1,1,1,1,1,1,1,1,1,1,1,1},
            {1,0,0,0,1,0,0,0,0,0,0,1},
            {1,0,0,0,1,0,0,1,1,0,0,1},
            {1,0,0,0,0,0,0,1,0,0,0,1},
            {1,0,0,0,0,0,0,0,0,0,0,1},
            {1,0,0,1,1,0,0,0,0,1,0,1},
            {1,0,0,0,0,0,0,0,0,1,0,1},
            {1,0,0,0,0,0,1,0,0,0,0,1},
            {1,1,1,1,1,1,1,1,1,1,1,1}
        };

        int[,] dist = new int[R, C];
        for (int r = 0; r < R; r++)
            for (int c = 0; c < C; c++)
                dist[r, c] = -1;

        var q = new Queue<(int r, int c)>();
        dist[4, 5] = 0;
        q.Enqueue((4, 5));
        int[] dr = [-1, 1, 0, 0];
        int[] dc = [0, 0, -1, 1];
        int maxDist = 0;

        while (q.Count > 0)
        {
            var (r, c) = q.Dequeue();
            maxDist = Math.Max(maxDist, dist[r, c]);
            for (int d = 0; d < 4; d++)
            {
                int nr = r + dr[d], nc = c + dc[d];
                if (nr >= 0 && nr < R && nc >= 0 && nc < C && grid[nr, nc] == 0 && dist[nr, nc] == -1)
                {
                    dist[nr, nc] = dist[r, c] + 1;
                    q.Enqueue((nr, nc));
                }
            }
        }

        int[] waveStops = [-1, 0, 1, 2, 3, 4, 5, 6, maxDist];
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(waveStops.Length);

        for (int s = 0; s < waveStops.Length; s++)
        {
            int idx = s;
            int wave = waveStops[s];
            bool done = s == waveStops.Length - 1;
            int delay = done ? 2500 : 800;
            steps.Add((delay, (canvas, regular, bold) =>
            {
                int filledCount = 0, frontierCount = 0;
                for (int r = 0; r < R; r++)
                    for (int c = 0; c < C; c++)
                    {
                        if (dist[r, c] >= 0 && dist[r, c] < wave) filledCount++;
                        else if (dist[r, c] == wave) frontierCount++;
                    }
                if (done) { filledCount += frontierCount; frontierCount = 0; }

                string title = wave < 0 ? "Seed Pixel at (4, 5)" : (done ? "Region Flood Fill Complete" : $"4-Connected BFS Wave d = {wave}");
                string detail = wave < 0
                    ? "Target interior cells = 0, boundary walls = 1. Enqueue seed (4,5)."
                    : $"Filled: {filledCount} cells | Active BFS frontier: {frontierCount} cells.";

                VisualizerPrimitives.DrawTitleHeader(canvas, "Flood Fill", idx, waveStops.Length, title, detail);

                var pGrid = new SKRect(24, 92, 626, 444);
                var pInfo = new SKRect(644, 92, 876, 444);
                RenderHelpers.DrawRoundedPanel(canvas, pGrid, 10f);
                RenderHelpers.DrawRoundedPanel(canvas, pInfo, 10f);

                VisualizerPrimitives.DrawPanelTitle(canvas, pGrid, "9x12 Pixel Grid (4-Neighbor BFS)", $"Wave {Math.Max(0, wave)}/{maxDist}", RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPanelTitle(canvas, pInfo, "BFS Queue Metrics", $"{filledCount} filled", RenderHelpers.Emerald);

                var colors = new SKColor[R, C];
                var texts = new string?[R, C];
                for (int r = 0; r < R; r++)
                {
                    for (int c = 0; c < C; c++)
                    {
                        if (grid[r, c] == 1)
                        {
                            colors[r, c] = RenderHelpers.NodeDefault;
                            texts[r, c] = "#";
                        }
                        else if (r == 4 && c == 5 && wave < 0)
                        {
                            colors[r, c] = RenderHelpers.Amber;
                            texts[r, c] = "S";
                        }
                        else if (dist[r, c] >= 0 && (done ? dist[r, c] <= wave : dist[r, c] < wave))
                        {
                            colors[r, c] = RenderHelpers.Emerald;
                            texts[r, c] = dist[r, c].ToString();
                        }
                        else if (!done && dist[r, c] == wave)
                        {
                            colors[r, c] = RenderHelpers.Cyan;
                            texts[r, c] = dist[r, c].ToString();
                        }
                        else
                        {
                            colors[r, c] = DarkFill;
                            texts[r, c] = "";
                        }
                    }
                }
                VisualizerPrimitives.DrawPixelGrid(canvas, new SKRect(42, 134, 608, 428), R, C, colors, texts);

                VisualizerPrimitives.DrawKeyValueLines(canvas, pInfo, 144f, [
                    ("Seed", "(row=4, col=5)", RenderHelpers.Amber),
                    ("Connectivity", "4-way (N, S, E, W)", RenderHelpers.TextPrimary),
                    ("Wave Distance", wave < 0 ? "init" : wave.ToString(), RenderHelpers.Cyan),
                    ("Frontier Size", frontierCount.ToString(), RenderHelpers.Cyan),
                    ("Total Filled", filledCount.ToString(), RenderHelpers.Emerald),
                    ("Time / Space", "O(R*C) visits", RenderHelpers.TextMuted)
                ], 34f);

                VisualizerPrimitives.DrawLegendAuto(canvas, [
                    (RenderHelpers.Cyan, "Active BFS Frontier"),
                    (RenderHelpers.Emerald, "Filled Region"),
                    (RenderHelpers.NodeDefault, "Boundary Wall"),
                    (DarkFill, "Unvisited Interior")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 23. Viola-Jones Object Detection Framework
    // =========================================================================
    private static void GenerateViolaJones(string outputPath)
    {
        // 6x6 grayscale patch (bright forehead/cheeks, dark eye band in row 2)
        int[,] img =
        {
            { 8, 8, 9, 9, 8, 8 },
            { 7, 2, 2, 2, 2, 7 }, // dark eye band
            { 8, 7, 8, 8, 7, 8 }, // bright cheek/nose bridge
            { 8, 8, 7, 7, 8, 8 },
            { 7, 6, 4, 4, 6, 7 },
            { 7, 7, 7, 7, 7, 7 }
        };

        int[,] ii = new int[6, 6];
        for (int r = 0; r < 6; r++)
        {
            int rowSum = 0;
            for (int c = 0; c < 6; c++)
            {
                rowSum += img[r, c];
                ii[r, c] = rowSum + (r > 0 ? ii[r - 1, c] : 0);
            }
        }

        int RectSum(int r1, int c1, int r2, int c2)
        {
            int D = ii[r2, c2];
            int B = r1 > 0 ? ii[r1 - 1, c2] : 0;
            int C = c1 > 0 ? ii[r2, c1 - 1] : 0;
            int A = (r1 > 0 && c1 > 0) ? ii[r1 - 1, c1 - 1] : 0;
            return D - B - C + A;
        }

        int eyeSum = RectSum(1, 1, 1, 4);    // 2+2+2+2 = 8
        int cheekSum = RectSum(2, 1, 2, 4);  // 7+8+8+7 = 30
        int haarScore = cheekSum - eyeSum;   // +22 strong eye-cheek contrast

        (string Title, string Detail, int Stage)[] phases =
        [
            ("Input 6x6 Detection Window", "Raw pixel intensities: dark eye row (r=1) above bright cheek row (r=2).", 0),
            ("Build Integral Image II(y,x)", "Prefix sum II(y,x) = sum of pixels above and left in one pass.", 1),
            ("O(1) Rectangle Sum via 4 Corners", $"Cheek region [r=2, c=1..4]: II(2,4)-II(1,4)-II(2,0)+II(1,0) = {cheekSum}.", 2),
            ("Haar-Like Edge Feature Score", $"Feature = Cheek({cheekSum}) - Eye({eyeSum}) = +{haarScore} (> threshold 12).", 3),
            ("Cascade Stage 1 (2 Features)", "Background patches rejected immediately; face candidate passes Stage 1.", 4),
            ("Cascade Stage 2 (5 Features)", "Nose-bridge and mouth Haar weak classifiers vote via AdaBoost.", 5),
            ("Cascade Stage 3: Face Detected!", "Only ~0.1% windows survive all stages -> real-time detection.", 6)
        ];

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(phases.Length);
        for (int i = 0; i < phases.Length; i++)
        {
            int idx = i;
            var ph = phases[i];
            int delay = i == phases.Length - 1 ? 2500 : 950;
            steps.Add((delay, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Viola-Jones Object Detection Framework", idx, phases.Length, ph.Title, ph.Detail);

                var pLeft = new SKRect(24, 92, 434, 336);
                var pRight = new SKRect(454, 92, 876, 336);
                var pPipe = new SKRect(24, 350, 876, 444);
                RenderHelpers.DrawRoundedPanel(canvas, pLeft, 10f);
                RenderHelpers.DrawRoundedPanel(canvas, pRight, 10f);
                RenderHelpers.DrawRoundedPanel(canvas, pPipe, 10f);

                VisualizerPrimitives.DrawPanelTitle(canvas, pLeft, ph.Stage == 0 ? "Intensity Patch I[r,c]" : "Integral Image II[r,c]", "6x6 Window", RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPanelTitle(canvas, pRight, "Haar Feature Evaluation", ph.Stage >= 3 ? $"Score = +{haarScore}" : "O(1) Lookup", RenderHelpers.Amber);

                var cells = new string[6, 6];
                var fills = new SKColor[6, 6];
                for (int r = 0; r < 6; r++)
                {
                    for (int c = 0; c < 6; c++)
                    {
                        cells[r, c] = (ph.Stage == 0 ? img[r, c] : ii[r, c]).ToString();
                        if (ph.Stage >= 2 && r == 2 && c is >= 1 and <= 4)
                            fills[r, c] = DoneFill;
                        else if (ph.Stage >= 3 && r == 1 && c is >= 1 and <= 4)
                            fills[r, c] = RejectFill;
                        else if (ph.Stage == 2 && ((r == 2 && c == 4) || (r == 1 && c == 4) || (r == 2 && c == 0) || (r == 1 && c == 0)))
                            fills[r, c] = RenderHelpers.Cyan;
                        else
                            fills[r, c] = RenderHelpers.NodeDefault;
                    }
                }
                string[] hdr = ["0", "1", "2", "3", "4", "5"];
                VisualizerPrimitives.DrawMatrixGrid(canvas, pLeft, hdr, hdr, cells, fills);

                VisualizerPrimitives.DrawKeyValueLines(canvas, pRight, 134f, [
                    ("Integral Formula", "Sum(r1..r2,c1..c2) = D - B - C + A", RenderHelpers.Cyan),
                    ("Eye Strip (dark)", $"Sum = {eyeSum}", RenderHelpers.Rose),
                    ("Cheek Strip (light)", $"Sum = {cheekSum}", RenderHelpers.Emerald),
                    ("2-Rect Haar Score", ph.Stage >= 3 ? $"+{haarScore} >= +12 (PASS)" : "computing...", RenderHelpers.Amber)
                ], 34f);

                VisualizerPrimitives.DrawPanelTitle(canvas, pPipe, "Attentional Cascade Classifier", "Early Rejection", RenderHelpers.Emerald);
                VisualizerPrimitives.DrawPipelineFlow(canvas, pPipe, [
                    ("Integral Img", "O(1) sums", ph.Stage is 1 or 2, ph.Stage > 2),
                    ("Stage 1 (2 feat)", "50% reject", ph.Stage == 4, ph.Stage > 4),
                    ("Stage 2 (5 feat)", "95% reject", ph.Stage == 5, ph.Stage > 5),
                    ("Face Output", ph.Stage == 6 ? "DETECTED" : "verify", ph.Stage == 6, ph.Stage == 6)
                ]);

                VisualizerPrimitives.DrawLegendAuto(canvas, [
                    (RenderHelpers.Cyan, "Integral Corner / Active"),
                    (RenderHelpers.Emerald, "Bright Haar Region / Pass"),
                    (RenderHelpers.Rose, "Dark Haar Region"),
                    (RenderHelpers.Amber, "Cascade Stage")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 24. Lucas-Kanade Method
    // =========================================================================
    private static void GenerateLucasKanade(string outputPath)
    {
        // Smooth 5x5 corner template I0(x,y) shifted by true motion (dx=1.0, dy=-0.6)
        static double SampleImage(double x, double y) =>
            50.0 * Math.Exp(-((x - 2.0) * (x - 2.0) + (y - 2.0) * (y - 2.0)) / 3.2) + 12.0 * x + 8.0 * y;

        const double trueDx = 1.1, trueDy = -0.7;
        const int S = 5;
        double[,] I0 = new double[S, S];
        double[,] I1 = new double[S, S];
        double[,] Ix = new double[S, S];
        double[,] Iy = new double[S, S];
        double[,] It = new double[S, S];

        for (int r = 0; r < S; r++)
        {
            for (int c = 0; c < S; c++)
            {
                I0[r, c] = SampleImage(c, r);
                I1[r, c] = SampleImage(c - trueDx, r - trueDy);
                Ix[r, c] = (SampleImage(c + 0.5, r) - SampleImage(c - 0.5, r));
                Iy[r, c] = (SampleImage(c, r + 0.5) - SampleImage(c, r - 0.5));
                It[r, c] = I1[r, c] - I0[r, c];
            }
        }

        // Solve structure tensor A^T A [u, v]^T = -A^T It over inner 3x3 window
        double sxx = 0, syy = 0, sxy = 0, sxt = 0, syt = 0;
        for (int r = 1; r <= 3; r++)
        {
            for (int c = 1; c <= 3; c++)
            {
                sxx += Ix[r, c] * Ix[r, c];
                syy += Iy[r, c] * Iy[r, c];
                sxy += Ix[r, c] * Iy[r, c];
                sxt += Ix[r, c] * It[r, c];
                syt += Iy[r, c] * It[r, c];
            }
        }
        double det = sxx * syy - sxy * sxy;
        double u1 = -(syy * sxt - sxy * syt) / det;
        double v1 = -(-sxy * sxt + sxx * syt) / det;

        (string Title, string Detail, int Stage, double CurU, double CurV)[] phases =
        [
            ("Frame I(t) Textured Corner Patch", "Assume brightness constancy I(x+u, y+v, t+1) = I(x, y, t) on 5x5 patch.", 0, 0, 0),
            ("Frame I(t+1) Shifted Patch", $"Patch shifted by true displacement (dx={Fmt(trueDx, 1)}, dy={Fmt(trueDy, 1)}).", 1, 0, 0),
            ("Spatial Gradients (Ix, Iy)", "Compute finite differences Ix, Iy across patch to avoid aperture problem.", 2, 0, 0),
            ("Temporal Difference It = I1 - I0", "Measure per-pixel intensity change It between consecutive frames.", 3, 0, 0),
            ("Build Structure Tensor A^T A", $"M = [[{Fmt(sxx, 0)}, {Fmt(sxy, 0)}], [{Fmt(sxy, 0)}, {Fmt(syy, 0)}]] (det > 0 => invertible corner).", 4, 0, 0),
            ("Least-Squares Optical Flow (u, v)", $"Solve (A^T A)[u,v]^T = -A^T It => u={Fmt(u1, 2)}, v={Fmt(v1, 2)}.", 5, u1, v1),
            ("Iterative Gauss-Newton Refinement", $"Warp & refine residual error -> flow ({Fmt(trueDx, 2)}, {Fmt(trueDy, 2)}) converges!", 6, trueDx, trueDy)
        ];

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(phases.Length);
        for (int i = 0; i < phases.Length; i++)
        {
            int idx = i;
            var ph = phases[i];
            int delay = i == phases.Length - 1 ? 2500 : 950;
            Action<SKCanvas, SKTypeface, SKTypeface> draw = (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Lucas-Kanade Method", idx, phases.Length, ph.Title, ph.Detail);

                var pPatch = new SKRect(24, 92, 434, 444);
                var pMath = new SKRect(454, 92, 876, 444);
                RenderHelpers.DrawRoundedPanel(canvas, pPatch, 10f);
                RenderHelpers.DrawRoundedPanel(canvas, pMath, 10f);

                VisualizerPrimitives.DrawPanelTitle(canvas, pPatch, ph.Stage == 3 ? "Temporal Diff It" : "5x5 Intensity Patch", ph.Stage >= 5 ? $"Flow ({Fmt(ph.CurU, 2)}, {Fmt(ph.CurV, 2)})" : "Window", RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPanelTitle(canvas, pMath, "Linear Optical Flow System", "Ix*u + Iy*v + It = 0", RenderHelpers.Emerald);

                var colors = new SKColor[S, S];
                var texts = new string?[S, S];
                for (int r = 0; r < S; r++)
                {
                    for (int c = 0; c < S; c++)
                    {
                        double val = ph.Stage switch
                        {
                            0 => I0[r, c],
                            3 => It[r, c],
                            _ => I1[r, c]
                        };
                        texts[r, c] = Fmt(val, 0);
                        byte intensity = (byte)Math.Clamp(Math.Abs(val) * 2.1, 30, 225);
                        colors[r, c] = ph.Stage == 3
                            ? (val >= 0 ? new SKColor(20, intensity, 120) : new SKColor(intensity, 40, 80))
                            : new SKColor((byte)(intensity / 3), intensity, (byte)Math.Min(255, intensity + 30));
                    }
                }
                var gridRect = new SKRect(56, 136, 402, 422);
                VisualizerPrimitives.DrawPixelGrid(canvas, gridRect, S, S, colors, texts);

                // Overlay flow vector on patch center
                if (ph.Stage >= 5)
                {
                    float cx = gridRect.MidX;
                    float cy = gridRect.MidY;
                    float vx = (float)(ph.CurU * 45.0);
                    float vy = (float)(ph.CurV * 45.0);
                    using var vPaint = new SKPaint { Color = RenderHelpers.Amber, StrokeWidth = 3.5f, IsAntialias = true, StrokeCap = SKStrokeCap.Round };
                    using var tipPaint = new SKPaint { Color = RenderHelpers.Emerald, IsAntialias = true };
                    canvas.DrawLine(cx, cy, cx + vx, cy + vy, vPaint);
                    canvas.DrawCircle(cx + vx, cy + vy, 5f, tipPaint);
                }

                VisualizerPrimitives.DrawKeyValueLines(canvas, pMath, 144f, [
                    ("Constancy Eq", "Ix * u + Iy * v = -It", RenderHelpers.TextPrimary),
                    ("sum(Ix^2), sum(Iy^2)", $"{Fmt(sxx, 1)},  {Fmt(syy, 1)}", RenderHelpers.Cyan),
                    ("sum(Ix*Iy)", Fmt(sxy, 1), RenderHelpers.Cyan),
                    ("Det(A^T A)", $"{Fmt(det, 0)} (well-conditioned corner)", RenderHelpers.Emerald),
                    ("Estimated (u, v)", ph.Stage >= 5 ? $"({Fmt(ph.CurU, 2)}, {Fmt(ph.CurV, 2)}) px" : "awaiting solve", ph.Stage >= 5 ? RenderHelpers.Amber : RenderHelpers.TextMuted),
                    ("True Shift", $"({Fmt(trueDx, 2)}, {Fmt(trueDy, 2)}) px", RenderHelpers.Emerald)
                ], 36f);

                VisualizerPrimitives.DrawLegendAuto(canvas, [
                    (RenderHelpers.Cyan, "Pixel Intensity / Tensor"),
                    (RenderHelpers.Amber, "Solved Flow Vector (u, v)"),
                    (RenderHelpers.Emerald, "Converged Endpoint"),
                    (RenderHelpers.Rose, "Negative It")
                ]);
            };
            steps.Add((delay, draw));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 25. Iterative Closest Point
    // =========================================================================
    private static void GenerateIcp(string outputPath)
    {
        (double X, double Y)[] Q =
        [
            (-2.0, -1.5), (-1.0, -1.5), (0.0, -1.5), (1.0, -1.5),
            (1.0, -0.5), (1.0, 0.5), (1.0, 1.5)
        ];

        // Start source P rotated by 48 deg and translated by (-1.4, 1.8)
        double initAng = 48.0 * Math.PI / 180.0;
        var P = Q.Select(q => (
            X: q.X * Math.Cos(initAng) - q.Y * Math.Sin(initAng) - 1.4,
            Y: q.X * Math.Sin(initAng) + q.Y * Math.Cos(initAng) + 1.8
        )).ToArray();

        int[] FindCorrespondences((double X, double Y)[] src)
        {
            int[] corr = new int[src.Length];
            for (int i = 0; i < src.Length; i++)
            {
                double bestD = double.MaxValue;
                int bestJ = 0;
                for (int j = 0; j < Q.Length; j++)
                {
                    double d = (src[i].X - Q[j].X) * (src[i].X - Q[j].X) + (src[i].Y - Q[j].Y) * (src[i].Y - Q[j].Y);
                    if (d < bestD) { bestD = d; bestJ = j; }
                }
                corr[i] = bestJ;
            }
            return corr;
        }

        double ComputeRmse((double X, double Y)[] src, int[] corr)
        {
            double s = 0;
            for (int i = 0; i < src.Length; i++)
            {
                double dx = src[i].X - Q[corr[i]].X;
                double dy = src[i].Y - Q[corr[i]].Y;
                s += dx * dx + dy * dy;
            }
            return Math.Sqrt(s / src.Length);
        }

        var snaps = new List<(string Title, string Detail, (double X, double Y)[] P, int[] Corr, bool ShowCorr, double Rmse, int Iter)>();
        var curP = ((double X, double Y)[])P.Clone();
        var initCorr = FindCorrespondences(curP);
        snaps.Add(("Initial Misaligned Clouds P & Q", $"Source cloud P rotated/shifted away from target Q. RMSE = {Fmt(ComputeRmse(curP, initCorr), 2)}.",
            ((double X, double Y)[])curP.Clone(), initCorr, false, ComputeRmse(curP, initCorr), 0));

        for (int iter = 1; iter <= 4; iter++)
        {
            int[] corr = FindCorrespondences(curP);
            double rmseBefore = ComputeRmse(curP, corr);
            snaps.Add(($"Iter {iter}: Nearest-Neighbor Match", $"Pair each point p_i in P with closest q_j in Q (RMSE = {Fmt(rmseBefore, 2)}).",
                ((double X, double Y)[])curP.Clone(), corr, true, rmseBefore, iter));

            // 2D Kabsch / SVD rigid alignment
            double mxP = curP.Average(p => p.X), myP = curP.Average(p => p.Y);
            double mxQ = corr.Average(j => Q[j].X), myQ = corr.Average(j => Q[j].Y);
            double num = 0, den = 0;
            for (int i = 0; i < curP.Length; i++)
            {
                double px = curP[i].X - mxP, py = curP[i].Y - myP;
                double qx = Q[corr[i]].X - mxQ, qy = Q[corr[i]].Y - myQ;
                num += px * qy - py * qx;
                den += px * qx + py * qy;
            }
            double ang = Math.Atan2(num, den);
            double cosA = Math.Cos(ang), sinA = Math.Sin(ang);
            for (int i = 0; i < curP.Length; i++)
            {
                double px = curP[i].X - mxP, py = curP[i].Y - myP;
                curP[i] = (px * cosA - py * sinA + mxQ, px * sinA + py * cosA + myQ);
            }
            double rmseAfter = ComputeRmse(curP, FindCorrespondences(curP));
            snaps.Add(($"Iter {iter}: SVD Rigid Transform", $"Rotate by {Fmt(ang * 180 / Math.PI, 1)} deg & align centroids -> RMSE = {Fmt(rmseAfter, 3)}.",
                ((double X, double Y)[])curP.Clone(), FindCorrespondences(curP), false, rmseAfter, iter));
        }

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(snaps.Count);
        for (int i = 0; i < snaps.Count; i++)
        {
            int idx = i;
            var s = snaps[i];
            int delay = i == snaps.Count - 1 ? 2500 : 850;
            steps.Add((delay, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Iterative Closest Point", idx, snaps.Count, s.Title, s.Detail);

                var pPlot = new SKRect(24, 92, 576, 444);
                var pInfo = new SKRect(594, 92, 876, 444);
                RenderHelpers.DrawRoundedPanel(canvas, pPlot, 10f);
                RenderHelpers.DrawRoundedPanel(canvas, pInfo, 10f);

                VisualizerPrimitives.DrawPanelTitle(canvas, pPlot, "2D Point Cloud Registration", $"Iter {s.Iter}/4", RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPanelTitle(canvas, pInfo, "Alignment Metrics", $"RMSE = {Fmt(s.Rmse, 3)}", RenderHelpers.Emerald);

                var vp = new PlotViewport(new SKRect(62, 136, 554, 412), -3.8, 3.2, -3.0, 3.5);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "x", "y");

                if (s.ShowCorr)
                {
                    for (int k = 0; k < s.P.Length; k++)
                        VisualizerPrimitives.DrawPolyline(canvas, vp, [s.P[k], Q[s.Corr[k]]], RenderHelpers.Rose, 1.5f);
                }

                VisualizerPrimitives.DrawPolyline(canvas, vp, Q, RenderHelpers.Emerald.WithAlpha(130), 2.0f);
                VisualizerPrimitives.DrawPolyline(canvas, vp, s.P, RenderHelpers.Cyan.WithAlpha(160), 2.0f);

                var pts = new List<(double X, double Y, SKColor Color, float Radius, string? Label)>();
                foreach (var q in Q) pts.Add((q.X, q.Y, RenderHelpers.Emerald, 5.5f, null));
                foreach (var p in s.P) pts.Add((p.X, p.Y, RenderHelpers.Cyan, 4.5f, null));
                VisualizerPrimitives.DrawScatterPoints(canvas, vp, pts);

                VisualizerPrimitives.DrawKeyValueLines(canvas, pInfo, 144f, [
                    ("Step 1", "Nearest-neighbor p_i -> q_j", RenderHelpers.Rose),
                    ("Step 2", "Center clouds & SVD rotation", RenderHelpers.Cyan),
                    ("Iteration", $"{s.Iter} / 4", RenderHelpers.TextPrimary),
                    ("Current RMSE", Fmt(s.Rmse, 4), s.Rmse < 0.05 ? RenderHelpers.Emerald : RenderHelpers.Amber),
                    ("Convergence", "Monotonic local minimum", RenderHelpers.TextMuted)
                ], 36f);

                VisualizerPrimitives.DrawLegendAuto(canvas, [
                    (RenderHelpers.Emerald, "Target Cloud Q"),
                    (RenderHelpers.Cyan, "Aligned Source Cloud P"),
                    (RenderHelpers.Rose, "Nearest Correspondences"),
                    (RenderHelpers.Amber, "RMSE Metric")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 26. Ramer-Douglas-Peucker Algorithm
    // =========================================================================
    private static void GenerateRdp(string outputPath)
    {
        (double X, double Y)[] pts =
        [
            (0.0, 1.0), (1.0, 1.3), (2.0, 3.6), (3.0, 3.4),
            (4.0, 1.6), (5.0, 1.2), (6.0, 1.3), (7.0, 2.8),
            (8.0, 4.2), (9.0, 3.9), (10.0, 2.1), (11.0, 1.5), (12.0, 1.4)
        ];
        const double eps = 0.65;

        static double PerpDist((double X, double Y) p, (double X, double Y) a, (double X, double Y) b)
        {
            double dx = b.X - a.X, dy = b.Y - a.Y;
            double len = Math.Sqrt(dx * dx + dy * dy);
            if (len < 1e-9) return Math.Sqrt((p.X - a.X) * (p.X - a.X) + (p.Y - a.Y) * (p.Y - a.Y));
            return Math.Abs(dy * p.X - dx * p.Y + b.X * a.Y - b.Y * a.X) / len;
        }

        bool[] kept = new bool[pts.Length];
        kept[0] = true;
        kept[^1] = true;

        var snaps = new List<(string Title, string Detail, int Start, int End, int? SplitIdx, double MaxD, bool[] Kept, bool Done)>();
        snaps.Add(("Original 13-Point Polyline", $"Tolerance epsilon = {Fmt(eps, 2)}. Start with baseline P0 -> P12.", 0, pts.Length - 1, null, 0, (bool[])kept.Clone(), false));

        void Recurse(int lo, int hi)
        {
            if (hi - lo <= 1) return;
            double maxD = -1;
            int maxIdx = lo;
            for (int i = lo + 1; i < hi; i++)
            {
                double d = PerpDist(pts[i], pts[lo], pts[hi]);
                if (d > maxD) { maxD = d; maxIdx = i; }
            }

            if (maxD > eps)
            {
                kept[maxIdx] = true;
                snaps.Add(($"Split Segment [{lo}..{hi}] at P{maxIdx}",
                    $"Max perp dist d = {Fmt(maxD, 2)} > eps ({Fmt(eps, 2)}) -> keep P{maxIdx} and recurse.",
                    lo, hi, maxIdx, maxD, (bool[])kept.Clone(), false));
                Recurse(lo, maxIdx);
                Recurse(maxIdx, hi);
            }
            else
            {
                snaps.Add(($"Prune Segment [{lo}..{hi}]",
                    $"Max perp dist d = {Fmt(maxD, 2)} <= eps ({Fmt(eps, 2)}) -> discard {hi - lo - 1} interior pts.",
                    lo, hi, maxIdx, maxD, (bool[])kept.Clone(), false));
            }
        }

        Recurse(0, pts.Length - 1);
        int keptTotal = kept.Count(k => k);
        snaps.Add(("Simplification Complete", $"Reduced 13 vertices -> {keptTotal} key vertices preserving shape within eps={Fmt(eps, 2)}.",
            0, pts.Length - 1, null, 0, (bool[])kept.Clone(), true));

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(snaps.Count);
        for (int i = 0; i < snaps.Count; i++)
        {
            int idx = i;
            var s = snaps[i];
            int delay = i == snaps.Count - 1 ? 2500 : 900;
            steps.Add((delay, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Ramer-Douglas-Peucker Algorithm", idx, snaps.Count, s.Title, s.Detail);

                var pPlot = new SKRect(24, 92, 876, 444);
                RenderHelpers.DrawRoundedPanel(canvas, pPlot, 10f);
                VisualizerPrimitives.DrawPanelTitle(canvas, pPlot, $"Polyline Simplification (eps = {Fmt(eps, 2)})",
                    $"Kept {s.Kept.Count(k => k)}/{pts.Length} vertices", RenderHelpers.Cyan);

                var vp = new PlotViewport(new SKRect(62, 138, 848, 416), -0.5, 12.5, 0.4, 4.8);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "x", "y");

                // Original faint polyline
                VisualizerPrimitives.DrawPolyline(canvas, vp, pts, VisualizerPrimitives.Slate, 2.0f);

                // Simplified polyline through currently kept points
                var simp = pts.Where((_, k) => s.Kept[k]).ToList();
                VisualizerPrimitives.DrawPolyline(canvas, vp, simp, RenderHelpers.Emerald, 2.8f);

                // Active baseline segment
                if (!s.Done)
                {
                    VisualizerPrimitives.DrawPolyline(canvas, vp, [pts[s.Start], pts[s.End]], RenderHelpers.Amber, 2.2f);
                    if (s.SplitIdx.HasValue)
                    {
                        var pMax = pts[s.SplitIdx.Value];
                        var a = pts[s.Start];
                        var b = pts[s.End];
                        double dx = b.X - a.X, dy = b.Y - a.Y;
                        double tProj = ((pMax.X - a.X) * dx + (pMax.Y - a.Y) * dy) / (dx * dx + dy * dy);
                        var proj = (a.X + tProj * dx, a.Y + tProj * dy);
                        VisualizerPrimitives.DrawPolyline(canvas, vp, [pMax, proj], RenderHelpers.Rose, 2.4f);
                    }
                }

                var scatter = new List<(double X, double Y, SKColor Color, float Radius, string? Label)>();
                for (int k = 0; k < pts.Length; k++)
                {
                    bool isSplit = s.SplitIdx == k && !s.Done;
                    SKColor col = isSplit ? RenderHelpers.Rose : (s.Kept[k] ? RenderHelpers.Emerald : RenderHelpers.TextMuted);
                    scatter.Add((pts[k].X, pts[k].Y, col, s.Kept[k] || isSplit ? 5.5f : 3.5f, s.Kept[k] || isSplit ? $"P{k}" : null));
                }
                VisualizerPrimitives.DrawScatterPoints(canvas, vp, scatter);

                VisualizerPrimitives.DrawLegendAuto(canvas, [
                    (VisualizerPrimitives.Slate, "Original Polyline (13 pts)"),
                    (RenderHelpers.Amber, "Active Baseline [lo..hi]"),
                    (RenderHelpers.Rose, "Max Perpendicular Distance"),
                    (RenderHelpers.Emerald, "Retained Simplified Polyline")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 27. De Casteljau's Algorithm
    // =========================================================================
    private static void GenerateDeCasteljau(string outputPath)
    {
        (double X, double Y)[] ctrl = [(0.5, 0.8), (1.8, 4.4), (5.6, 4.5), (7.2, 0.9)];
        static (double X, double Y) Lerp((double X, double Y) a, (double X, double Y) b, double t) =>
            (a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t);

        double[] tValues = [0.0, 0.15, 0.30, 0.45, 0.60, 0.75, 0.90, 1.0];
        var fullCurve = new List<(double X, double Y)>();
        for (double tt = 0; tt <= 1.001; tt += 0.02)
        {
            var q0 = Lerp(ctrl[0], ctrl[1], tt);
            var q1 = Lerp(ctrl[1], ctrl[2], tt);
            var q2 = Lerp(ctrl[2], ctrl[3], tt);
            var r0 = Lerp(q0, q1, tt);
            var r1 = Lerp(q1, q2, tt);
            fullCurve.Add(Lerp(r0, r1, tt));
        }

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(tValues.Length);
        for (int i = 0; i < tValues.Length; i++)
        {
            int idx = i;
            double t = tValues[i];
            int delay = i == tValues.Length - 1 ? 2500 : 850;
            steps.Add((delay, (canvas, regular, bold) =>
            {
                var q0 = Lerp(ctrl[0], ctrl[1], t);
                var q1 = Lerp(ctrl[1], ctrl[2], t);
                var q2 = Lerp(ctrl[2], ctrl[3], t);
                var r0 = Lerp(q0, q1, t);
                var r1 = Lerp(q1, q2, t);
                var bPt = Lerp(r0, r1, t);

                VisualizerPrimitives.DrawTitleHeader(canvas, "De Casteljau's Algorithm", idx, tValues.Length,
                    $"Evaluate Cubic Bezier at t = {Fmt(t, 2)}",
                    $"Recursive lerps: P(4) -> Q(3) -> R(2) -> B({Fmt(t, 2)}) = ({Fmt(bPt.X, 2)}, {Fmt(bPt.Y, 2)}).");

                var pPlot = new SKRect(24, 92, 606, 444);
                var pInfo = new SKRect(624, 92, 876, 444);
                RenderHelpers.DrawRoundedPanel(canvas, pPlot, 10f);
                RenderHelpers.DrawRoundedPanel(canvas, pInfo, 10f);

                VisualizerPrimitives.DrawPanelTitle(canvas, pPlot, "Recursive Linear Interpolation", $"t = {Fmt(t, 2)}", RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPanelTitle(canvas, pInfo, "De Casteljau Pyramid", "Cubic (degree 3)", RenderHelpers.Emerald);

                var vp = new PlotViewport(new SKRect(58, 136, 586, 412), -0.2, 7.8, 0.2, 5.0);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "x", "y");

                // Control polygon
                VisualizerPrimitives.DrawPolyline(canvas, vp, ctrl, VisualizerPrimitives.Slate, 2.0f);
                // Level 1 and Level 2 segments
                VisualizerPrimitives.DrawPolyline(canvas, vp, [q0, q1, q2], RenderHelpers.Amber, 2.2f);
                VisualizerPrimitives.DrawPolyline(canvas, vp, [r0, r1], RenderHelpers.Cyan, 2.4f);

                // Traced Bezier up to t
                var traced = fullCurve.Take((int)Math.Round(t * (fullCurve.Count - 1)) + 1).ToList();
                if (traced.Count >= 2)
                    VisualizerPrimitives.DrawCurve(canvas, vp, traced, RenderHelpers.Emerald, 3.2f);

                var ptsDraw = new List<(double X, double Y, SKColor Color, float Radius, string? Label)>
                {
                    (ctrl[0].X, ctrl[0].Y, RenderHelpers.TextMuted, 5f, "P0"),
                    (ctrl[1].X, ctrl[1].Y, RenderHelpers.TextMuted, 5f, "P1"),
                    (ctrl[2].X, ctrl[2].Y, RenderHelpers.TextMuted, 5f, "P2"),
                    (ctrl[3].X, ctrl[3].Y, RenderHelpers.TextMuted, 5f, "P3"),
                    (q0.X, q0.Y, RenderHelpers.Amber, 4.5f, "Q0"),
                    (q1.X, q1.Y, RenderHelpers.Amber, 4.5f, "Q1"),
                    (q2.X, q2.Y, RenderHelpers.Amber, 4.5f, "Q2"),
                    (r0.X, r0.Y, RenderHelpers.Cyan, 5f, "R0"),
                    (r1.X, r1.Y, RenderHelpers.Cyan, 5f, "R1"),
                    (bPt.X, bPt.Y, RenderHelpers.Emerald, 7f, "B(t)")
                };
                VisualizerPrimitives.DrawScatterPoints(canvas, vp, ptsDraw);

                VisualizerPrimitives.DrawKeyValueLines(canvas, pInfo, 144f, [
                    ("Parameter t", Fmt(t, 2), RenderHelpers.Cyan),
                    ("Level 1 (Q0)", $"({Fmt(q0.X, 2)}, {Fmt(q0.Y, 2)})", RenderHelpers.Amber),
                    ("Level 1 (Q1)", $"({Fmt(q1.X, 2)}, {Fmt(q1.Y, 2)})", RenderHelpers.Amber),
                    ("Level 2 (R0)", $"({Fmt(r0.X, 2)}, {Fmt(r0.Y, 2)})", RenderHelpers.Cyan),
                    ("Level 2 (R1)", $"({Fmt(r1.X, 2)}, {Fmt(r1.Y, 2)})", RenderHelpers.Cyan),
                    ("Point B(t)", $"({Fmt(bPt.X, 2)}, {Fmt(bPt.Y, 2)})", RenderHelpers.Emerald)
                ], 36f);

                VisualizerPrimitives.DrawLegendAuto(canvas, [
                    (VisualizerPrimitives.Slate, "Control Polygon P0..P3"),
                    (RenderHelpers.Amber, "Level 1 Lerps Q0..Q2"),
                    (RenderHelpers.Cyan, "Level 2 Lerp R0..R1"),
                    (RenderHelpers.Emerald, "Evaluated Curve B(t)")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 28. Xiaolin Wu's Line Algorithm
    // =========================================================================
    private static void GenerateXiaolinWu(string outputPath)
    {
        const int cols = 16, rows = 10;
        const int x0 = 1, y0 = 2, x1 = 14, y1 = 7;
        double gradient = (double)(y1 - y0) / (x1 - x0); // 5 / 13 = 0.3846

        var colData = new List<(int X, int YBase, double FPart, double CovLo, double CovHi)>();
        for (int x = x0; x <= x1; x++)
        {
            double yExact = y0 + gradient * (x - x0);
            int yBase = (int)Math.Floor(yExact);
            double fpart = yExact - yBase;
            colData.Add((x, yBase, fpart, 1.0 - fpart, fpart));
        }

        int[] showCols = [1, 3, 5, 7, 9, 11, 13, 14];
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(showCols.Length);

        for (int s = 0; s < showCols.Length; s++)
        {
            int idx = s;
            int upToX = showCols[s];
            bool done = s == showCols.Length - 1;
            var curItem = colData.First(c => c.X == upToX);
            int delay = done ? 2500 : 850;
            steps.Add((delay, (canvas, regular, bold) =>
            {
                string title = done ? "Anti-Aliased Line Complete" : $"Rasterize Column x = {upToX}";
                string detail = $"y_exact = {Fmt(curItem.YBase + curItem.FPart, 2)} -> pair ({curItem.X},{curItem.YBase}) at {Fmt(curItem.CovLo * 100, 0)}% & ({curItem.X},{curItem.YBase + 1}) at {Fmt(curItem.CovHi * 100, 0)}%.";
                VisualizerPrimitives.DrawTitleHeader(canvas, "Xiaolin Wu's Line Algorithm", idx, showCols.Length, title, detail);

                var pGrid = new SKRect(24, 92, 626, 444);
                var pInfo = new SKRect(644, 92, 876, 444);
                RenderHelpers.DrawRoundedPanel(canvas, pGrid, 10f);
                RenderHelpers.DrawRoundedPanel(canvas, pInfo, 10f);

                VisualizerPrimitives.DrawPanelTitle(canvas, pGrid, "16x10 Pixel Raster (Fractional Coverage)", $"({x0},{y0}) -> ({x1},{y1})", RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPanelTitle(canvas, pInfo, "Pixel Pair Blending", $"slope m = {Fmt(gradient, 3)}", RenderHelpers.Emerald);

                var colors = new SKColor[rows, cols];
                var texts = new string?[rows, cols];
                for (int r = 0; r < rows; r++)
                    for (int c = 0; c < cols; c++)
                        colors[r, c] = DarkFill;

                foreach (var item in colData.Where(c => c.X <= upToX))
                {
                    int rLo = rows - 1 - item.YBase;
                    int rHi = rows - 1 - (item.YBase + 1);
                    if (rLo >= 0 && rLo < rows)
                    {
                        byte alphaLo = (byte)Math.Clamp(item.CovLo * 235 + 20, 20, 255);
                        colors[rLo, item.X] = (item.X == upToX && !done ? RenderHelpers.Amber : RenderHelpers.Cyan).WithAlpha(alphaLo);
                        texts[rLo, item.X] = Fmt(item.CovLo, 1);
                    }
                    if (rHi >= 0 && rHi < rows && item.CovHi > 0.01)
                    {
                        byte alphaHi = (byte)Math.Clamp(item.CovHi * 235 + 20, 20, 255);
                        colors[rHi, item.X] = (item.X == upToX && !done ? RenderHelpers.Amber : RenderHelpers.Cyan).WithAlpha(alphaHi);
                        texts[rHi, item.X] = Fmt(item.CovHi, 1);
                    }
                }
                VisualizerPrimitives.DrawPixelGrid(canvas, new SKRect(38, 134, 612, 428), rows, cols, colors, texts);

                VisualizerPrimitives.DrawKeyValueLines(canvas, pInfo, 144f, [
                    ("Segment", $"({x0},{y0}) to ({x1},{y1})", RenderHelpers.TextPrimary),
                    ("Active Column", $"x = {curItem.X}", RenderHelpers.Amber),
                    ("ipart(y)", curItem.YBase.ToString(), RenderHelpers.Cyan),
                    ("fpart(y)", Fmt(curItem.FPart, 3), RenderHelpers.Cyan),
                    ("Lower Pixel", $"alpha = {Fmt(curItem.CovLo, 2)}", RenderHelpers.Emerald),
                    ("Upper Pixel", $"alpha = {Fmt(curItem.CovHi, 2)}", RenderHelpers.Emerald)
                ], 34f);

                VisualizerPrimitives.DrawLegendAuto(canvas, [
                    (RenderHelpers.Cyan, "Blended Coverage [0..1]"),
                    (RenderHelpers.Amber, "Active Column Pair"),
                    (DarkFill, "Background Pixel (0.0)")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 29. Lubachevsky-Stillinger Algorithm
    // =========================================================================
    private static void GenerateLubachevskyStillinger(string outputPath)
    {
        // Event-driven expanding hard disks in [0, 10] x [0, 10] walled box
        const double boxSize = 10.0;
        const double growthRate = 0.22; // dr/dt
        const int N = 9;

        double[] px = [1.8, 5.0, 8.2, 2.0, 5.2, 8.0, 2.2, 5.0, 7.8];
        double[] py = [2.0, 1.8, 2.2, 5.2, 5.0, 5.1, 8.0, 8.2, 7.9];
        double[] vx = [1.4, -0.9, -1.2, 0.8, 1.3, -1.1, 1.0, -0.7, -1.3];
        double[] vy = [1.1, 1.4, -0.8, -1.2, 0.9, 1.2, -1.3, -1.1, 0.8];
        double r = 0.38;
        double t = 0.0;

        var snaps = new List<(string Title, string Detail, double[] X, double[] Y, double[] Vx, double[] Vy, double R, double T, double Phi, int? HitA, int? HitB)>();

        double PackingFraction(double rad) => N * Math.PI * rad * rad / (boxSize * boxSize);
        snaps.Add(("Initialize Small Moving Disks", $"9 disks radius r={Fmt(r, 2)}, expansion dr/dt={Fmt(growthRate, 2)}, packing phi={Fmt(PackingFraction(r), 2)}.",
            (double[])px.Clone(), (double[])py.Clone(), (double[])vx.Clone(), (double[])vy.Clone(), r, t, PackingFraction(r), null, null));

        for (int ev = 1; ev <= 7; ev++)
        {
            // Find earliest wall or disk-disk collision
            double bestDt = 0.45;
            int hitA = -1, hitB = -1; // hitB == -1 => wall X, -2 => wall Y

            for (int i = 0; i < N; i++)
            {
                if (vx[i] + growthRate > 1e-6)
                {
                    double dt = (boxSize - r - px[i]) / (vx[i] + growthRate);
                    if (dt > 1e-4 && dt < bestDt) { bestDt = dt; hitA = i; hitB = -1; }
                }
                if (vx[i] - growthRate < -1e-6)
                {
                    double dt = (px[i] - r) / (growthRate - vx[i]);
                    if (dt > 1e-4 && dt < bestDt) { bestDt = dt; hitA = i; hitB = -1; }
                }
                if (vy[i] + growthRate > 1e-6)
                {
                    double dt = (boxSize - r - py[i]) / (vy[i] + growthRate);
                    if (dt > 1e-4 && dt < bestDt) { bestDt = dt; hitA = i; hitB = -2; }
                }
                if (vy[i] - growthRate < -1e-6)
                {
                    double dt = (py[i] - r) / (growthRate - vy[i]);
                    if (dt > 1e-4 && dt < bestDt) { bestDt = dt; hitA = i; hitB = -2; }
                }
            }

            for (int i = 0; i < N; i++)
            {
                for (int j = i + 1; j < N; j++)
                {
                    double dx = px[j] - px[i], dy = py[j] - py[i];
                    double dvx = vx[j] - vx[i], dvy = vy[j] - vy[i];
                    double a = dvx * dvx + dvy * dvy - 4.0 * growthRate * growthRate;
                    double b = 2.0 * (dx * dvx + dy * dvy - 4.0 * r * growthRate);
                    double c = dx * dx + dy * dy - 4.0 * r * r;
                    double disc = b * b - 4.0 * a * c;
                    if (disc >= 0 && Math.Abs(a) > 1e-9)
                    {
                        double dt = (-b - Math.Sqrt(disc)) / (2.0 * a);
                        if (dt > 1e-4 && dt < bestDt) { bestDt = dt; hitA = i; hitB = j; }
                    }
                }
            }

            // Advance all disks by bestDt
            for (int i = 0; i < N; i++)
            {
                px[i] += vx[i] * bestDt;
                py[i] += vy[i] * bestDt;
            }
            r += growthRate * bestDt;
            t += bestDt;

            // Resolve event
            string evDesc;
            if (hitA >= 0 && hitB == -1)
            {
                vx[hitA] = -vx[hitA];
                evDesc = $"Disk {hitA} rebounds off vertical wall at t={Fmt(t, 2)}.";
            }
            else if (hitA >= 0 && hitB == -2)
            {
                vy[hitA] = -vy[hitA];
                evDesc = $"Disk {hitA} rebounds off horizontal wall at t={Fmt(t, 2)}.";
            }
            else if (hitA >= 0 && hitB >= 0)
            {
                double nx = px[hitB] - px[hitA], ny = py[hitB] - py[hitA];
                double dist = Math.Max(1e-6, Math.Sqrt(nx * nx + ny * ny));
                nx /= dist; ny /= dist;
                double relVn = (vx[hitA] - vx[hitB]) * nx + (vy[hitA] - vy[hitB]) * ny;
                double impulse = relVn + 2.0 * growthRate;
                vx[hitA] -= impulse * nx; vy[hitA] -= impulse * ny;
                vx[hitB] += impulse * nx; vy[hitB] += impulse * ny;
                evDesc = $"Disks ({hitA},{hitB}) collide & push apart! r={Fmt(r, 2)}, phi={Fmt(PackingFraction(r), 2)}.";
            }
            else
            {
                evDesc = $"Free expansion to t={Fmt(t, 2)}, r={Fmt(r, 2)}, phi={Fmt(PackingFraction(r), 2)}.";
            }

            snaps.Add(($"Event {ev}: t = {Fmt(t, 2)}", evDesc,
                (double[])px.Clone(), (double[])py.Clone(), (double[])vx.Clone(), (double[])vy.Clone(),
                r, t, PackingFraction(r), hitA >= 0 ? (int?)hitA : null, hitB >= 0 ? (int?)hitB : null));
        }

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(snaps.Count);
        for (int i = 0; i < snaps.Count; i++)
        {
            int idx = i;
            var s = snaps[i];
            int delay = i == snaps.Count - 1 ? 2500 : 900;
            steps.Add((delay, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Lubachevsky-Stillinger Algorithm", idx, snaps.Count, s.Title, s.Detail);

                var pBox = new SKRect(24, 92, 540, 444);
                var pInfo = new SKRect(558, 92, 876, 444);
                RenderHelpers.DrawRoundedPanel(canvas, pBox, 10f);
                RenderHelpers.DrawRoundedPanel(canvas, pInfo, 10f);

                VisualizerPrimitives.DrawPanelTitle(canvas, pBox, "Hard-Disk Event Simulation Box", $"r = {Fmt(s.R, 3)}", RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPanelTitle(canvas, pInfo, "Packing State", $"phi = {Fmt(s.Phi * 100, 1)}%", RenderHelpers.Emerald);

                var boxRect = new SKRect(120, 134, 424, 438);
                using var boxBg = new SKPaint { Color = DarkFill, IsAntialias = true };
                using var boxBd = new SKPaint { Color = RenderHelpers.PanelBorder, IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 2f };
                canvas.DrawRect(boxRect, boxBg);
                canvas.DrawRect(boxRect, boxBd);

                float scale = boxRect.Width / (float)boxSize;
                using var lblFont = new SKFont(bold, 11f);
                for (int k = 0; k < N; k++)
                {
                    float cx = boxRect.Left + (float)s.X[k] * scale;
                    float cy = boxRect.Bottom - (float)s.Y[k] * scale;
                    float radPx = (float)s.R * scale;

                    bool isHit = s.HitA == k || s.HitB == k;
                    SKColor fill = isHit ? RenderHelpers.Amber : ActiveFill;
                    SKColor border = isHit ? RenderHelpers.Rose : RenderHelpers.Cyan;

                    using var dFill = new SKPaint { Color = fill, IsAntialias = true };
                    using var dStroke = new SKPaint { Color = border, IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 2f };
                    canvas.DrawCircle(cx, cy, radPx, dFill);
                    canvas.DrawCircle(cx, cy, radPx, dStroke);

                    // Velocity vector
                    using var vPaint = new SKPaint { Color = RenderHelpers.Emerald, StrokeWidth = 1.8f, IsAntialias = true };
                    canvas.DrawLine(cx, cy, cx + (float)s.Vx[k] * 10f, cy - (float)s.Vy[k] * 10f, vPaint);
                    DrawCenteredText(canvas, k.ToString(), cx, cy + 4f, lblFont, RenderHelpers.TextPrimary);
                }

                VisualizerPrimitives.DrawKeyValueLines(canvas, pInfo, 144f, [
                    ("Disks N", N.ToString(), RenderHelpers.TextPrimary),
                    ("Sim Time t", Fmt(s.T, 3), RenderHelpers.Cyan),
                    ("Disk Radius r", Fmt(s.R, 3), RenderHelpers.Cyan),
                    ("Expansion dr/dt", Fmt(growthRate, 2), RenderHelpers.Amber),
                    ("Packing phi", $"{Fmt(s.Phi * 100, 1)}% (jamming)", RenderHelpers.Emerald),
                    ("Collision Rate", "Rises as free gap shrinks", RenderHelpers.TextMuted)
                ], 36f);

                VisualizerPrimitives.DrawLegendAuto(canvas, [
                    (RenderHelpers.Cyan, "Expanding Disk"),
                    (RenderHelpers.Amber, "Active Colliding Disk"),
                    (RenderHelpers.Emerald, "Velocity Vector"),
                    (RenderHelpers.Rose, "Collision Impulse")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 30. Category Guide: Numerical, Signal Processing, and Computer Vision
    // =========================================================================
    private static void GenerateNumericalSignalVisionGuide(string outputPath)
    {
        // Multi-domain pipeline overview with live computed mini-snapshots across 4 pillars
        (string Title, string Detail, int ActivePillar)[] phases =
        [
            ("Category Overview: 4 Computational Pillars", "Matrix algebra, spectral transforms, probabilistic inference, and vision/geometry.", -1),
            ("Pillar 1: Linear Algebra & Number Theory", "Strassen block mults, Booth bit-recoding, Sieve primes, and Berlekamp GF(p).", 0),
            ("Pillar 2: Signal Processing & ODEs", "FFT/Butterfly O(N log N) spectra, DCT compaction, CORDIC rotations, Heun ODEs.", 1),
            ("Pillar 3: Probabilistic & Pattern Mining", "EM mixtures, Gibbs Markov chains, Viterbi HMM trellises, Apriori/Affinity rules.", 2),
            ("Pillar 4: Computer Vision & Geometry", "Hough voting, Otsu thresholding, Viola-Jones Haar, Lucas-Kanade flow, ICP/RDP.", 3),
            ("End-to-End Sensor Pipeline: Acquire -> Filter", "Raw image/signal enters integral/FFT stages for O(1) or O(N log N) features.", 1),
            ("End-to-End Sensor Pipeline: Infer -> Fit", "Viterbi/EM classify state while ICP/RDP/Wu align and render geometry.", 3),
            ("Unified Complexity & Domain Map", "From O(N log N) spectral transforms to O(1) integral features & jammed packings.", 99)
        ];

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>(phases.Length);
        for (int i = 0; i < phases.Length; i++)
        {
            int idx = i;
            var ph = phases[i];
            int delay = i == phases.Length - 1 ? 2500 : 950;
            steps.Add((delay, (canvas, regular, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Numerical, Signal & Vision Guide", idx, phases.Length, ph.Title, ph.Detail);

                var pPipe = new SKRect(24, 92, 876, 198);
                RenderHelpers.DrawRoundedPanel(canvas, pPipe, 10f);
                VisualizerPrimitives.DrawPanelTitle(canvas, pPipe, "Domain Architecture Flow", ph.ActivePillar == 99 ? "Complete" : "Live Tour", RenderHelpers.Cyan);
                VisualizerPrimitives.DrawPipelineFlow(canvas, pPipe, [
                    ("1. Linear Alg", "C = A x B (M1..M7)", ph.ActivePillar == 0, ph.ActivePillar > 0),
                    ("2. Signal FFT", "N log N spectrum", ph.ActivePillar == 1, ph.ActivePillar > 1),
                    ("3. Prob/HMM", "EM / Viterbi DP", ph.ActivePillar == 2, ph.ActivePillar > 2),
                    ("4. Vision/Geom", "Otsu / ICP / RDP", ph.ActivePillar == 3, ph.ActivePillar == 99)
                ]);

                // 4 mini-domain panels
                SKRect[] cards =
                [
                    new(24, 214, 228, 444),
                    new(240, 214, 444, 444),
                    new(456, 214, 660, 444),
                    new(672, 214, 876, 444)
                ];
                string[] titles = ["Algebra & Primes", "Signal & CORDIC", "Bayes & Mining", "Vision & Raster"];
                SKColor[] accents = [RenderHelpers.Cyan, RenderHelpers.Amber, RenderHelpers.Emerald, VisualizerPrimitives.Violet];

                for (int c = 0; c < 4; c++)
                {
                    RenderHelpers.DrawRoundedPanel(canvas, cards[c], 10f);
                    bool active = ph.ActivePillar == c || ph.ActivePillar == 99;
                    VisualizerPrimitives.DrawPanelTitle(canvas, cards[c], titles[c], active ? "ACTIVE" : null, accents[c]);
                }

                // Card 0: 2x2 matrix snapshot
                VisualizerPrimitives.DrawMatrixGrid(canvas, new SKRect(34, 254, 218, 376), ["r0", "r1"], ["c0", "c1"],
                    new[,] { { "12", "17" }, { "14", "9" } },
                    new[,] { { ActiveFill, ActiveFill }, { DoneFill, DoneFill } });
                VisualizerPrimitives.DrawKeyValueLines(canvas, cards[0], 394f, [("", "Strassen, Booth, Sieve", RenderHelpers.TextMuted)], 20f);

                // Card 1: 6-bin FFT spectrum bars
                int[] fftMini = [8, 2, 7, 1, 5, 2];
                var fftStates = new[] { BarCellState.Sorted, BarCellState.Default, BarCellState.Active, BarCellState.Default, BarCellState.Pivot, BarCellState.Default };
                VisualizerPrimitives.DrawBarArray(canvas, new SKRect(246, 248, 438, 384), fftMini, 9, fftStates);
                VisualizerPrimitives.DrawKeyValueLines(canvas, cards[1], 394f, [("", "FFT, DCT, CORDIC, ODE", RenderHelpers.TextMuted)], 20f);

                // Card 2: mini 2-state Viterbi / EM plot
                var vpMini = new PlotViewport(new SKRect(474, 258, 642, 378), -2, 2, -2, 2);
                VisualizerPrimitives.DrawPlotAxes(canvas, vpMini, "", "", drawZeroLines: false);
                VisualizerPrimitives.DrawContourRings(canvas, vpMini, -0.7, -0.6, 0.7, 0.7, [0.9, 1.5], RenderHelpers.Emerald);
                VisualizerPrimitives.DrawContourRings(canvas, vpMini, 0.8, 0.7, 0.6, 0.6, [0.9, 1.5], RenderHelpers.Amber);
                VisualizerPrimitives.DrawKeyValueLines(canvas, cards[2], 394f, [("", "EM, Gibbs, Viterbi, Apriori", RenderHelpers.TextMuted)], 20f);

                // Card 3: mini Bezier / RDP curve
                var vpVis = new PlotViewport(new SKRect(690, 258, 858, 378), 0, 4, 0, 4);
                VisualizerPrimitives.DrawPlotAxes(canvas, vpVis, "", "", drawZeroLines: false);
                VisualizerPrimitives.DrawPolyline(canvas, vpVis, [(0.3, 0.6), (1.4, 3.4), (2.7, 3.2), (3.7, 0.8)], VisualizerPrimitives.Slate, 1.6f);
                VisualizerPrimitives.DrawCurve(canvas, vpVis, [(0.3, 0.6), (1.1, 2.2), (2.0, 2.8), (2.9, 2.2), (3.7, 0.8)], VisualizerPrimitives.Violet, 2.6f);
                VisualizerPrimitives.DrawKeyValueLines(canvas, cards[3], 394f, [("", "Hough, Otsu, ICP, Bezier", RenderHelpers.TextMuted)], 20f);

                VisualizerPrimitives.DrawLegendAuto(canvas, [
                    (RenderHelpers.Cyan, "Algebra & Bitwise"),
                    (RenderHelpers.Amber, "Spectral & Control"),
                    (RenderHelpers.Emerald, "Probabilistic Inference"),
                    (VisualizerPrimitives.Violet, "Vision & Geometry")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }
}
