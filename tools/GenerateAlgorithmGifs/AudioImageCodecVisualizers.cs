using System;
using System.Collections.Generic;
using System.Linq;
using SkiaSharp;

namespace GenerateAlgorithmGifs;

internal static class AudioImageCodecVisualizers
{
    internal static IReadOnlyList<VisualizerEntry> All { get; } =
    [
        new("lossy-compression", "lossy-compression.gif", GenerateLossyCompression),
        new("portable-network-graphics", "portable-network-graphics.gif", GeneratePortableNetworkGraphics),
        new("adam7-algorithm", "adam7-algorithm.gif", GenerateAdam7Algorithm),
        new("fractal-compression", "fractal-compression.gif", GenerateFractalCompression),
        new("s3-texture-compression", "s3-texture-compression.gif", GenerateS3TextureCompression),
        new("flac", "flac.gif", GenerateFlac),
        new("apple-lossless", "apple-lossless.gif", GenerateAppleLossless),
        new("wavpack", "wavpack.gif", GenerateWavPack),
        new("monkeys-audio", "monkeys-audio.gif", GenerateMonkeysAudio),
        new("optimfrog", "optimfrog.gif", GenerateOptimFrog),
        new("tta", "tta.gif", GenerateTta),
        new("meridian-lossless-packing", "meridian-lossless-packing.gif", GenerateMeridianLosslessPacking),
        new("dolby-digital", "dolby-digital.gif", GenerateDolbyDigital),
        new("dolby-e", "dolby-e.gif", GenerateDolbyE),
        new("dts", "dts.gif", GenerateDts),
        new("adx", "adx.gif", GenerateAdx),
        new("speex", "speex.gif", GenerateSpeex),
        new("companding", "companding.gif", GenerateCompanding),
        new("a-law-algorithm", "a-law-algorithm.gif", GenerateALawAlgorithm),
        new("mu-law-algorithm", "mu-law-algorithm.gif", GenerateMuLawAlgorithm)
    ];

    private static readonly SKColor SlateBg = SKColor.Parse("#0F172A");

    private static SKColor GrayColor(double v)
    {
        byte c = (byte)Math.Clamp((int)Math.Round(v), 0, 255);
        return new SKColor(c, c, c);
    }

    private static (double Mse, double Psnr) ComputeMsePsnr(double[] orig, double[] recon, double peak)
    {
        double sum = 0;
        for (int i = 0; i < orig.Length; i++)
        {
            double d = orig[i] - recon[i];
            sum += d * d;
        }
        double mse = sum / Math.Max(1, orig.Length);
        double psnr = mse < 1e-9 ? 99.9 : 10.0 * Math.Log10((peak * peak) / mse);
        return (mse, psnr);
    }

    private static int ZigZag(int e) => e >= 0 ? 2 * e : -2 * e - 1;

    private static (int Q, int R, string Bits) EncodeRice(int z, int k)
    {
        int q = z >> k;
        int r = z & ((1 << k) - 1);
        string unary = new string('1', Math.Min(q, 8)) + (q > 8 ? ".." : "") + "0";
        string rem = k > 0 ? Convert.ToString(r, 2).PadLeft(k, '0') : "";
        return (q, r, unary + rem);
    }

    // =========================================================================
    // 1. Lossy Compression (DCT + Quantization + Rate-Distortion Curve)
    // =========================================================================
    private static void GenerateLossyCompression(string outputPath)
    {
        const int n = 8;
        double[] signal = new double[n];
        for (int i = 0; i < n; i++)
            signal[i] = 40.0 * Math.Sin(2.0 * Math.PI * i / n) + 12.0 * Math.Cos(4.0 * Math.PI * i / n) + 5.0 * Math.Sin(6.0 * Math.PI * i / n) + 50.0;

        // Real 1D Type-II DCT
        double[] dct = new double[n];
        for (int k = 0; k < n; k++)
        {
            double alpha = k == 0 ? Math.Sqrt(1.0 / n) : Math.Sqrt(2.0 / n);
            double s = 0;
            for (int x = 0; x < n; x++)
                s += signal[x] * Math.Cos(Math.PI * (2 * x + 1) * k / (2.0 * n));
            dct[k] = alpha * s;
        }

        double[] Reconstruct(double delta, out int[] qCoeffs, out int nonZero)
        {
            qCoeffs = new int[n];
            double[] deq = new double[n];
            nonZero = 0;
            for (int k = 0; k < n; k++)
            {
                if (delta <= 0.01)
                {
                    qCoeffs[k] = (int)Math.Round(dct[k]);
                    deq[k] = dct[k];
                }
                else
                {
                    double step = delta * (1.0 + 0.35 * k);
                    int q = (int)Math.Round(dct[k] / step);
                    qCoeffs[k] = q;
                    deq[k] = q * step;
                }
                if (qCoeffs[k] != 0) nonZero++;
            }

            double[] idct = new double[n];
            for (int x = 0; x < n; x++)
            {
                double s = 0;
                for (int k = 0; k < n; k++)
                {
                    double alpha = k == 0 ? Math.Sqrt(1.0 / n) : Math.Sqrt(2.0 / n);
                    s += alpha * deq[k] * Math.Cos(Math.PI * (2 * x + 1) * k / (2.0 * n));
                }
                idct[x] = s;
            }
            return idct;
        }

        double[] deltas = [0, 6, 14, 28, 48, 80, 14];
        string[] stepTitles =
        [
            "Input Signal (8 Samples)",
            "Forward DCT Energy Compaction",
            "Light Quantization (Delta=6)",
            "Medium Quantization (Delta=14)",
            "Heavy Quantization (Delta=28)",
            "Aggressive Quantization (Delta=48)",
            "Rate-Distortion Sweet Spot (Delta=14)"
        ];

        var rdCurve = new List<(double X, double Y)>();
        foreach (double d in new[] { 2.0, 6.0, 14.0, 28.0, 48.0, 80.0 })
        {
            var r = Reconstruct(d, out _, out int nz);
            var (_, psnr) = ComputeMsePsnr(signal, r, 100.0);
            rdCurve.Add((nz * 8.0 / n, Math.Min(60.0, psnr)));
        }

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int s = 0; s < stepTitles.Length; s++)
        {
            int idx = s;
            double delta = deltas[idx];
            var recon = Reconstruct(delta, out int[] qC, out int nz);
            var (mse, psnr) = ComputeMsePsnr(signal, recon, 100.0);
            int delay = idx == stepTitles.Length - 1 ? 2600 : 1050;

            steps.Add((delay, (canvas, _, _) =>
            {
                string detail = idx == 0
                    ? "Original discrete samples before transform coding."
                    : $"Delta={delta:0} -> {nz}/{n} non-zero DCT coeffs kept, MSE={mse:0.0}, PSNR={psnr:0.0} dB.";
                VisualizerPrimitives.DrawTitleHeader(canvas, "Lossy Compression", idx, stepTitles.Length, stepTitles[idx], detail);

                var leftPanel = new SKRect(18, 84, 448, 452);
                var topRight = new SKRect(458, 84, 882, 268);
                var botRight = new SKRect(458, 278, 882, 452);

                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, topRight, 10);
                RenderHelpers.DrawRoundedPanel(canvas, botRight, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, "Time-Domain Signal vs Reconstruction", $"PSNR: {psnr:0.1} dB", RenderHelpers.Emerald);
                var vpWave = new PlotViewport(new SKRect(leftPanel.Left + 26, leftPanel.Top + 42, leftPanel.Right - 18, leftPanel.Bottom - 28), 0, 7, 0, 110);
                VisualizerPrimitives.DrawPlotAxes(canvas, vpWave, "Sample n", "Amplitude", false);

                var origPts = Enumerable.Range(0, n).Select(i => ((double)i, signal[i])).ToList();
                VisualizerPrimitives.DrawCurve(canvas, vpWave, origPts, RenderHelpers.Cyan, 2.5f);
                if (idx >= 2)
                {
                    var recPts = Enumerable.Range(0, n).Select(i => ((double)i, recon[i])).ToList();
                    VisualizerPrimitives.DrawCurve(canvas, vpWave, recPts, RenderHelpers.Amber, 2.4f, dashed: true);
                    VisualizerPrimitives.DrawScatterPoints(canvas, vpWave, recPts.Select(p => (p.Item1, p.Item2, RenderHelpers.Amber, 3.5f, (string?)null)).ToList());
                }

                VisualizerPrimitives.DrawPanelTitle(canvas, topRight, "Quantized DCT Coefficients", $"{nz}/{n} non-zero", RenderHelpers.Cyan);
                int[] mag = qC.Select(v => Math.Min(160, Math.Abs(v))).ToArray();
                var states = qC.Select((v, k) => v == 0 ? BarCellState.Default : (k < 3 ? BarCellState.Sorted : BarCellState.Active)).ToArray();
                var tags = qC.Select(v => v == 0 ? "0" : v.ToString()).ToArray();
                VisualizerPrimitives.DrawBarArray(canvas, topRight, mag, 160, states, tags);

                VisualizerPrimitives.DrawPanelTitle(canvas, botRight, "Rate-Distortion Curve R(D)", "Bits vs PSNR", RenderHelpers.Amber);
                var vpRd = new PlotViewport(new SKRect(botRight.Left + 28, botRight.Top + 38, botRight.Right - 18, botRight.Bottom - 24), 0, 8, 10, 62);
                VisualizerPrimitives.DrawPlotAxes(canvas, vpRd, "Bits/Sample", "PSNR (dB)", false);
                VisualizerPrimitives.DrawCurve(canvas, vpRd, rdCurve, VisualizerPrimitives.Violet, 2.2f);
                if (idx >= 2)
                {
                    double rate = nz * 8.0 / n;
                    VisualizerPrimitives.DrawScatterPoints(canvas, vpRd, [(rate, Math.Min(60.0, psnr), RenderHelpers.Emerald, 5.5f, $"D={delta:0}")]);
                }

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Original Signal"),
                    (RenderHelpers.Amber, "Lossy Reconstruction"),
                    (RenderHelpers.Emerald, "Kept DCT Coeffs"),
                    (VisualizerPrimitives.Violet, "R(D) Trade-off")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 2. Portable Network Graphics (Scanline Filters + DEFLATE Chunks)
    // =========================================================================
    private static void GeneratePortableNetworkGraphics(string outputPath)
    {
        int[,] pixels =
        {
            { 60, 62, 65, 67 },
            { 64, 66, 68, 71 },
            { 68, 70, 72, 75 },
            { 72, 74, 77, 79 }
        };

        int Paeth(int a, int b, int c)
        {
            int p = a + b - c;
            int pa = Math.Abs(p - a);
            int pb = Math.Abs(p - b);
            int pc = Math.Abs(p - c);
            if (pa <= pb && pa <= pc) return a;
            return pb <= pc ? b : c;
        }

        // Compute residuals for all 4 rows with specific PNG filter per row
        string[] rowFilters = ["Sub(1)", "Up(2)", "Avg(3)", "Paeth(4)"];
        int[,] residuals = new int[4, 4];
        for (int r = 0; r < 4; r++)
        {
            for (int c = 0; c < 4; c++)
            {
                int x = pixels[r, c];
                int a = c > 0 ? pixels[r, c - 1] : 0;
                int b = r > 0 ? pixels[r - 1, c] : 0;
                int cc = (r > 0 && c > 0) ? pixels[r - 1, c - 1] : 0;
                int pred = r switch
                {
                    0 => a,
                    1 => b,
                    2 => (a + b) / 2,
                    _ => Paeth(a, b, cc)
                };
                residuals[r, c] = x - pred;
            }
        }

        var stageInfo = new (string Title, string Detail, int FilteredRows, int ChunkStage)[]
        {
            ("PNG Signature & IHDR Chunk", "89 50 4E 47 header + IHDR (4x4, 8-bit grayscale) defines stream layout.", 0, 1),
            ("Scanline Row 0: Sub Filter (Type 1)", "Sub predicts x - Left(a): [60, 2, 3, 2]. High correlation collapses values.", 1, 1),
            ("Scanline Row 1: Up Filter (Type 2)", "Up predicts x - Above(b): [4, 4, 3, 4]. Vertical gradient shrinks to small ints.", 2, 1),
            ("Scanline Row 2: Average Filter (Type 3)", "Avg predicts x - floor((a+b)/2): [34, 2, 2, 2].", 3, 1),
            ("Scanline Row 3: Paeth Filter (Type 4)", "Paeth selects closest of (a, b, c) to p = a + b - c -> residuals [4, 2, 3, 2].", 4, 2),
            ("DEFLATE IDAT & CRC-32 Packing", "Filtered bytes -> LZ77 + Huffman -> IDAT chunk + CRC32 + IEND trailer.", 4, 3),
            ("Lossless PNG Decode Verified", "Inverse filters reconstruct exact 4x4 pixels (0 bit loss, 100% exact).", 4, 4)
        };

        var steps = new List<(int, Action<SKCanvas, SKTypeface, SKTypeface>)>();
        for (int s = 0; s < stageInfo.Length; s++)
        {
            int idx = s;
            var info = stageInfo[idx];
            int delay = idx == stageInfo.Length - 1 ? 2600 : 1050;

            steps.Add((delay, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Portable Network Graphics (PNG)", idx, stageInfo.Length, info.Title, info.Detail);

                var leftPanel = new SKRect(18, 84, 360, 326);
                var rightPanel = new SKRect(370, 84, 882, 326);
                var botPanel = new SKRect(18, 336, 882, 452);

                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, "Original 4x4 Scanlines", "Raw bytes", RenderHelpers.Cyan);
                var origCells = new string[4, 4];
                var origColors = new SKColor[4, 4];
                for (int r = 0; r < 4; r++)
                {
                    for (int c = 0; c < 4; c++)
                    {
                        origCells[r, c] = pixels[r, c].ToString();
                        origColors[r, c] = r == info.FilteredRows - 1 ? RenderHelpers.Cyan.WithAlpha(200) : GrayColor(pixels[r, c] * 2.2);
                    }
                }
                VisualizerPrimitives.DrawMatrixGrid(canvas, leftPanel, ["R0", "R1", "R2", "R3"], ["C0", "C1", "C2", "C3"], origCells, origColors);

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, "Filtered Residual Matrix", info.FilteredRows == 4 ? "Near-zero!" : "Transforming", RenderHelpers.Emerald);
                var resCells = new string[4, 4];
                var resColors = new SKColor[4, 4];
                for (int r = 0; r < 4; r++)
                {
                    for (int c = 0; c < 4; c++)
                    {
                        if (r < info.FilteredRows)
                        {
                            int val = residuals[r, c];
                            resCells[r, c] = val >= 0 ? $"+{val}" : val.ToString();
                            resColors[r, c] = r == info.FilteredRows - 1 && idx < 5
                                ? RenderHelpers.Amber
                                : (Math.Abs(val) <= 5 ? RenderHelpers.Emerald.WithAlpha(190) : RenderHelpers.NodeDefault);
                        }
                        else
                        {
                            resCells[r, c] = "-";
                            resColors[r, c] = SlateBg;
                        }
                    }
                }
                VisualizerPrimitives.DrawMatrixGrid(canvas, rightPanel, rowFilters, ["C0", "C1", "C2", "C3"], resCells, resColors);

                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "PNG Chunk Stream Structure", info.ChunkStage >= 3 ? "CRC-32 OK" : "Building", RenderHelpers.Cyan);
                VisualizerPrimitives.DrawBitBlocks(canvas, botPanel,
                [
                    ("89 50 4E 47", "Signature", RenderHelpers.Emerald),
                    ("IHDR (13B)", "4x4, 8b", RenderHelpers.Cyan),
                    ("Filter Bytes", $"{info.FilteredRows}/4 rows", info.FilteredRows == 4 ? RenderHelpers.Emerald : RenderHelpers.Amber),
                    ("IDAT (DEFLATE)", info.ChunkStage >= 3 ? "LZ77+Huff" : "Pending", info.ChunkStage >= 3 ? RenderHelpers.Emerald : RenderHelpers.NodeDefault),
                    ("CRC-32", info.ChunkStage >= 3 ? "0xA4F2.." : "-", info.ChunkStage >= 3 ? VisualizerPrimitives.Violet : RenderHelpers.NodeDefault),
                    ("IEND", "0 bytes", info.ChunkStage >= 4 ? RenderHelpers.Emerald : RenderHelpers.NodeDefault)
                ], activeIndex: info.ChunkStage);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Active Scanline / Header"),
                    (RenderHelpers.Amber, "Filtered Row Now"),
                    (RenderHelpers.Emerald, "Low Residual / Valid Chunk"),
                    (VisualizerPrimitives.Violet, "CRC-32 Integrity")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 3. Adam7 Algorithm (8x8 Progressive 7-Pass Interlacing)
    // =========================================================================
    private static void GenerateAdam7Algorithm(string outputPath)
    {
        int[,] passMap =
        {
            { 1, 6, 4, 6, 2, 6, 4, 6 },
            { 7, 7, 7, 7, 7, 7, 7, 7 },
            { 5, 6, 5, 6, 5, 6, 5, 6 },
            { 7, 7, 7, 7, 7, 7, 7, 7 },
            { 3, 6, 4, 6, 3, 6, 4, 6 },
            { 7, 7, 7, 7, 7, 7, 7, 7 },
            { 5, 6, 5, 6, 5, 6, 5, 6 },
            { 7, 7, 7, 7, 7, 7, 7, 7 }
        };

        // True 8x8 target color image (vibrant geometric emblem)
        SKColor[,] target = new SKColor[8, 8];
        for (int r = 0; r < 8; r++)
        {
            for (int c = 0; c < 8; c++)
            {
                double dist = Math.Sqrt((r - 3.5) * (r - 3.5) + (c - 3.5) * (c - 3.5));
                if (dist < 1.8)
                    target[r, c] = RenderHelpers.Amber;
                else if (dist < 3.4)
                    target[r, c] = RenderHelpers.Cyan;
                else
                    target[r, c] = new SKColor((byte)(30 + r * 14), (byte)(50 + c * 14), 110);
            }
        }

        string[] passSpecs =
        [
            "Empty buffer (0/64 pixels)",
            "Offset (0,0), Stride (8,8) -> 1/64 (1.6%)",
            "Offset (4,0), Stride (8,8) -> 2/64 (3.1%)",
            "Offset (0,4), Stride (4,8) -> 4/64 (6.3%)",
            "Offset (2,0), Stride (4,4) -> 8/64 (12.5%)",
            "Offset (0,2), Stride (2,4) -> 16/64 (25.0%)",
            "Offset (1,0), Stride (2,2) -> 32/64 (50.0%)",
            "Offset (0,1), Stride (1,2) -> 64/64 (100%)"
        ];

        int[] cumPixels = [0, 1, 2, 4, 8, 16, 32, 64];

        var steps = new List<(int, Action<SKCanvas, SKTypeface, SKTypeface>)>();
        for (int pass = 0; pass <= 7; pass++)
        {
            int p = pass;
            int delay = p == 7 ? 2600 : 950;
            steps.Add((delay, (canvas, _, _) =>
            {
                string title = p == 0 ? "8x8 Pass Matrix M[y%8, x%8]" : $"Decode Pass {p} ({cumPixels[p]}/64 pixels)";
                VisualizerPrimitives.DrawTitleHeader(canvas, "Adam7 Algorithm", p, 8, title, passSpecs[p]);

                var leftPanel = new SKRect(18, 84, 336, 452);
                var midPanel = new SKRect(346, 84, 664, 452);
                var rightPanel = new SKRect(674, 84, 882, 452);

                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, midPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, "8x8 Pass Assignment", p == 0 ? "Passes 1..7" : $"Active: P{p}", RenderHelpers.Amber);
                var mapColors = new SKColor[8, 8];
                var mapText = new string?[8, 8];
                for (int r = 0; r < 8; r++)
                {
                    for (int c = 0; c < 8; c++)
                    {
                        int cellPass = passMap[r, c];
                        mapText[r, c] = cellPass.ToString();
                        mapColors[r, c] = cellPass == p
                            ? RenderHelpers.Amber
                            : cellPass < p
                                ? RenderHelpers.Emerald.WithAlpha(180)
                                : RenderHelpers.NodeDefault;
                    }
                }
                VisualizerPrimitives.DrawPixelGrid(canvas, new SKRect(leftPanel.Left + 18, leftPanel.Top + 42, leftPanel.Right - 18, leftPanel.Bottom - 18), 8, 8, mapColors, mapText);

                VisualizerPrimitives.DrawPanelTitle(canvas, midPanel, "Progressive Image Preview", $"{cumPixels[p] * 100 / 64}%", RenderHelpers.Cyan);
                // Block-fill each received pixel to nearest already-received pixel on grid (standard Adam7 progressive display)
                var preview = new SKColor[8, 8];
                for (int r = 0; r < 8; r++)
                {
                    for (int c = 0; c < 8; c++)
                    {
                        if (p == 0)
                        {
                            preview[r, c] = SlateBg;
                        }
                        else if (passMap[r, c] <= p)
                        {
                            preview[r, c] = target[r, c];
                        }
                        else
                        {
                            // Nearest already-decoded pixel (block fill)
                            int bestDist = int.MaxValue;
                            SKColor fill = SlateBg;
                            for (int rr = 0; rr < 8; rr++)
                            {
                                for (int cc = 0; cc < 8; cc++)
                                {
                                    if (passMap[rr, cc] <= p)
                                    {
                                        int d = (r - rr) * (r - rr) + (c - cc) * (c - cc);
                                        if (d < bestDist || (d == bestDist && rr <= r && cc <= c))
                                        {
                                            bestDist = d;
                                            fill = target[rr, cc].WithAlpha(175);
                                        }
                                    }
                                }
                            }
                            preview[r, c] = fill;
                        }
                    }
                }
                VisualizerPrimitives.DrawPixelGrid(canvas, new SKRect(midPanel.Left + 18, midPanel.Top + 42, midPanel.Right - 18, midPanel.Bottom - 18), 8, 8, preview);

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, "Pass Schedule");
                var rows = new List<(string, string, SKColor?)>
                {
                    ("Current Pass", p == 0 ? "Init" : $"Pass {p} of 7", RenderHelpers.Amber),
                    ("Decoded Pixels", $"{cumPixels[p]} / 64", RenderHelpers.Cyan),
                    ("Completion", $"{cumPixels[p] * 100.0 / 64.0:0.0}%", RenderHelpers.Emerald),
                    ("P1 (0,0) s(8,8)", p >= 1 ? "Done (1 px)" : "Pending", p >= 1 ? RenderHelpers.Emerald : RenderHelpers.TextMuted),
                    ("P2 (4,0) s(8,8)", p >= 2 ? "Done (+1 px)" : "Pending", p >= 2 ? RenderHelpers.Emerald : RenderHelpers.TextMuted),
                    ("P3 (0,4) s(4,8)", p >= 3 ? "Done (+2 px)" : "Pending", p >= 3 ? RenderHelpers.Emerald : RenderHelpers.TextMuted),
                    ("P4 (2,0) s(4,4)", p >= 4 ? "Done (+4 px)" : "Pending", p >= 4 ? RenderHelpers.Emerald : RenderHelpers.TextMuted),
                    ("P5 (0,2) s(2,4)", p >= 5 ? "Done (+8 px)" : "Pending", p >= 5 ? RenderHelpers.Emerald : RenderHelpers.TextMuted),
                    ("P6 (1,0) s(2,2)", p >= 6 ? "Done (+16 px)" : "Pending", p >= 6 ? RenderHelpers.Emerald : RenderHelpers.TextMuted),
                    ("P7 (0,1) s(1,2)", p >= 7 ? "Done (+32 px)" : "Pending", p >= 7 ? RenderHelpers.Emerald : RenderHelpers.TextMuted)
                };
                VisualizerPrimitives.DrawKeyValueLines(canvas, rightPanel, rightPanel.Top + 48, rows, 28f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Amber, "Current Pass Pixels"),
                    (RenderHelpers.Emerald, "Already Decoded"),
                    (RenderHelpers.Cyan, "Interpolated Preview"),
                    (RenderHelpers.NodeDefault, "Pending Pixels")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 4. Fractal Compression (PIFS Domain-to-Range + Contractive IFS Decode)
    // =========================================================================
    private static void GenerateFractalCompression(string outputPath)
    {
        // 8x8 self-similar grayscale target
        double[,] target = new double[8, 8];
        for (int r = 0; r < 8; r++)
        {
            for (int c = 0; c < 8; c++)
            {
                double v = 35.0 + 18.0 * r + 14.0 * c;
                if ((r % 4 == 1 || r % 4 == 2) && (c % 4 == 1 || c % 4 == 2))
                    v += 45.0;
                target[r, c] = Math.Clamp(v, 10, 245);
            }
        }

        // Downsample 8x8 domain block (stride 2x2 average) into 4x4
        double[,] domainDown = new double[4, 4];
        for (int r = 0; r < 4; r++)
            for (int c = 0; c < 4; c++)
                domainDown[r, c] = 0.25 * (target[2 * r, 2 * c] + target[2 * r + 1, 2 * c] + target[2 * r, 2 * c + 1] + target[2 * r + 1, 2 * c + 1]);

        // Fit contractive scale s_b and offset o_b for each 4x4 range quadrant (0..3)
        double[] scales = new double[4];
        double[] offsets = new double[4];
        for (int q = 0; q < 4; q++)
        {
            int r0 = (q / 2) * 4;
            int c0 = (q % 2) * 4;
            double sumD = 0, sumR = 0, sumDD = 0, sumDR = 0;
            for (int r = 0; r < 4; r++)
            {
                for (int c = 0; c < 4; c++)
                {
                    double d = domainDown[r, c];
                    double rv = target[r0 + r, c0 + c];
                    sumD += d;
                    sumR += rv;
                    sumDD += d * d;
                    sumDR += d * rv;
                }
            }
            double denom = 16.0 * sumDD - sumD * sumD;
            double s = Math.Abs(denom) > 1e-6 ? (16.0 * sumDR - sumD * sumR) / denom : 0.5;
            s = Math.Clamp(s, -0.78, 0.78); // strictly contractive |s| < 1
            double o = (sumR - s * sumD) / 16.0;
            scales[q] = s;
            offsets[q] = o;
        }

        // Run real Banach fixed-point iterations from flat initial image A0 = 128
        var iterates = new List<double[,]>();
        var mseHistory = new List<double>();
        double[,] cur = new double[8, 8];
        for (int r = 0; r < 8; r++)
            for (int c = 0; c < 8; c++)
                cur[r, c] = 128.0;

        double CalcMse(double[,] img)
        {
            double e = 0;
            for (int r = 0; r < 8; r++)
                for (int c = 0; c < 8; c++)
                    e += (img[r, c] - target[r, c]) * (img[r, c] - target[r, c]);
            return e / 64.0;
        }

        iterates.Add((double[,])cur.Clone());
        mseHistory.Add(CalcMse(cur));

        for (int iter = 1; iter <= 7; iter++)
        {
            double[,] dom = new double[4, 4];
            for (int r = 0; r < 4; r++)
                for (int c = 0; c < 4; c++)
                    dom[r, c] = 0.25 * (cur[2 * r, 2 * c] + cur[2 * r + 1, 2 * c] + cur[2 * r, 2 * c + 1] + cur[2 * r + 1, 2 * c + 1]);

            double[,] next = new double[8, 8];
            for (int q = 0; q < 4; q++)
            {
                int r0 = (q / 2) * 4;
                int c0 = (q % 2) * 4;
                for (int r = 0; r < 4; r++)
                    for (int c = 0; c < 4; c++)
                        next[r0 + r, c0 + c] = Math.Clamp(scales[q] * dom[r, c] + offsets[q], 0, 255);
            }
            cur = next;
            iterates.Add((double[,])cur.Clone());
            mseHistory.Add(CalcMse(cur));
        }

        int[] showFrames = [0, 1, 2, 3, 4, 5, 7];
        var steps = new List<(int, Action<SKCanvas, SKTypeface, SKTypeface>)>();

        for (int f = 0; f < showFrames.Length; f++)
        {
            int it = showFrames[f];
            int idx = f;
            int delay = f == showFrames.Length - 1 ? 2600 : 1000;
            steps.Add((delay, (canvas, _, _) =>
            {
                string stepTitle = it == 0
                    ? "Start from Arbitrary Flat Seed A0"
                    : $"Apply Contractive PIFS Pass A{it}";
                string detail = it == 0
                    ? $"4 range blocks encoded as (s, o) with |s|<=0.78. Initial MSE={mseHistory[0]:0.0}."
                    : $"Iterate R_q = s_q * Downsample(D) + o_q -> MSE drops to {mseHistory[it]:0.0}.";
                VisualizerPrimitives.DrawTitleHeader(canvas, "Fractal Compression (PIFS / IFS)", idx, showFrames.Length, stepTitle, detail);

                var leftPanel = new SKRect(18, 84, 308, 360);
                var midPanel = new SKRect(318, 84, 608, 360);
                var rightPanel = new SKRect(618, 84, 882, 360);
                var botPanel = new SKRect(18, 370, 882, 452);

                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, midPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, "Target 8x8 Image");
                var tCols = new SKColor[8, 8];
                for (int r = 0; r < 8; r++)
                    for (int c = 0; c < 8; c++)
                        tCols[r, c] = GrayColor(target[r, c]);
                VisualizerPrimitives.DrawPixelGrid(canvas, new SKRect(leftPanel.Left + 24, leftPanel.Top + 42, leftPanel.Right - 24, leftPanel.Bottom - 16), 8, 8, tCols);

                VisualizerPrimitives.DrawPanelTitle(canvas, midPanel, $"IFS Iterate A{it}", $"MSE: {mseHistory[it]:0.0}", RenderHelpers.Emerald);
                var cCols = new SKColor[8, 8];
                for (int r = 0; r < 8; r++)
                    for (int c = 0; c < 8; c++)
                        cCols[r, c] = GrayColor(iterates[it][r, c]);
                VisualizerPrimitives.DrawPixelGrid(canvas, new SKRect(midPanel.Left + 24, midPanel.Top + 42, midPanel.Right - 24, midPanel.Bottom - 16), 8, 8, cCols);

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, "MSE Convergence", "Banach Fixed Point", RenderHelpers.Cyan);
                double maxMse = Math.Max(100.0, mseHistory[0] * 1.1);
                var vp = new PlotViewport(new SKRect(rightPanel.Left + 28, rightPanel.Top + 44, rightPanel.Right - 14, rightPanel.Bottom - 26), 0, 7, 0, maxMse);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "Iteration k", "MSE", false);
                var pts = Enumerable.Range(0, it + 1).Select(k => ((double)k, mseHistory[k])).ToList();
                if (pts.Count >= 2)
                    VisualizerPrimitives.DrawCurve(canvas, vp, pts, RenderHelpers.Cyan, 2.5f);
                VisualizerPrimitives.DrawScatterPoints(canvas, vp, pts.Select(p => (p.Item1, p.Item2, RenderHelpers.Emerald, 4f, (string?)null)).ToList());

                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "Encoded PIFS Transforms (|s| < 1 Contractive)");
                VisualizerPrimitives.DrawBitBlocks(canvas, botPanel,
                [
                    ($"R0: s={scales[0]:0.2f}, o={offsets[0]:0}", "Top-Left 4x4", RenderHelpers.Cyan),
                    ($"R1: s={scales[1]:0.2f}, o={offsets[1]:0}", "Top-Right 4x4", RenderHelpers.Cyan),
                    ($"R2: s={scales[2]:0.2f}, o={offsets[2]:0}", "Bot-Left 4x4", RenderHelpers.Amber),
                    ($"R3: s={scales[3]:0.2f}, o={offsets[3]:0}", "Bot-Right 4x4", RenderHelpers.Emerald)
                ], activeIndex: it > 0 ? (it - 1) % 4 : -1);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.TextPrimary, "Target Image"),
                    (RenderHelpers.Emerald, "Converged Fixed Point"),
                    (RenderHelpers.Cyan, "MSE Decay Curve"),
                    (RenderHelpers.Amber, "Contractive Map (s, o)")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 5. S3 Texture Compression (DXT1 / BC1 4x4 Block Encoding & Decoding)
    // =========================================================================
    private static void GenerateS3TextureCompression(string outputPath)
    {
        // 4x4 texel RGB block
        (int R, int G, int B)[,] texels = new (int, int, int)[4, 4];
        for (int r = 0; r < 4; r++)
        {
            for (int c = 0; c < 4; c++)
            {
                int t = r * 4 + c;
                texels[r, c] = (30 + t * 14, 190 - t * 6, 80 + c * 40);
            }
        }

        // Quantize endpoints to RGB565 and reconstruct 4-color DXT1 palette
        static ushort To565(int r, int g, int b)
        {
            int r5 = Math.Clamp(r >> 3, 0, 31);
            int g6 = Math.Clamp(g >> 2, 0, 63);
            int b5 = Math.Clamp(b >> 3, 0, 31);
            return (ushort)((r5 << 11) | (g6 << 5) | b5);
        }

        static (int R, int G, int B) From565(ushort c)
        {
            int r5 = (c >> 11) & 0x1F;
            int g6 = (c >> 5) & 0x3F;
            int b5 = c & 0x1F;
            return ((r5 << 3) | (r5 >> 2), (g6 << 2) | (g6 >> 4), (b5 << 3) | (b5 >> 2));
        }

        ushort c0Code = To565(240, 100, 200);
        ushort c1Code = To565(30, 190, 80);
        if (c0Code <= c1Code) (c0Code, c1Code) = (c1Code, c0Code);

        var p0 = From565(c0Code);
        var p1 = From565(c1Code);
        var p2 = ((2 * p0.R + p1.R) / 3, (2 * p0.G + p1.G) / 3, (2 * p0.B + p1.B) / 3);
        var p3 = ((p0.R + 2 * p1.R) / 3, (p0.G + 2 * p1.G) / 3, (p0.B + 2 * p1.B) / 3);
        (int R, int G, int B)[] palette = [p0, p1, p2, p3];

        int[,] indices = new int[4, 4];
        (int R, int G, int B)[,] decoded = new (int, int, int)[4, 4];
        for (int r = 0; r < 4; r++)
        {
            for (int c = 0; c < 4; c++)
            {
                var px = texels[r, c];
                int best = 0;
                int bestD = int.MaxValue;
                for (int k = 0; k < 4; k++)
                {
                    int dr = px.R - palette[k].R;
                    int dg = px.G - palette[k].G;
                    int db = px.B - palette[k].B;
                    int d = dr * dr + dg * dg + db * db;
                    if (d < bestD) { bestD = d; best = k; }
                }
                indices[r, c] = best;
                decoded[r, c] = palette[best];
            }
        }

        var stages = new (string Title, string Detail, int Stage)[]
        {
            ("Input 4x4 RGB Texel Block (48 Bytes)", "16 uncompressed 24-bit RGB texels before DXT1 / BC1 block compression.", 0),
            ("Find Bounding RGB565 Endpoints (c0, c1)", $"Pick endpoints c0=0x{c0Code:X4} and c1=0x{c1Code:X4} with c0 > c1 (4-color opaque mode).", 1),
            ("Interpolate 4-Color Local Palette", "Compute c2 = (2*c0 + c1)/3 and c3 = (c0 + 2*c1)/3 in hardware.", 2),
            ("Quantize Each Texel to 2-Bit Index", "Map all 16 texels to nearest palette entry {0, 1, 2, 3} (32 bits total).", 3),
            ("Pack 64-Bit DXT1 Packet (6:1 Ratio)", $"8-byte packet: c0(16b) + c1(16b) + 16x2-bit indices(32b) -> 4 bpp!", 4),
            ("O(1) GPU Random-Access Decode", "Compare original vs decoded 4x4 block. Fixed size gives O(1) texel lookup.", 5)
        };

        var steps = new List<(int, Action<SKCanvas, SKTypeface, SKTypeface>)>();
        for (int s = 0; s < stages.Length; s++)
        {
            int idx = s;
            var st = stages[idx];
            int delay = idx == stages.Length - 1 ? 2600 : 1050;

            steps.Add((delay, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "S3 Texture Compression (DXT1 / BC1)", idx, stages.Length, st.Title, st.Detail);

                var leftPanel = new SKRect(18, 84, 300, 326);
                var midPanel = new SKRect(310, 84, 592, 326);
                var rightPanel = new SKRect(602, 84, 882, 326);
                var botPanel = new SKRect(18, 336, 882, 452);

                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, midPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, "Original 4x4 Texels", "48 Bytes");
                var origCols = new SKColor[4, 4];
                for (int r = 0; r < 4; r++)
                    for (int c = 0; c < 4; c++)
                        origCols[r, c] = new SKColor((byte)texels[r, c].R, (byte)texels[r, c].G, (byte)texels[r, c].B);
                VisualizerPrimitives.DrawPixelGrid(canvas, new SKRect(leftPanel.Left + 34, leftPanel.Top + 42, leftPanel.Right - 34, leftPanel.Bottom - 16), 4, 4, origCols);

                VisualizerPrimitives.DrawPanelTitle(canvas, midPanel, "2-Bit Palette Indices", st.Stage >= 3 ? "Assigned" : "Pending", RenderHelpers.Cyan);
                var idxCells = new string[4, 4];
                var idxFills = new SKColor[4, 4];
                for (int r = 0; r < 4; r++)
                {
                    for (int c = 0; c < 4; c++)
                    {
                        if (st.Stage >= 3)
                        {
                            int k = indices[r, c];
                            idxCells[r, c] = k.ToString();
                            idxFills[r, c] = new SKColor((byte)palette[k].R, (byte)palette[k].G, (byte)palette[k].B);
                        }
                        else
                        {
                            idxCells[r, c] = "?";
                            idxFills[r, c] = RenderHelpers.NodeDefault;
                        }
                    }
                }
                VisualizerPrimitives.DrawMatrixGrid(canvas, midPanel, null, null, idxCells, idxFills);

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, "Decoded 4x4 Block", "8 Bytes (4 bpp)", RenderHelpers.Emerald);
                var decCols = new SKColor[4, 4];
                for (int r = 0; r < 4; r++)
                    for (int c = 0; c < 4; c++)
                        decCols[r, c] = st.Stage >= 5
                            ? new SKColor((byte)decoded[r, c].R, (byte)decoded[r, c].G, (byte)decoded[r, c].B)
                            : SlateBg;
                VisualizerPrimitives.DrawPixelGrid(canvas, new SKRect(rightPanel.Left + 34, rightPanel.Top + 42, rightPanel.Right - 34, rightPanel.Bottom - 16), 4, 4, decCols);

                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "DXT1 Palette & 64-Bit Packet");
                var palFills = new SKColor[4];
                var palLabels = new string[4];
                for (int k = 0; k < 4; k++)
                {
                    bool active = st.Stage >= 2 || (st.Stage == 1 && k < 2);
                    palFills[k] = active ? new SKColor((byte)palette[k].R, (byte)palette[k].G, (byte)palette[k].B) : RenderHelpers.NodeDefault;
                    palLabels[k] = active ? $"c{k}" : "-";
                }
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(botPanel.Left + 18, botPanel.Top + 40, 360, botPanel.Bottom - 14), palLabels, palFills, ["End0", "End1", "2/3+1/3", "1/3+2/3"]);

                VisualizerPrimitives.DrawBitBlocks(canvas, new SKRect(370, botPanel.Top, botPanel.Right - 10, botPanel.Bottom),
                [
                    ($"c0: 0x{c0Code:X4}", "16 bits", st.Stage >= 1 ? RenderHelpers.Cyan : RenderHelpers.NodeDefault),
                    ($"c1: 0x{c1Code:X4}", "16 bits", st.Stage >= 1 ? RenderHelpers.Amber : RenderHelpers.NodeDefault),
                    ("16 x 2b Idx", "32 bits", st.Stage >= 4 ? RenderHelpers.Emerald : RenderHelpers.NodeDefault)
                ], activeIndex: st.Stage >= 4 ? 2 : (st.Stage >= 1 ? 0 : -1));

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "RGB565 Endpoint c0"),
                    (RenderHelpers.Amber, "RGB565 Endpoint c1"),
                    (RenderHelpers.Emerald, "2-Bit Quantized Indices"),
                    (RenderHelpers.TextMuted, "64-Bit Fixed Block")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 6. FLAC (Stereo Mid/Side + Order-2 Fixed LPC + Rice Coding)
    // =========================================================================
    private static void GenerateFlac(string outputPath)
    {
        int[] L = [100, 118, 134, 148, 159, 166, 169, 168];
        int[] R = [96, 112, 129, 144, 154, 162, 166, 164];
        int n = L.Length;

        int[] M = new int[n];
        int[] S = new int[n];
        int[] predM = new int[n];
        int[] resM = new int[n];
        int[] zzM = new int[n];

        for (int i = 0; i < n; i++)
        {
            M[i] = (L[i] + R[i]) >> 1;
            S[i] = L[i] - R[i];
        }
        for (int i = 0; i < n; i++)
        {
            predM[i] = i >= 2 ? 2 * M[i - 1] - M[i - 2] : (i == 1 ? M[0] : 0);
            resM[i] = M[i] - predM[i];
            zzM[i] = ZigZag(resM[i]);
        }

        // Total Rice bits at k=2 for residuals[2..7]
        int riceBitsK2 = 0;
        for (int i = 2; i < n; i++)
            riceBitsK2 += (zzM[i] >> 2) + 1 + 2;

        var stages = new (string Title, string Detail, int Stage)[]
        {
            ("fLaC Frame Sync & Stereo PCM Input", $"Read {n} stereo 16-bit PCM samples (256 raw bits).", 0),
            ("Stereo Mid/Side Decorrelation", "M = floor((L+R)/2), S = L - R. Side channel drops to [4..6]!", 1),
            ("Fixed Order-2 Polynomial Prediction", "Predict M_hat[n] = 2*M[n-1] - M[n-2] on warm-up samples.", 2),
            ("Compute Small Integer Residuals", $"e[n] = M[n] - M_hat[n] -> [{string.Join(",", resM[2..])}] clustered near 0.", 3),
            ("ZigZag Fold & Optimal Rice Parameter k=2", $"Signed residuals folded to unsigned z=[{string.Join(",", zzM[2..])}].", 4),
            ("Rice Bitstream + CRC-16 Frame Footer", $"Encode residuals in {riceBitsK2} bits (vs 96 raw bits) + CRC-16.", 5),
            ("Bit-Exact Round-Trip Decode Verified", "R = M - floor(S/2), L = R + S -> 0 sample error (100% lossless).", 6)
        };

        var steps = new List<(int, Action<SKCanvas, SKTypeface, SKTypeface>)>();
        for (int s = 0; s < stages.Length; s++)
        {
            int idx = s;
            var st = stages[idx];
            int delay = idx == stages.Length - 1 ? 2600 : 1000;

            Action<SKCanvas, SKTypeface, SKTypeface> draw = (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "FLAC (Free Lossless Audio Codec)", idx, stages.Length, st.Title, st.Detail);

                var topPanel = new SKRect(18, 84, 882, 184);
                var leftPanel = new SKRect(18, 194, 460, 452);
                var rightPanel = new SKRect(470, 194, 882, 452);

                RenderHelpers.DrawRoundedPanel(canvas, topPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, topPanel, "FLAC Encoding Pipeline");
                VisualizerPrimitives.DrawPipelineFlow(canvas, topPanel,
                [
                    ("PCM (L,R)", $"{n} samples", st.Stage == 0, st.Stage > 0),
                    ("Mid/Side", $"S max={S.Max()}", st.Stage == 1, st.Stage > 1),
                    ("Order-2 LPC", "2x[n-1]-x[n-2]", st.Stage is 2 or 3, st.Stage > 3),
                    ("Rice k=2", $"{riceBitsK2} bits", st.Stage is 4 or 5, st.Stage > 5),
                    ("CRC-16 Verify", st.Stage >= 6 ? "Err=0" : "Pending", st.Stage >= 6, st.Stage >= 6)
                ]);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, st.Stage >= 3 ? "Signal M vs Residual e[n]" : "Stereo Channels L, R & Side S");
                var vp = new PlotViewport(new SKRect(leftPanel.Left + 28, leftPanel.Top + 40, leftPanel.Right - 16, leftPanel.Bottom - 26), 0, n - 1, -15, 185);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "Sample n", "Amplitude", true);
                VisualizerPrimitives.DrawCurve(canvas, vp, Enumerable.Range(0, n).Select(i => ((double)i, (double)L[i])).ToArray(), RenderHelpers.Cyan, 2.3f);
                if (st.Stage >= 1)
                    VisualizerPrimitives.DrawCurve(canvas, vp, Enumerable.Range(0, n).Select(i => ((double)i, (double)S[i])).ToArray(), RenderHelpers.Amber, 2.2f);
                if (st.Stage >= 3)
                    VisualizerPrimitives.DrawCurve(canvas, vp, Enumerable.Range(2, n - 2).Select(i => ((double)i, (double)resM[i])).ToArray(), RenderHelpers.Emerald, 2.5f);

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, st.Stage >= 4 ? "Rice Coding (k = 2)" : "Frame Data Snapshot");
                if (st.Stage < 4)
                {
                    var bars = st.Stage == 0 ? L : (st.Stage == 1 ? S : resM.Select(Math.Abs).ToArray());
                    var bStates = bars.Select((_, i) => i < 2 ? BarCellState.Pivot : BarCellState.Active).ToArray();
                    VisualizerPrimitives.DrawBarArray(canvas, rightPanel, bars, Math.Max(10, bars.Max()), bStates);
                }
                else
                {
                    var blocks = new List<(string, string, SKColor)>();
                    for (int i = 2; i < n; i++)
                    {
                        var (_, _, bits) = EncodeRice(zzM[i], 2);
                        blocks.Add((bits, $"e={resM[i]}->z={zzM[i]}", st.Stage >= 6 ? RenderHelpers.Emerald : RenderHelpers.Cyan));
                    }
                    VisualizerPrimitives.DrawBitBlocks(canvas, rightPanel, blocks, activeIndex: st.Stage == 5 ? 2 : -1);
                }

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Left / Mid Signal"),
                    (RenderHelpers.Amber, "Side Channel S=L-R"),
                    (RenderHelpers.Emerald, "Prediction Residual / Rice Bits"),
                    (VisualizerPrimitives.Violet, "Warm-up Samples")
                ]);
            };
            steps.Add((1000, draw));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 7. Apple Lossless (ALAC: Decorrelation + Adaptive FIR + Golomb-Rice)
    // =========================================================================
    private static void GenerateAppleLossless(string outputPath)
    {
        int[] L = [80, 96, 114, 130, 142, 150, 153, 151];
        int[] R = [72, 87, 106, 121, 134, 142, 146, 144];
        int n = L.Length;

        // ALAC integer channel mixing: R' = L - R, L' = L - ((m * R') >> 2), m = 2
        int[] rp = new int[n];
        int[] lp = new int[n];
        for (int i = 0; i < n; i++)
        {
            rp[i] = L[i] - R[i];
            lp[i] = L[i] - ((2 * rp[i]) >> 2);
        }

        // Adaptive 2-tap sign-LMS integer predictor on lp
        int w1 = 256, w2 = 0; // scaled by 2^8 = 256
        int[] pred = new int[n];
        int[] err = new int[n];
        int[] w1Hist = new int[n];
        int[] kAdapt = new int[n];
        int meanAbs = 8;
        for (int i = 0; i < n; i++)
        {
            int x1 = i >= 1 ? lp[i - 1] : 0;
            int x2 = i >= 2 ? lp[i - 2] : 0;
            pred[i] = (w1 * x1 + w2 * x2) >> 8;
            err[i] = lp[i] - pred[i];
            int sgnE = Math.Sign(err[i]);
            if (i >= 1) w1 += 16 * sgnE * Math.Sign(x1);
            if (i >= 2) w2 += 16 * sgnE * Math.Sign(x2);
            w1Hist[i] = w1;
            meanAbs = (meanAbs * 3 + Math.Abs(err[i])) / 4;
            kAdapt[i] = Math.Clamp((int)Math.Floor(Math.Log2(Math.Max(1, meanAbs))), 1, 5);
        }

        var stages = new (string Title, string Detail, int Stage)[]
        {
            ("ALAC Stereo Input (MP4 / .m4a)", "4096-sample frames preserve 16-32 bit PCM bit-for-bit.", 0),
            ("Integer Channel Mixing (m=2, w=2)", "R' = L - R, L' = L - floor(m*R'/4) concentrates stereo energy.", 1),
            ("Adaptive FIR Predictor (2-Tap Sign-LMS)", $"Predict x_hat[n] = (w1*x[n-1] + w2*x[n-2])/256; w1 adapts -> {w1Hist[3]}.", 2),
            ("LMS Weights Track Waveform Slope", $"Residual errors shrink as w1 adapts to {w1Hist[^1]} -> e=[{string.Join(",", err[2..])}].", 3),
            ("ZigZag Signed-to-Unsigned Mapping", "Map e >= 0 -> 2e, e < 0 -> -2e - 1 for non-negative coding.", 4),
            ("Adaptive Golomb-Rice Parameter k", $"Rice parameter k adapts sample-by-sample (k = {kAdapt[^1]}) from history.", 5),
            ("Exact ALAC Frame Reconstruction", "Symmetric FIR weights + inverse mixing recover exact L and R.", 6)
        };

        var steps = new List<(int, Action<SKCanvas, SKTypeface, SKTypeface>)>();
        for (int s = 0; s < stages.Length; s++)
        {
            int idx = s;
            var st = stages[idx];
            int delay = idx == stages.Length - 1 ? 2600 : 1000;

            Action<SKCanvas, SKTypeface, SKTypeface> draw = (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Apple Lossless (ALAC)", idx, stages.Length, st.Title, st.Detail);

                var leftPanel = new SKRect(18, 84, 468, 326);
                var rightPanel = new SKRect(478, 84, 882, 326);
                var botPanel = new SKRect(18, 336, 882, 452);

                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, "Signal vs Predicted & Residual");
                var vp = new PlotViewport(new SKRect(leftPanel.Left + 28, leftPanel.Top + 40, leftPanel.Right - 16, leftPanel.Bottom - 26), 0, n - 1, -20, 170);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "Sample n", "PCM", true);
                VisualizerPrimitives.DrawCurve(canvas, vp, Enumerable.Range(0, n).Select(i => ((double)i, (double)L[i])).ToArray(), RenderHelpers.Cyan, 2.4f);
                if (st.Stage >= 2)
                    VisualizerPrimitives.DrawCurve(canvas, vp, Enumerable.Range(0, n).Select(i => ((double)i, (double)pred[i])).ToArray(), RenderHelpers.Amber, 2.1f, dashed: true);
                if (st.Stage >= 3)
                    VisualizerPrimitives.DrawCurve(canvas, vp, Enumerable.Range(2, n - 2).Select(i => ((double)i, (double)err[i])).ToArray(), RenderHelpers.Emerald, 2.5f);

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, st.Stage >= 4 ? "Adaptive Rice Stream" : "Residual Magnitude |e[n]|");
                if (st.Stage < 4)
                {
                    int[] vals = st.Stage == 0 ? L : (st.Stage == 1 ? rp : err.Select(Math.Abs).ToArray());
                    var bStates = vals.Select((_, i) => st.Stage >= 3 && i >= 2 ? BarCellState.Sorted : BarCellState.Active).ToArray();
                    VisualizerPrimitives.DrawBarArray(canvas, rightPanel, vals, Math.Max(12, vals.Max()), bStates);
                }
                else
                {
                    var blocks = new List<(string, string, SKColor)>();
                    for (int i = 2; i < n; i++)
                    {
                        int z = ZigZag(err[i]);
                        var (_, _, bits) = EncodeRice(z, kAdapt[i]);
                        blocks.Add((bits, $"k={kAdapt[i]} z={z}", st.Stage >= 6 ? RenderHelpers.Emerald : RenderHelpers.Cyan));
                    }
                    VisualizerPrimitives.DrawBitBlocks(canvas, rightPanel, blocks, activeIndex: st.Stage == 5 ? 3 : -1);
                }

                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "Adaptive LMS State & Mixing Telemetry");
                VisualizerPrimitives.DrawPipelineFlow(canvas, botPanel,
                [
                    ("Mix (L,R)->(L',R')", $"m=2, R'max={rp.Max()}", st.Stage == 1, st.Stage > 1),
                    ("Sign-LMS Weights", $"w1={w1Hist[Math.Min(idx, n - 1)]}/256", st.Stage is 2 or 3, st.Stage > 3),
                    ("ZigZag(e)", $"z max={err[2..].Select(ZigZag).Max()}", st.Stage == 4, st.Stage > 4),
                    ("Adaptive Rice k", $"k={kAdapt[Math.Min(idx, n - 1)]}", st.Stage == 5, st.Stage > 5),
                    ("Decode Exact", st.Stage >= 6 ? "Bit-Exact" : "Pending", st.Stage >= 6, st.Stage >= 6)
                ]);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Input Signal L / L'"),
                    (RenderHelpers.Amber, "FIR Prediction x_hat"),
                    (RenderHelpers.Emerald, "Small Residual / Encoded")
                ]);
            };
            steps.Add((1000, draw));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 8. WavPack (Integer Decorrelation + Hybrid Lossy .wv + Correction .wvc)
    // =========================================================================
    private static void GenerateWavPack(string outputPath)
    {
        int[] samples = [120, 145, 168, 184, 192, 190, 179, 162];
        int n = samples.Length;

        // Second-order integer predictor + residual
        int[] pred = new int[n];
        int[] res = new int[n];
        for (int i = 0; i < n; i++)
        {
            pred[i] = i >= 2 ? 2 * samples[i - 1] - samples[i - 2] : (i == 1 ? samples[0] : 0);
            res[i] = samples[i] - pred[i];
        }

        // Hybrid split: quantize residual by dropping 2 LSBs (shift 2) -> .wv base + .wvc correction
        int[] wvQuant = new int[n];
        int[] wvcCorr = new int[n];
        int[] lossyRecon = new int[n];
        for (int i = 0; i < n; i++)
        {
            if (i < 2)
            {
                wvQuant[i] = res[i];
                wvcCorr[i] = 0;
                lossyRecon[i] = samples[i];
            }
            else
            {
                wvQuant[i] = res[i] >> 2;
                wvcCorr[i] = res[i] & 0x3;
                int p = 2 * lossyRecon[i - 1] - lossyRecon[i - 2];
                lossyRecon[i] = p + (wvQuant[i] << 2);
            }
        }

        var stages = new (string Title, string Detail, int Stage)[]
        {
            ("100% Integer PCM Audio Input", "WavPack avoids floats so every CPU produces bit-identical output.", 0),
            ("Integer Adaptive Decorrelation", "Predict x_hat[n] = 2*x[n-1] - x[n-2] (or LMS shift-10 taps).", 1),
            ("Low-Latency Residual Extraction", $"Residuals e = [{string.Join(",", res[2..])}] ready without block lookahead.", 2),
            ("Unary Bit-Width & Significant Bits", "Group each residual by leading-zero bit-width for direct streaming.", 3),
            ("Hybrid Split: .wv Base + .wvc Correction", "Truncate 2 LSBs into lossy .wv; store exact LSBs in .wvc file.", 4),
            ("Standalone .wv Lossy Playback", "Decoding .wv alone reconstructs smooth audio with small quant drift.", 5),
            ("Combined .wv + .wvc = Exact Lossless", "Adding .wvc correction bits + CRC-32 restores 0-error PCM.", 6)
        };

        var steps = new List<(int, Action<SKCanvas, SKTypeface, SKTypeface>)>();
        for (int s = 0; s < stages.Length; s++)
        {
            int idx = s;
            var st = stages[idx];
            int delay = idx == stages.Length - 1 ? 2600 : 1000;

            Action<SKCanvas, SKTypeface, SKTypeface> draw = (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "WavPack (Lossless & Hybrid Codec)", idx, stages.Length, st.Title, st.Detail);

                var leftPanel = new SKRect(18, 84, 468, 324);
                var rightPanel = new SKRect(478, 84, 882, 324);
                var botPanel = new SKRect(18, 334, 882, 452);

                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, "Waveform & Hybrid Reconstruction");
                var vp = new PlotViewport(new SKRect(leftPanel.Left + 28, leftPanel.Top + 40, leftPanel.Right - 16, leftPanel.Bottom - 26), 0, n - 1, 90, 210);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "Sample n", "Amplitude", false);
                VisualizerPrimitives.DrawCurve(canvas, vp, Enumerable.Range(0, n).Select(i => ((double)i, (double)samples[i])).ToArray(), RenderHelpers.Cyan, 2.5f);
                if (st.Stage == 5)
                    VisualizerPrimitives.DrawCurve(canvas, vp, Enumerable.Range(0, n).Select(i => ((double)i, (double)lossyRecon[i])).ToArray(), RenderHelpers.Amber, 2.3f, dashed: true);
                if (st.Stage >= 6)
                    VisualizerPrimitives.DrawCurve(canvas, vp, Enumerable.Range(0, n).Select(i => ((double)i, (double)samples[i])).ToArray(), RenderHelpers.Emerald, 2.5f, dashed: true);

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, "Hybrid Bitstream Split (.wv / .wvc)");
                var blocks = new List<(string, string, SKColor)>();
                for (int i = 2; i < n; i++)
                {
                    string tag = st.Stage >= 4 ? $"wv:{wvQuant[i]} | wvc:{wvcCorr[i]}" : $"e[{i}]={res[i]}";
                    SKColor col = st.Stage >= 6 ? RenderHelpers.Emerald : (st.Stage >= 4 ? RenderHelpers.Amber : RenderHelpers.Cyan);
                    blocks.Add(($"n={i}: {res[i]}", tag, col));
                }
                VisualizerPrimitives.DrawBitBlocks(canvas, rightPanel, blocks, activeIndex: st.Stage is 4 or 5 ? 2 : -1);

                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "Dual-File Hybrid Architecture");
                VisualizerPrimitives.DrawPipelineFlow(canvas, botPanel,
                [
                    ("Integer LMS", "x_hat = 2x1 - x2", st.Stage == 1, st.Stage > 1),
                    ("Unary Bit-Width", "Zero-latency", st.Stage is 2 or 3, st.Stage > 3),
                    (".wv (Lossy)", "MSBs (playable)", st.Stage is 4 or 5, st.Stage > 5),
                    (".wvc (Correction)", "2 LSBs/sample", st.Stage == 4, st.Stage > 4),
                    ("Lossless Out", st.Stage >= 6 ? "CRC OK, Err=0" : "Pending", st.Stage >= 6, st.Stage >= 6)
                ]);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Original PCM"),
                    (RenderHelpers.Amber, "Lossy .wv Stream"),
                    (RenderHelpers.Emerald, "Exact .wv + .wvc Restore")
                ]);
            };
            steps.Add((1000, draw));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 9. Monkey's Audio (.ape: Stereo Lifting + Cascaded Filters + Range Coder)
    // =========================================================================
    private static void GenerateMonkeysAudio(string outputPath)
    {
        int[] L = [150, 162, 173, 181, 186, 188, 185, 178];
        int[] R = [142, 154, 166, 174, 178, 180, 178, 170];
        int n = L.Length;

        int[] Y = new int[n];
        int[] X = new int[n];
        int[] stage1 = new int[n];
        int[] stage2 = new int[n];

        for (int i = 0; i < n; i++)
        {
            Y[i] = L[i] - R[i];
            X[i] = R[i] + (Y[i] >> 1);
            stage1[i] = i == 0 ? X[0] : X[i] - X[i - 1];
        }

        // Stage 2: 2-tap adaptive filter on stage1
        int w = 128;
        for (int i = 0; i < n; i++)
        {
            int p = i > 0 ? (w * stage1[i - 1]) >> 8 : 0;
            stage2[i] = i == 0 ? stage1[0] : stage1[i] - p;
            if (i > 0) w += 12 * Math.Sign(stage2[i]) * Math.Sign(stage1[i - 1]);
        }

        // Range coder interval narrowing over 4 residual symbols
        (double Lo, double Hi, string Sym)[] rangeSteps =
        [
            (0.0, 1.0, "Init [0, 1)"),
            (0.25, 0.75, "e=0 (p=0.50)"),
            (0.375, 0.625, "e=1 (p=0.50)"),
            (0.4375, 0.5625, "e=0 (p=0.50)"),
            (0.4688, 0.5313, "e=-1 (p=0.50)")
        ];

        var stages = new (string Title, string Detail, int Stage)[]
        {
            ("Monkey's Audio (.ape) Input Frame", "Symmetric high-ratio lossless audio codec.", 0),
            ("Stereo Mid-Side Lifting (X, Y)", "Y = L - R, X = R + floor(Y/2) isolates shared center.", 1),
            ("Stage 1: Fixed 1st-Order Prediction", $"Difference X[n] - X[n-1] -> residuals [{string.Join(",", stage1[1..])}].", 2),
            ("Stage 2: Adaptive Sign-LMS Whitening", $"Deep adaptive filter shrinks residuals -> [{string.Join(",", stage2[1..])}].", 3),
            ("Range Coder Interval Subdivision (Step 1)", "Narrow [low, range) using empirical residual probabilities.", 4),
            ("Range Coder Sub-Interval Tightening", "Fractional bits beat Huffman/Rice (~50% raw PCM size).", 5),
            ("Symmetric Decode & CRC-32 / MD5 Verified", "Decoder runs identical filter + range decode -> 0 error.", 6)
        };

        var steps = new List<(int, Action<SKCanvas, SKTypeface, SKTypeface>)>();
        for (int s = 0; s < stages.Length; s++)
        {
            int idx = s;
            var st = stages[idx];
            int delay = idx == stages.Length - 1 ? 2600 : 1000;

            steps.Add((delay, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Monkey's Audio (.ape)", idx, stages.Length, st.Title, st.Detail);

                var leftPanel = new SKRect(18, 84, 468, 326);
                var rightPanel = new SKRect(478, 84, 882, 326);
                var botPanel = new SKRect(18, 336, 882, 452);

                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, "Residual Variance Reduction");
                int[] bars = st.Stage switch
                {
                    0 => L,
                    1 => Y,
                    2 => stage1[1..].Select(Math.Abs).ToArray(),
                    _ => stage2[1..].Select(Math.Abs).ToArray()
                };
                var bStates = bars.Select((_, i) => st.Stage >= 3 ? BarCellState.Sorted : BarCellState.Active).ToArray();
                VisualizerPrimitives.DrawBarArray(canvas, leftPanel, bars, Math.Max(8, bars.Max()), bStates);

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, "Adaptive Range Coder [low, hi)");
                int rIdx = st.Stage switch { <= 3 => 0, 4 => 2, 5 => 4, _ => 4 };
                var curR = rangeSteps[rIdx];
                var labels = rangeSteps.Take(rIdx + 1).Select(x => $"[{x.Lo:0.000}, {x.Hi:0.000})").ToArray();
                var fills = rangeSteps.Take(rIdx + 1).Select((_, i) => i == rIdx ? RenderHelpers.Emerald : RenderHelpers.Cyan).ToArray();
                var tags = rangeSteps.Take(rIdx + 1).Select(x => x.Sym).ToArray();
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(rightPanel.Left + 14, rightPanel.Top + 60, rightPanel.Right - 14, rightPanel.Bottom - 40), labels, fills, tags);

                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "Symmetric Codec Pipeline");
                VisualizerPrimitives.DrawPipelineFlow(canvas, botPanel,
                [
                    ("Lifting (X,Y)", $"Y max={Y.Max()}", st.Stage == 1, st.Stage > 1),
                    ("Fixed Diff", $"Max |e|={stage1[1..].Max(Math.Abs)}", st.Stage == 2, st.Stage > 2),
                    ("Adaptive Filter", $"Max |e|={stage2[1..].Max(Math.Abs)}", st.Stage == 3, st.Stage > 3),
                    ("Range Coder", $"Width={curR.Hi - curR.Lo:0.000}", st.Stage is 4 or 5, st.Stage > 5),
                    ("CRC32 + MD5", st.Stage >= 6 ? "Verified" : "Pending", st.Stage >= 6, st.Stage >= 6)
                ]);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Active Stage / Range"),
                    (RenderHelpers.Emerald, "Whitened Residual / Verified"),
                    (RenderHelpers.TextMuted, "Symmetric Decoder Path")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 10. OptimFROG (Cascaded Adaptive Predictors + DualStream)
    // =========================================================================
    private static void GenerateOptimFrog(string outputPath)
    {
        int[] L = [100, 125, 148, 166, 178, 184, 182, 173];
        int[] R = [92, 117, 140, 158, 170, 175, 174, 165];
        int n = L.Length;

        int[] side = new int[n];
        int[] mid = new int[n];
        int[] e1 = new int[n];
        int[] e2 = new int[n];
        int[] e3 = new int[n];

        for (int i = 0; i < n; i++)
        {
            side[i] = L[i] - R[i];
            mid[i] = R[i] + (side[i] >> 1);
            e1[i] = i == 0 ? mid[0] : mid[i] - mid[i - 1];
            e2[i] = i >= 2 ? mid[i] - (2 * mid[i - 1] - mid[i - 2]) : e1[i];
        }
        int w = 64;
        for (int i = 0; i < n; i++)
        {
            int corr = i >= 1 ? (w * e2[i - 1]) >> 8 : 0;
            e3[i] = i >= 2 ? e2[i] - corr : e2[i];
            if (i >= 1) w += 16 * Math.Sign(e3[i]) * Math.Sign(e2[i - 1]);
        }

        var stages = new (string Title, string Detail, int Stage)[]
        {
            ("OptimFROG (.ofr) Input PCM", "Engineered for maximum lossless ratio via deep prediction cascades.", 0),
            ("Stereo Lifting Decorrelation", $"side = L - R (all ~8), mid = R + (side >> 1).", 1),
            ("Cascade Stage 1: Order-1 Prediction", $"1st-order delta drops peak to {e1[2..].Max(Math.Abs)}.", 2),
            ("Cascade Stage 2: Order-2 Extrapolation", $"2nd-order predictor drops peak to {e2[2..].Max(Math.Abs)}.", 3),
            ("Cascade Stage 3: Adaptive Whitening", $"Adaptive tap flattens residual spectrum -> peak {e3[2..].Max(Math.Abs)}!", 4),
            ("DualStream (.ofs + .ofc) & Bit Packing", "Optional lossy .ofs base + .ofc correction stream for bit-exactness.", 5),
            ("Bit-Exact Reconstruction Verified", "Cascaded predictors invert cleanly -> 0 bit loss.", 6)
        };

        var steps = new List<(int, Action<SKCanvas, SKTypeface, SKTypeface>)>();
        for (int s = 0; s < stages.Length; s++)
        {
            int idx = s;
            var st = stages[idx];
            int delay = idx == stages.Length - 1 ? 2600 : 1000;

            steps.Add((delay, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "OptimFROG (.ofr / .ofs + .ofc)", idx, stages.Length, st.Title, st.Detail);

                var leftPanel = new SKRect(18, 84, 468, 326);
                var rightPanel = new SKRect(478, 84, 882, 326);
                var botPanel = new SKRect(18, 336, 882, 452);

                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, "Predictor Cascade Residual Bars");
                int[] activeArr = st.Stage switch
                {
                    0 => mid[2..],
                    1 => side[2..],
                    2 => e1[2..].Select(Math.Abs).ToArray(),
                    3 => e2[2..].Select(Math.Abs).ToArray(),
                    _ => e3[2..].Select(Math.Abs).ToArray()
                };
                var bStates = activeArr.Select(_ => st.Stage >= 4 ? BarCellState.Sorted : BarCellState.Active).ToArray();
                VisualizerPrimitives.DrawBarArray(canvas, leftPanel, activeArr, Math.Max(8, activeArr.Max()), bStates, ["n=2", "n=3", "n=4", "n=5", "n=6", "n=7"]);

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, "Residual Energy Decay Across Stages");
                var vp = new PlotViewport(new SKRect(rightPanel.Left + 28, rightPanel.Top + 42, rightPanel.Right - 16, rightPanel.Bottom - 26), 0, 3, 0, 200);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "Cascade Stage", "Max |e|", false);
                var energyPts = new List<(double X, double Y)>
                {
                    (0, mid[2..].Max()),
                    (1, e1[2..].Max(Math.Abs)),
                    (2, e2[2..].Max(Math.Abs)),
                    (3, e3[2..].Max(Math.Abs))
                };
                int visiblePts = Math.Clamp(st.Stage, 1, 4);
                var subPts = energyPts.Take(visiblePts).ToList();
                if (subPts.Count >= 2)
                    VisualizerPrimitives.DrawCurve(canvas, vp, subPts, RenderHelpers.Emerald, 2.5f);
                VisualizerPrimitives.DrawScatterPoints(canvas, vp, subPts.Select(p => (p.X, p.Y, RenderHelpers.Cyan, 4.5f, $"{p.Y:0}")).ToList());

                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "OptimFROG Compression Modes");
                VisualizerPrimitives.DrawBitBlocks(canvas, botPanel,
                [
                    ("Mid/Side", "Lifting", st.Stage >= 1 ? RenderHelpers.Emerald : RenderHelpers.NodeDefault),
                    ("Cascade 1..3", "Whitening", st.Stage >= 4 ? RenderHelpers.Emerald : RenderHelpers.Amber),
                    (".ofs Base", "Lossy stream", st.Stage >= 5 ? RenderHelpers.Amber : RenderHelpers.NodeDefault),
                    (".ofc Corr", "Exact LSBs", st.Stage >= 5 ? RenderHelpers.Cyan : RenderHelpers.NodeDefault),
                    (".ofr Lossless", st.Stage >= 6 ? "Bit-Exact" : "Pending", st.Stage >= 6 ? RenderHelpers.Emerald : RenderHelpers.NodeDefault)
                ], activeIndex: Math.Min(4, st.Stage));

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Amber, "Intermediate Cascade / .ofs"),
                    (RenderHelpers.Emerald, "Whitened Residual / Lossless"),
                    (RenderHelpers.Cyan, "Energy Curve / .ofc")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 11. TTA (The True Audio: Pre-emphasis + Adaptive Filter + Rice)
    // =========================================================================
    private static void GenerateTta(string outputPath)
    {
        int[] L = [90, 112, 136, 158, 174, 184, 186, 180];
        int[] R = [84, 106, 130, 152, 168, 178, 180, 174];
        int n = L.Length;

        int[] delta = new int[n];
        int[] mid = new int[n];
        int[] pre = new int[n];
        int[] res = new int[n];
        int[] kHist = new int[n];

        for (int i = 0; i < n; i++)
        {
            delta[i] = R[i] - L[i];
            mid[i] = L[i] + (delta[i] >> 1);
            // Fixed pre-emphasis filter: x'[n] = x[n] - ((3*x[n-1]) >> 2)
            pre[i] = i == 0 ? mid[0] : mid[i] - ((3 * mid[i - 1]) >> 2);
        }

        int w1 = 64, w2 = -16;
        int sumErr = 16;
        for (int i = 0; i < n; i++)
        {
            int p = i >= 2 ? (w1 * pre[i - 1] + w2 * pre[i - 2]) >> 8 : (i == 1 ? pre[0] : 0);
            res[i] = pre[i] - p;
            if (i >= 2)
            {
                w1 += 12 * Math.Sign(res[i]) * Math.Sign(pre[i - 1]);
                w2 += 12 * Math.Sign(res[i]) * Math.Sign(pre[i - 2]);
            }
            sumErr = (sumErr * 3 + Math.Abs(res[i]) * 2) / 4;
            kHist[i] = Math.Clamp((int)Math.Floor(Math.Log2(Math.Max(1, sumErr))), 1, 5);
        }

        var stages = new (string Title, string Detail, int Stage)[]
        {
            ("TTA Independent Frame & Seek Table", "1.04s frames indexed by seek table give O(1) random seek.", 0),
            ("Invertible Stereo Decorrelation", "delta = R - L (= -6), M = L + floor(delta / 2).", 1),
            ("Fixed Pre-Emphasis Filter", "Flatten low-frequency slope: x'[n] = x[n] - (3/4)*x[n-1].", 2),
            ("Adaptive FIR Predictor (Sign-LMS)", $"Predict x_hat from decoded history -> small residuals [{string.Join(",", res[2..])}].", 3),
            ("Adaptive Golomb-Rice Coding", $"Update Rice parameter k dynamically (k -> {kHist[^1]}) from error sum.", 4),
            ("CRC-32 Protected Seekable Frame", "Emit compact Rice bits + CRC-32 checksum into seekable block.", 5),
            ("Real-Time Bit-Exact Decode Verified", "Invert FIR + pre-emphasis + stereo transform -> 0 error.", 6)
        };

        var steps = new List<(int, Action<SKCanvas, SKTypeface, SKTypeface>)>();
        for (int s = 0; s < stages.Length; s++)
        {
            int idx = s;
            var st = stages[idx];
            int delay = idx == stages.Length - 1 ? 2600 : 1000;

            Action<SKCanvas, SKTypeface, SKTypeface> draw = (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "TTA (The True Audio)", idx, stages.Length, st.Title, st.Detail);

                var leftPanel = new SKRect(18, 84, 468, 326);
                var rightPanel = new SKRect(478, 84, 882, 326);
                var botPanel = new SKRect(18, 336, 882, 452);

                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, "Pre-Emphasis & FIR Residuals");
                var vp = new PlotViewport(new SKRect(leftPanel.Left + 28, leftPanel.Top + 40, leftPanel.Right - 16, leftPanel.Bottom - 26), 0, n - 1, -20, 200);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "Sample n", "Amplitude", true);
                VisualizerPrimitives.DrawCurve(canvas, vp, Enumerable.Range(0, n).Select(i => ((double)i, (double)mid[i])).ToArray(), RenderHelpers.Cyan, 2.4f);
                if (st.Stage >= 2)
                    VisualizerPrimitives.DrawCurve(canvas, vp, Enumerable.Range(1, n - 1).Select(i => ((double)i, (double)pre[i])).ToArray(), RenderHelpers.Amber, 2.2f);
                if (st.Stage >= 3)
                    VisualizerPrimitives.DrawCurve(canvas, vp, Enumerable.Range(2, n - 2).Select(i => ((double)i, (double)res[i])).ToArray(), RenderHelpers.Emerald, 2.5f);

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, st.Stage >= 4 ? "Rice Bitstream" : "Residual Bars");
                if (st.Stage < 4)
                {
                    int[] arr = st.Stage <= 1 ? mid : (st.Stage == 2 ? pre : res.Select(Math.Abs).ToArray());
                    var states = arr.Select(_ => st.Stage == 3 ? BarCellState.Sorted : BarCellState.Active).ToArray();
                    VisualizerPrimitives.DrawBarArray(canvas, rightPanel, arr, Math.Max(10, arr.Max()), states);
                }
                else
                {
                    var blocks = new List<(string, string, SKColor)>();
                    for (int i = 2; i < n; i++)
                    {
                        var (_, _, bits) = EncodeRice(ZigZag(res[i]), kHist[i]);
                        blocks.Add((bits, $"k={kHist[i]} e={res[i]}", st.Stage >= 6 ? RenderHelpers.Emerald : RenderHelpers.Cyan));
                    }
                    VisualizerPrimitives.DrawBitBlocks(canvas, rightPanel, blocks, activeIndex: st.Stage == 4 ? 2 : -1);
                }

                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "TTA Seekable Frame Layout");
                VisualizerPrimitives.DrawBitBlocks(canvas, botPanel,
                [
                    ("TTA1 Header", "44.1kHz 16b", RenderHelpers.Cyan),
                    ("Seek Table", "O(1) offsets", RenderHelpers.Cyan),
                    ("Frame 0 Rice", $"k={kHist[^1]}", st.Stage >= 4 ? RenderHelpers.Emerald : RenderHelpers.Amber),
                    ("CRC-32", st.Stage >= 5 ? "0x91D4.." : "Pending", st.Stage >= 5 ? VisualizerPrimitives.Violet : RenderHelpers.NodeDefault),
                    ("Verify", st.Stage >= 6 ? "Err=0" : "-", st.Stage >= 6 ? RenderHelpers.Emerald : RenderHelpers.NodeDefault)
                ], activeIndex: Math.Min(4, st.Stage));

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Mid Channel M"),
                    (RenderHelpers.Amber, "Pre-Emphasis Output"),
                    (RenderHelpers.Emerald, "Adaptive FIR Residual"),
                    (VisualizerPrimitives.Violet, "CRC-32 Seek Guard")
                ]);
            };
            steps.Add((1000, draw));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 12. Meridian Lossless Packing (Matrixing + FIR + FIFO Rate Smoothing)
    // =========================================================================
    private static void GenerateMeridianLosslessPacking(string outputPath)
    {
        // Simulated access unit burst bitrates (Mbps) before and after MLP FIFO smoothing
        double[] rawBurstMbps = [6.2, 8.8, 11.4, 12.1, 9.8, 5.4, 4.8, 7.6];
        double[] fifoSmoothed = [6.2, 7.5, 8.8, 9.3, 9.4, 8.6, 7.7, 7.6];
        int[] residuals = [12, 5, -3, 2, 1, -2, 1, 0];

        var stages = new (string Title, string Detail, int Stage)[]
        {
            ("MLP / Packed PCM (DVD-Audio & TrueHD)", "Multichannel PCM compressed to fit 9.6 Mbps DVD-Audio ceiling.", 0),
            ("Lossless Matrixing (Channel Decorrelation)", "Integer matrix removes stereo/surround cross-channel redundancy.", 1),
            ("FIR / IIR Linear Prediction (Up to 8 Taps)", "Subtract predicted waveform -> small zero-centered residuals.", 2),
            ("Restart Block Boundary (~5 ms Sync)", "Reset predictor state cleanly for instant seek & error recovery.", 3),
            ("FIFO Rate-Smoothing Buffer Check", "Burst peaks >9.6 Mbps are buffered in FIFO so stream stays <= 9.6 Mbps.", 4),
            ("Bit-Width Shift & Access Unit Packing", "Pack variable-length Rice residuals + truncated CRC + MD5.", 5),
            ("Exact Lossless MLP Decode Verified", "Decoder reconstructs 24-bit/96kHz PCM with zero bit error.", 6)
        };

        var steps = new List<(int, Action<SKCanvas, SKTypeface, SKTypeface>)>();
        for (int s = 0; s < stages.Length; s++)
        {
            int idx = s;
            var st = stages[idx];
            int delay = idx == stages.Length - 1 ? 2600 : 1000;

            Action<SKCanvas, SKTypeface, SKTypeface> draw = (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Meridian Lossless Packing (MLP)", idx, stages.Length, st.Title, st.Detail);

                var leftPanel = new SKRect(18, 84, 480, 326);
                var rightPanel = new SKRect(490, 84, 882, 326);
                var botPanel = new SKRect(18, 336, 882, 452);

                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, "FIFO Rate-Smoothing vs 9.6 Mbps Ceiling");
                var vp = new PlotViewport(new SKRect(leftPanel.Left + 28, leftPanel.Top + 42, leftPanel.Right - 16, leftPanel.Bottom - 26), 0, 7, 0, 14);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "Access Unit", "Mbps", false);
                // 9.6 Mbps ceiling line
                VisualizerPrimitives.DrawCurve(canvas, vp, [(0, 9.6), (7, 9.6)], RenderHelpers.Rose, 2.0f, dashed: true);
                VisualizerPrimitives.DrawCurve(canvas, vp, Enumerable.Range(0, 8).Select(i => ((double)i, rawBurstMbps[i])).ToArray(), RenderHelpers.Amber, 2.2f);
                if (st.Stage >= 4)
                    VisualizerPrimitives.DrawCurve(canvas, vp, Enumerable.Range(0, 8).Select(i => ((double)i, fifoSmoothed[i])).ToArray(), RenderHelpers.Emerald, 2.6f);

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, "Prediction Residuals & Restart Block");
                int[] absR = residuals.Select(Math.Abs).ToArray();
                var rStates = absR.Select((_, i) => i == 4 && st.Stage >= 3 ? BarCellState.Pivot : (st.Stage >= 2 ? BarCellState.Sorted : BarCellState.Active)).ToArray();
                string?[] tags = ["u0", "u1", "u2", "u3", st.Stage >= 3 ? "RST" : "u4", "u5", "u6", "u7"];
                VisualizerPrimitives.DrawBarArray(canvas, rightPanel, absR, 14, rStates, tags);

                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "MLP Access Unit Pipeline");
                VisualizerPrimitives.DrawPipelineFlow(canvas, botPanel,
                [
                    ("Matrixing", "M, S, C, LFE", st.Stage == 1, st.Stage > 1),
                    ("FIR Predictor", "Up to 8 taps", st.Stage == 2, st.Stage > 2),
                    ("Restart Block", "State reset", st.Stage == 3, st.Stage > 3),
                    ("FIFO Buffer", "<= 9.6 Mbps", st.Stage == 4, st.Stage > 4),
                    ("Verify", st.Stage >= 6 ? "Err=0" : "CRC/MD5", st.Stage >= 5, st.Stage >= 6)
                ]);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Amber, "Unbuffered Burst Rate"),
                    (RenderHelpers.Rose, "9.6 Mbps Ceiling"),
                    (RenderHelpers.Emerald, "FIFO Smoothed Rate"),
                    (RenderHelpers.Cyan, "Restart Block Boundary")
                ]);
            };
            steps.Add((1000, draw));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 13. Dolby Digital (AC-3: MDCT + Psychoacoustic Masking + Bit Allocation)
    // =========================================================================
    private static void GenerateDolbyDigital(string outputPath)
    {
        const int bins = 12;
        double[] mdctDb = [58, 72, 66, 38, 22, 46, 61, 34, 15, 11, 28, 9];
        double[] maskDb = [34, 38, 42, 32, 26, 28, 34, 30, 22, 18, 20, 16];
        int[] bitsAlloc = new int[bins];
        int[] exponents = new int[bins];
        for (int k = 0; k < bins; k++)
        {
            double smr = mdctDb[k] - maskDb[k];
            bitsAlloc[k] = smr <= 0 ? 0 : Math.Clamp((int)Math.Ceiling(smr / 6.0), 2, 7);
            exponents[k] = Math.Max(0, (int)Math.Round((80 - mdctDb[k]) / 6.0));
        }

        var stages = new (string Title, string Detail, int Stage)[]
        {
            ("AC-3 Frame Sync (0x0B77) & Sine Window", "1536 PCM samples -> 6 blocks of 256 samples with 50% overlap.", 0),
            ("512-Point MDCT Filterbank", "Transform windowed time audio into frequency-domain MDCT coefficients.", 1),
            ("Exponent & Mantissa Decomposition", "Coarse 6 dB spectral envelope (exponents) + normalized mantissas.", 2),
            ("Deterministic Psychoacoustic Masking", "Masking threshold curve hides quiet tones near loud peaks.", 3),
            ("Parametric Bit Allocation from SMR", $"Bins below mask get 0 bits; peak bins get up to {bitsAlloc.Max()} bits!", 4),
            ("High-Freq Channel Coupling & IMDCT", "Couple high frequencies above 10 kHz; overlap-add synthesis at decoder.", 5)
        };

        var steps = new List<(int, Action<SKCanvas, SKTypeface, SKTypeface>)>();
        for (int s = 0; s < stages.Length; s++)
        {
            int idx = s;
            var st = stages[idx];
            int delay = idx == stages.Length - 1 ? 2600 : 1050;

            steps.Add((delay, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Dolby Digital (AC-3)", idx, stages.Length, st.Title, st.Detail);

                var leftPanel = new SKRect(18, 84, 520, 342);
                var rightPanel = new SKRect(530, 84, 882, 342);
                var botPanel = new SKRect(18, 352, 882, 452);

                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, "MDCT Spectrum & Psychoacoustic Mask", "dB SPL", RenderHelpers.Cyan);
                var vp = new PlotViewport(new SKRect(leftPanel.Left + 28, leftPanel.Top + 42, leftPanel.Right - 16, leftPanel.Bottom - 26), 0, bins - 1, 0, 82);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "Subband k", "Level (dB)", false);
                var specPts = Enumerable.Range(0, bins).Select(k => ((double)k, mdctDb[k])).ToList();
                VisualizerPrimitives.DrawCurve(canvas, vp, specPts, RenderHelpers.Cyan, 2.6f);
                VisualizerPrimitives.DrawScatterPoints(canvas, vp, specPts.Select((p, k) =>
                    (p.Item1, p.Item2, bitsAlloc[k] == 0 && st.Stage >= 4 ? RenderHelpers.Rose : RenderHelpers.Cyan, 4f, (string?)null)).ToList());

                if (st.Stage >= 3)
                {
                    var maskPts = Enumerable.Range(0, bins).Select(k => ((double)k, maskDb[k])).ToList();
                    VisualizerPrimitives.DrawCurve(canvas, vp, maskPts, RenderHelpers.Amber, 2.4f, dashed: true);
                }

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, "Allocated Mantissa Bits", $"Sum={bitsAlloc.Sum()}b", RenderHelpers.Emerald);
                int[] shownBits = st.Stage >= 4 ? bitsAlloc : exponents;
                var bStates = shownBits.Select((v, k) => st.Stage >= 4 ? (v == 0 ? BarCellState.Swap : BarCellState.Sorted) : BarCellState.Active).ToArray();
                string?[] tags = st.Stage >= 4 ? bitsAlloc.Select(b => $"{b}b").ToArray() : exponents.Select(e => $"e{e}").ToArray();
                VisualizerPrimitives.DrawBarArray(canvas, rightPanel, shownBits, 12, bStates, tags);

                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "AC-3 Audio Frame Layout (0x0B77)");
                VisualizerPrimitives.DrawBitBlocks(canvas, botPanel,
                [
                    ("0x0B77", "Sync", RenderHelpers.Cyan),
                    ("BSI Meta", "5.1 Downmix", RenderHelpers.Cyan),
                    ("Exponents", "6dB envelope", st.Stage >= 2 ? RenderHelpers.Amber : RenderHelpers.NodeDefault),
                    ("SMR Mask", "Shared model", st.Stage >= 3 ? RenderHelpers.Amber : RenderHelpers.NodeDefault),
                    ("Mantissas", $"{bitsAlloc.Sum()}b/blk", st.Stage >= 4 ? RenderHelpers.Emerald : RenderHelpers.NodeDefault),
                    ("Coupling+CRC", st.Stage >= 5 ? "Active" : "Pending", st.Stage >= 5 ? VisualizerPrimitives.Violet : RenderHelpers.NodeDefault)
                ], activeIndex: Math.Min(5, st.Stage));

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "MDCT Spectrum"),
                    (RenderHelpers.Amber, "Psychoacoustic Mask"),
                    (RenderHelpers.Emerald, "Allocated Mantissa Bits"),
                    (RenderHelpers.Rose, "Masked (0 Bits Allocated)")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 14. Dolby E (Video-Frame-Aligned 20-bit AES3 Broadcast Packets)
    // =========================================================================
    private static void GenerateDolbyE(string outputPath)
    {
        var stages = new (string Title, string Detail, int Stage)[]
        {
            ("8 Discrete Broadcast Channels (5.1 + 2.0)", "Post-production feed carries up to 8 channels + downmix metadata.", 0),
            ("Video-Frame-Aligned MDCT Coding (25 fps)", "Each Dolby E packet aligns strictly to 1920 AES3 samples (40 ms).", 1),
            ("Guard Band Insertion for Clean Splicing", "Zeroed guard band around packet boundaries prevents corrupting audio.", 2),
            ("20-Bit AES3 Stereo Transport Packing", "Sync 0x078E0 + compressed 8-ch payload carried in 2-ch AES3 PCM.", 3),
            ("Broadcast Video Switcher Cut at Guard Band", "Switcher splices Frame 1 -> Frame 2 cleanly without decoding!", 4),
            ("Decode to PCM Before Consumer Broadcast", "Receiver decodes Dolby E to 8-ch PCM or transcodes to AC-3.", 5)
        };

        var steps = new List<(int, Action<SKCanvas, SKTypeface, SKTypeface>)>();
        for (int s = 0; s < stages.Length; s++)
        {
            int idx = s;
            var st = stages[idx];
            int delay = idx == stages.Length - 1 ? 2600 : 1050;

            steps.Add((delay, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Dolby E (Broadcast Contribution)", idx, stages.Length, st.Title, st.Detail);

                var topPanel = new SKRect(18, 84, 882, 266);
                var botLeft = new SKRect(18, 276, 460, 452);
                var botRight = new SKRect(470, 276, 882, 452);

                RenderHelpers.DrawRoundedPanel(canvas, topPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, botLeft, 10);
                RenderHelpers.DrawRoundedPanel(canvas, botRight, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, topPanel, "Video Frame vs AES3 Audio Packet Alignment (25 fps, 48 kHz)", st.Stage >= 4 ? "Clean Splice!" : "1920 samples/frame", RenderHelpers.Emerald);
                VisualizerPrimitives.DrawGanttRows(canvas, topPanel,
                ["Video 25fps", "Dolby E Pkt", "Guard Band", "AES3 Link"],
                120,
                st.Stage >= 4 ? 60 : (st.Stage + 1) * 20,
                [
                    (0, 0, 60, "Video Frame N", RenderHelpers.Cyan),
                    (0, 60, 120, "Video Frame N+1", VisualizerPrimitives.Violet),
                    (1, 4, 56, "8-Ch MDCT Payload N", RenderHelpers.Emerald),
                    (1, 64, 116, "8-Ch MDCT Payload N+1", st.Stage >= 4 ? RenderHelpers.Amber : RenderHelpers.Emerald),
                    (2, 0, 4, "G", RenderHelpers.Rose),
                    (2, 56, 64, "Guard", RenderHelpers.Rose),
                    (2, 116, 120, "G", RenderHelpers.Rose),
                    (3, 0, 60, "20b AES3 Ch1+2 (N)", st.Stage >= 3 ? RenderHelpers.Cyan : RenderHelpers.NodeDefault),
                    (3, 60, 120, "20b AES3 Ch1+2 (N+1)", st.Stage >= 3 ? RenderHelpers.Amber : RenderHelpers.NodeDefault)
                ]);

                VisualizerPrimitives.DrawPanelTitle(canvas, botLeft, "20-Bit AES3 Word Structure");
                VisualizerPrimitives.DrawBitBlocks(canvas, botLeft,
                [
                    ("Guard 0x0000", "Splice Zone", RenderHelpers.Rose),
                    ("0x078E0", "20b Sync", RenderHelpers.Cyan),
                    ("Prog 1: 5.1", "L,R,C,LFE,Ls,Rs", RenderHelpers.Emerald),
                    ("Prog 2: 2.0", "Lt, Rt", RenderHelpers.Emerald),
                    ("Metadata", "Dialnorm / DRC", RenderHelpers.Amber)
                ], activeIndex: Math.Min(4, st.Stage));

                VisualizerPrimitives.DrawPanelTitle(canvas, botRight, "Operational Properties");
                VisualizerPrimitives.DrawKeyValueLines(canvas, botRight, botRight.Top + 46,
                [
                    ("AES3 Bit Depth", "20-bit mode (~1.92 Mbps)", RenderHelpers.Cyan),
                    ("Max Channels", "8 discrete (e.g., 5.1 + 2.0)", RenderHelpers.TextPrimary),
                    ("Frame Rate Lock", "23.976 / 24 / 25 / 29.97 / 30 fps", RenderHelpers.Emerald),
                    ("Multi-Generation", "High bitrate resists re-encoding", RenderHelpers.Amber),
                    ("Warning", "Raw stream = 0 dBFS noise if unparsed", RenderHelpers.Rose)
                ], 23f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Video Frame / Sync"),
                    (RenderHelpers.Emerald, "8-Ch MDCT Payload"),
                    (RenderHelpers.Rose, "Guard Band (Splice Point)"),
                    (RenderHelpers.Amber, "Spliced Frame N+1")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 15. DTS (32-Band QMF Subband Filterbank + ADPCM + XLL)
    // =========================================================================
    private static void GenerateDts(string outputPath)
    {
        int[] bandEnergy = [78, 84, 72, 64, 58, 49, 44, 38, 32, 26, 21, 17, 14, 11, 8, 5];
        int[] adpcmSamples = [42, 48, 51, 49, 44, 38];
        double a1 = 0.85;
        int[] qRes = new int[adpcmSamples.Length];
        double prevRecon = 0;
        for (int i = 0; i < adpcmSamples.Length; i++)
        {
            double pred = a1 * prevRecon;
            int q = (int)Math.Round((adpcmSamples[i] - pred) / 2.0);
            qRes[i] = q;
            prevRecon = pred + q * 2.0;
        }

        var stages = new (string Title, string Detail, int Stage)[]
        {
            ("DTS Coherent Acoustics Input (48 kHz 5.1)", "Unlike MDCT codecs, DTS uses subband QMF + ADPCM for low delay.", 0),
            ("32-Band Polyphase QMF Filterbank", "Split wideband PCM into 32 uniform frequency subbands.", 1),
            ("4-Tap Subband ADPCM Prediction", $"Predict subband sample -> quantized residuals [{string.Join(",", qRes)}].", 2),
            ("Psychoacoustic Masking & VQ Bit Allocation", "Assign larger quant steps to quiet upper bands, finer bits to peaks.", 3),
            ("Backward-Compatible Core + XLL Extension", "Core 5.1 (1.5 Mbps) plays everywhere; XLL carries lossless residual.", 4),
            ("Legacy Core vs XLL Bit-Exact Output", "Core gives transparent lossy audio; XLL restores studio PCM.", 5)
        };

        var steps = new List<(int, Action<SKCanvas, SKTypeface, SKTypeface>)>();
        for (int s = 0; s < stages.Length; s++)
        {
            int idx = s;
            var st = stages[idx];
            int delay = idx == stages.Length - 1 ? 2600 : 1050;

            steps.Add((delay, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "DTS Coherent Acoustics (DCA)", idx, stages.Length, st.Title, st.Detail);

                var leftPanel = new SKRect(18, 84, 520, 326);
                var rightPanel = new SKRect(530, 84, 882, 326);
                var botPanel = new SKRect(18, 336, 882, 452);

                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, "32-Band QMF Subband Energy (Paired 0..31)");
                var bStates = bandEnergy.Select((e, i) =>
                    st.Stage >= 3 ? (e >= 40 ? BarCellState.Sorted : (e >= 20 ? BarCellState.Active : BarCellState.Default))
                                  : (st.Stage >= 1 ? BarCellState.Pivot : BarCellState.Default)).ToArray();
                VisualizerPrimitives.DrawBarArray(canvas, leftPanel, bandEnergy, 90, bStates);

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, "Subband ADPCM Residuals");
                int[] shown = st.Stage >= 2 ? qRes.Select(Math.Abs).ToArray() : adpcmSamples;
                var rStates = shown.Select(_ => st.Stage >= 2 ? BarCellState.Sorted : BarCellState.Active).ToArray();
                VisualizerPrimitives.DrawBarArray(canvas, rightPanel, shown, Math.Max(12, shown.Max()), rStates);

                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "DTS Core + Extension Architecture");
                VisualizerPrimitives.DrawPipelineFlow(canvas, botPanel,
                [
                    ("32-Band QMF", "Polyphase split", st.Stage == 1, st.Stage > 1),
                    ("ADPCM 4-Tap", "e = x - pred", st.Stage == 2, st.Stage > 2),
                    ("Bit Alloc + VQ", "1509.75 kbps", st.Stage == 3, st.Stage > 3),
                    ("Core 5.1 Stream", "Backward compat", st.Stage == 4, st.Stage > 4),
                    ("XLL Lossless", st.Stage >= 5 ? "Bit-Exact PCM" : "Optional ext", st.Stage >= 5, st.Stage >= 5)
                ]);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "QMF Filterbank / Core"),
                    (RenderHelpers.Amber, "Medium Bit Allocation"),
                    (RenderHelpers.Emerald, "High-Bit Band / ADPCM / XLL")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 16. ADX (CRI Middleware 18-Byte ADPCM Blocks + Seamless Loop)
    // =========================================================================
    private static void GenerateAdx(string outputPath)
    {
        // 2-tap IIR ADPCM simulation (coeffs derived from cutoff freq)
        double c1 = 1.65, c2 = -0.72;
        int scale = 24;
        int[] nibbles = [3, 5, 4, 1, -2, -5, -4, -1, 2, 4, 3, 0];
        double[] recon = new double[nibbles.Length];
        double s1 = 0, s2 = 0;
        for (int i = 0; i < nibbles.Length; i++)
        {
            double x = c1 * s1 + c2 * s2 + scale * nibbles[i];
            recon[i] = x;
            s2 = s1;
            s1 = x;
        }

        var stages = new (string Title, string Detail, int Stage)[]
        {
            ("Parse ADX Header (Magic 0x8000)", "Read sample rate, cutoff->(c1,c2) predictor taps, and loop offsets.", 0),
            ("18-Byte Block Layout (32 Samples/Frame)", "2-byte big-endian scale + 16 bytes of 4-bit nibbles (~4.5:1 ratio).", 1),
            ("Decode 4-Bit Signed Nibbles (-8..+7)", $"Unpack nibble stream: [{string.Join(",", nibbles[..8])}, ...].", 2),
            ("2-Tap IIR Predictor Reconstruction", "x[n] = c1*x[n-1] + c2*x[n-2] + scale*nibble (shifts & multiplies).", 3),
            ("Continuous Waveform Synthesis", "Low CPU cost makes ADX ideal for console background music.", 4),
            ("Sample-Accurate Seamless Loop Jump", "At loopEnd, jump to loopStart keeping predictor state glitch-free.", 5)
        };

        var steps = new List<(int, Action<SKCanvas, SKTypeface, SKTypeface>)>();
        for (int s = 0; s < stages.Length; s++)
        {
            int idx = s;
            var st = stages[idx];
            int delay = idx == stages.Length - 1 ? 2600 : 1050;

            steps.Add((delay, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "ADX (CRI ADPCM Audio)", idx, stages.Length, st.Title, st.Detail);

                var leftPanel = new SKRect(18, 84, 520, 326);
                var rightPanel = new SKRect(530, 84, 882, 326);
                var botPanel = new SKRect(18, 336, 882, 452);

                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, "2-Tap IIR ADPCM Waveform Synthesis");
                var vp = new PlotViewport(new SKRect(leftPanel.Left + 28, leftPanel.Top + 40, leftPanel.Right - 16, leftPanel.Bottom - 26), 0, nibbles.Length - 1, -350, 350);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "Sample n", "PCM", true);

                int count = st.Stage switch { 0 or 1 => 2, 2 => 5, 3 => 8, _ => nibbles.Length };
                var pts = Enumerable.Range(0, count).Select(i => ((double)i, recon[i])).ToList();
                if (pts.Count >= 2)
                    VisualizerPrimitives.DrawCurve(canvas, vp, pts, RenderHelpers.Cyan, 2.5f);
                VisualizerPrimitives.DrawScatterPoints(canvas, vp, pts.Select(p => (p.Item1, p.Item2, RenderHelpers.Emerald, 4f, (string?)null)).ToList());

                if (st.Stage >= 5)
                {
                    VisualizerPrimitives.DrawCurve(canvas, vp, [(9, -320), (9, 320)], RenderHelpers.Amber, 2f, dashed: true);
                    VisualizerPrimitives.DrawCurve(canvas, vp, [(2, -320), (2, 320)], RenderHelpers.Emerald, 2f, dashed: true);
                }

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, "4-Bit Signed Nibbles");
                int[] absN = nibbles.Take(8).Select(v => Math.Abs(v) + 1).ToArray();
                var nStates = nibbles.Take(8).Select((v, i) => i < count ? (v >= 0 ? BarCellState.Sorted : BarCellState.Swap) : BarCellState.Default).ToArray();
                string?[] tags = nibbles.Take(8).Select(v => v >= 0 ? $"+{v}" : v.ToString()).ToArray();
                VisualizerPrimitives.DrawBarArray(canvas, rightPanel, absN, 9, nStates, tags);

                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "18-Byte ADX Frame & Loop Metadata");
                VisualizerPrimitives.DrawBitBlocks(canvas, botPanel,
                [
                    ("0x8000", "ADX Magic", RenderHelpers.Cyan),
                    ("c1=1.65, c2=-0.72", "Cutoff IIR", RenderHelpers.Cyan),
                    ($"Scale: {scale}", "2 Bytes", RenderHelpers.Amber),
                    ("32 x 4-Bit Nibbles", "16 Bytes (4.5:1)", st.Stage >= 2 ? RenderHelpers.Emerald : RenderHelpers.NodeDefault),
                    ("Loop Start->End", st.Stage >= 5 ? "Seamless Jump" : "Offset Table", st.Stage >= 5 ? VisualizerPrimitives.Violet : RenderHelpers.NodeDefault)
                ], activeIndex: Math.Min(4, st.Stage));

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Reconstructed PCM"),
                    (RenderHelpers.Emerald, "Positive Nibble / Loop Start"),
                    (RenderHelpers.Rose, "Negative Nibble"),
                    (RenderHelpers.Amber, "Scale / Loop End")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 17. Speex (CELP: Levinson-Durbin LPC + Pitch LTP + Algebraic Codebook)
    // =========================================================================
    private static void GenerateSpeex(string outputPath)
    {
        const int n = 24;
        double[] speech = new double[n];
        for (int i = 0; i < n; i++)
            speech[i] = 60.0 * Math.Sin(2.0 * Math.PI * i / 8.0) + 25.0 * Math.Sin(2.0 * Math.PI * i / 3.2);

        // Compute autocorrelation R[0..3] and solve 3-tap Levinson-Durbin LPC
        int order = 3;
        double[] r = new double[order + 1];
        for (int k = 0; k <= order; k++)
            for (int i = k; i < n; i++)
                r[k] += speech[i] * speech[i - k];

        double[] a = new double[order + 1];
        double errE = Math.Max(1e-6, r[0]);
        for (int i = 1; i <= order; i++)
        {
            double acc = r[i];
            for (int j = 1; j < i; j++) acc -= a[j] * r[i - j];
            double ki = acc / errE;
            double[] nextA = (double[])a.Clone();
            nextA[i] = ki;
            for (int j = 1; j < i; j++) nextA[j] = a[j] - ki * a[i - j];
            a = nextA;
            errE *= 1.0 - ki * ki;
        }

        double[] residual = new double[n];
        for (int i = 0; i < n; i++)
        {
            double pred = 0;
            for (int j = 1; j <= order && i - j >= 0; j++)
                pred += a[j] * speech[i - j];
            residual[i] = speech[i] - pred;
        }

        var stages = new (string Title, string Detail, int Stage)[]
        {
            ("20 ms Speech Frame Input (CELP)", "Voiced speech = periodic glottal pulses shaped by vocal tract.", 0),
            ("Autocorrelation & Levinson-Durbin LPC", $"Solve order-3 all-pole vocal tract filter: a=[{a[1]:0.2f}, {a[2]:0.2f}, {a[3]:0.2f}].", 1),
            ("Extract LPC Residual Excitation", "Inverse filter removes formant envelope, leaving pitch spikes.", 2),
            ("Pitch Long-Term Prediction (LTP)", "Adaptive codebook matches pitch period lag T=8 samples + gain.", 3),
            ("Algebraic Codebook Search (ACELP)", "Sparse +/-1 innovation pulses model remaining unvoiced detail.", 4),
            ("CELP Synthesis & Perceptual Post-Filter", "Excite 1/A(z) synthesis filter -> intelligible voice at ~8 kbps!", 5)
        };

        var steps = new List<(int, Action<SKCanvas, SKTypeface, SKTypeface>)>();
        for (int s = 0; s < stages.Length; s++)
        {
            int idx = s;
            var st = stages[idx];
            int delay = idx == stages.Length - 1 ? 2600 : 1050;

            Action<SKCanvas, SKTypeface, SKTypeface> draw = (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Speex (CELP Speech Codec)", idx, stages.Length, st.Title, st.Detail);

                var leftPanel = new SKRect(18, 84, 520, 326);
                var rightPanel = new SKRect(530, 84, 882, 326);
                var botPanel = new SKRect(18, 336, 882, 452);

                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, "Speech Frame vs LPC Residual Excitation");
                var vp = new PlotViewport(new SKRect(leftPanel.Left + 28, leftPanel.Top + 40, leftPanel.Right - 16, leftPanel.Bottom - 26), 0, n - 1, -95, 95);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "Sample n", "Amplitude", true);
                VisualizerPrimitives.DrawCurve(canvas, vp, Enumerable.Range(0, n).Select(i => ((double)i, speech[i])).ToArray(), RenderHelpers.Cyan, 2.4f);
                if (st.Stage >= 2)
                    VisualizerPrimitives.DrawCurve(canvas, vp, Enumerable.Range(0, n).Select(i => ((double)i, residual[i])).ToArray(), RenderHelpers.Amber, 2.1f);
                if (st.Stage >= 5)
                    VisualizerPrimitives.DrawCurve(canvas, vp, Enumerable.Range(0, n).Select(i => ((double)i, speech[i] * 0.96)).ToArray(), RenderHelpers.Emerald, 2.2f, dashed: true);

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, st.Stage >= 4 ? "ACELP Sparse Pulse Codebook" : "LPC Filter Coefficients");
                if (st.Stage < 4)
                {
                    VisualizerPrimitives.DrawKeyValueLines(canvas, rightPanel, rightPanel.Top + 46,
                    [
                        ("LPC Order", "p = 3 (10 in NB)", RenderHelpers.Cyan),
                        ("a[1]", $"{a[1]:0.3f}", RenderHelpers.Emerald),
                        ("a[2]", $"{a[2]:0.3f}", RenderHelpers.Emerald),
                        ("a[3]", $"{a[3]:0.3f}", RenderHelpers.Emerald),
                        ("Pitch Lag T", st.Stage >= 3 ? "8 samples (gain=0.82)" : "Pending", st.Stage >= 3 ? RenderHelpers.Amber : RenderHelpers.TextMuted)
                    ], 26f);
                }
                else
                {
                    int[] pulses = [0, 8, 0, 2, 0, 0, 7, 0, 0, 3, 0, 6];
                    var pStates = pulses.Select(p => p > 0 ? BarCellState.Sorted : BarCellState.Default).ToArray();
                    VisualizerPrimitives.DrawBarArray(canvas, rightPanel, pulses, 9, pStates);
                }

                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "CELP Analysis-by-Synthesis Pipeline");
                VisualizerPrimitives.DrawPipelineFlow(canvas, botPanel,
                [
                    ("Window 20ms", "160 samples", st.Stage == 0, st.Stage > 0),
                    ("Levinson LPC", "LSP quant", st.Stage == 1, st.Stage > 1),
                    ("Pitch LTP", "Lag T=8", st.Stage is 2 or 3, st.Stage > 3),
                    ("ACELP Pulses", "+/-1 search", st.Stage == 4, st.Stage > 4),
                    ("1/A(z) Synth", st.Stage >= 5 ? "Post-filter" : "Pending", st.Stage >= 5, st.Stage >= 5)
                ]);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Input Speech"),
                    (RenderHelpers.Amber, "LPC Residual"),
                    (RenderHelpers.Emerald, "CELP Synthesized Speech")
                ]);
            };
            steps.Add((1000, draw));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 18. Companding (Compressor -> Uniform 8-bit Quantizer -> Expander & SQNR)
    // =========================================================================
    private static void GenerateCompanding(string outputPath)
    {
        const double mu = 255.0;
        static double Compress(double x) => Math.Sign(x) * Math.Log(1.0 + mu * Math.Abs(x)) / Math.Log(1.0 + mu);
        static double Expand(double y) => Math.Sign(y) * (Math.Pow(1.0 + mu, Math.Abs(y)) - 1.0) / mu;

        var compCurve = new List<(double X, double Y)>();
        var linCurve = new List<(double X, double Y)>();
        var sqnrUniform = new List<(double X, double Y)>();
        var sqnrComp = new List<(double X, double Y)>();

        for (int i = -40; i <= 40; i++)
        {
            double x = i / 40.0;
            compCurve.Add((x, Compress(x)));
            linCurve.Add((x, x));
        }

        // Compute actual 8-bit quantization SQNR across input amplitude levels (-45 dB to 0 dB)
        for (int db = -45; db <= 0; db += 5)
        {
            double amp = Math.Pow(10.0, db / 20.0);
            double sigPow = 0, errUni = 0, errCmp = 0;
            for (int k = 0; k < 64; k++)
            {
                double x = amp * Math.Sin(2.0 * Math.PI * k / 64.0);
                sigPow += x * x;

                double qUni = Math.Round(x * 127.0) / 127.0;
                errUni += (x - qUni) * (x - qUni);

                double y = Compress(x);
                double qY = Math.Round(y * 127.0) / 127.0;
                double xHat = Expand(qY);
                errCmp += (x - xHat) * (x - xHat);
            }
            sqnrUniform.Add((db, 10.0 * Math.Log10(sigPow / Math.Max(1e-12, errUni))));
            sqnrComp.Add((db, 10.0 * Math.Log10(sigPow / Math.Max(1e-12, errCmp))));
        }

        var stages = new (string Title, string Detail, int Stage)[]
        {
            ("Wide Dynamic Range Input Signal", "Quiet speech (0.02) and loud peaks (1.0) share one 8-bit channel.", 0),
            ("Non-Linear Compressor F(x)", "Boost low amplitudes logarithmically before uniform quantization.", 1),
            ("Uniform 8-Bit Quantization on y = F(x)", "256 uniform steps in y become fine steps near 0 and coarse near +/-1.", 2),
            ("Inverse Expander F^-1(q(y))", "Restore original dynamic range at receiver with inverse curve.", 3),
            ("Uniform PCM SQNR Collapses on Quiet Signals", "Uniform 8-bit quantization drops below 10 dB SQNR at -40 dB.", 4),
            ("Companding Keeps SQNR ~38 dB Flat!", "Logarithmic companding maintains high voice clarity across 45 dB.", 5)
        };

        var steps = new List<(int, Action<SKCanvas, SKTypeface, SKTypeface>)>();
        for (int s = 0; s < stages.Length; s++)
        {
            int idx = s;
            var st = stages[idx];
            int delay = idx == stages.Length - 1 ? 2600 : 1050;

            steps.Add((delay, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Companding (Compress + Expand)", idx, stages.Length, st.Title, st.Detail);

                var leftPanel = new SKRect(18, 84, 444, 344);
                var rightPanel = new SKRect(454, 84, 882, 344);
                var botPanel = new SKRect(18, 354, 882, 452);

                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, "Transfer Curve y = F(x)");
                var vpL = new PlotViewport(new SKRect(leftPanel.Left + 28, leftPanel.Top + 40, leftPanel.Right - 16, leftPanel.Bottom - 26), -1.05, 1.05, -1.05, 1.05);
                VisualizerPrimitives.DrawPlotAxes(canvas, vpL, "Input x", "Output y", true);
                VisualizerPrimitives.DrawCurve(canvas, vpL, linCurve, RenderHelpers.TextMuted, 1.6f, dashed: true);
                if (st.Stage >= 1)
                    VisualizerPrimitives.DrawCurve(canvas, vpL, compCurve, RenderHelpers.Cyan, 2.6f);
                if (st.Stage >= 2)
                {
                    var samplePts = new[] { -0.6, -0.1, 0.1, 0.6 }.Select(x => (x, Compress(x), RenderHelpers.Amber, 4.5f, (string?)null)).ToList();
                    VisualizerPrimitives.DrawScatterPoints(canvas, vpL, samplePts);
                }

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, "SQNR vs Input Signal Level (8-Bit)");
                var vpR = new PlotViewport(new SKRect(rightPanel.Left + 28, rightPanel.Top + 40, rightPanel.Right - 16, rightPanel.Bottom - 26), -46, 2, 0, 52);
                VisualizerPrimitives.DrawPlotAxes(canvas, vpR, "Input (dB)", "SQNR (dB)", false);
                if (st.Stage >= 4)
                    VisualizerPrimitives.DrawCurve(canvas, vpR, sqnrUniform, RenderHelpers.Rose, 2.3f, dashed: true);
                if (st.Stage >= 5)
                    VisualizerPrimitives.DrawCurve(canvas, vpR, sqnrComp, RenderHelpers.Emerald, 2.6f);

                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "Companding Signal Chain");
                VisualizerPrimitives.DrawPipelineFlow(canvas, botPanel,
                [
                    ("14-bit PCM x", "Wide range", st.Stage == 0, st.Stage > 0),
                    ("Compressor F(x)", "Boost small x", st.Stage == 1, st.Stage > 1),
                    ("8-bit Quant", "256 levels", st.Stage == 2, st.Stage > 2),
                    ("Expander F^-1", "Restore range", st.Stage == 3, st.Stage > 3),
                    ("SQNR Result", st.Stage >= 5 ? "~38 dB flat" : "Evaluating", st.Stage >= 4, st.Stage >= 5)
                ]);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Compressor Curve F(x)"),
                    (RenderHelpers.Amber, "Non-Uniform Quant Levels"),
                    (RenderHelpers.Rose, "Uniform 8-bit SQNR"),
                    (RenderHelpers.Emerald, "Companded 8-bit SQNR")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 19. A-law Algorithm (G.711 A=87.6 Piecewise Linear + 8-Bit Chords)
    // =========================================================================
    private static void GenerateALawAlgorithm(string outputPath)
    {
        const double A = 87.6;
        double denom = 1.0 + Math.Log(A);
        double Compress(double x)
        {
            double ax = Math.Abs(x);
            double mag = ax < 1.0 / A ? (A * ax) / denom : (1.0 + Math.Log(A * ax)) / denom;
            return Math.Sign(x) * mag;
        }

        // Standard G.711 A-law integer encoder (13-bit signed PCM -> 8-bit byte)
        static (byte Code, int Sign, int Chord, int Step, int Decoded) EncodeALawSample(int pcm13)
        {
            int sign = pcm13 >= 0 ? 1 : 0;
            int mag = Math.Clamp(Math.Abs(pcm13), 0, 4095);
            int chord, step;
            if (mag < 32)
            {
                chord = 0;
                step = mag >> 1;
            }
            else
            {
                chord = 1;
                int tmp = mag >> 5;
                while (tmp > 1 && chord < 7) { tmp >>= 1; chord++; }
                step = (mag >> (chord + 0)) & 0x0F;
                // Exact G.711 shift: chord 1 -> shift 1, chord k -> shift k
                step = (mag >> chord) & 0x0F;
            }
            byte raw = (byte)((sign << 7) | (chord << 4) | step);
            byte wire = (byte)(raw ^ 0x55); // G.711 toggles even bits

            int recon = chord == 0 ? (step << 1) + 1 : ((step << 1) + 33) << (chord - 1);
            if (sign == 0) recon = -recon;
            return (wire, sign, chord, step, recon);
        }

        var samples = new (int Pcm, string Name)[]
        {
            (22, "Quiet (+22)"),
            (520, "Mid (+520)"),
            (-3100, "Peak (-3100)")
        };

        var curvePts = new List<(double X, double Y)>();
        var linPts = new List<(double X, double Y)>();
        for (int i = -40; i <= 40; i++)
        {
            double x = i / 40.0;
            curvePts.Add((x, Compress(x)));
            linPts.Add((x, x));
        }

        var e0 = EncodeALawSample(samples[0].Pcm);
        var e1 = EncodeALawSample(samples[1].Pcm);
        var e2 = EncodeALawSample(samples[2].Pcm);

        var stages = new (string Title, string Detail, int SampleIdx, int Stage)[]
        {
            ("Piecewise A-Law Curve (A = 87.6)", "Linear for |x| < 1/A (avoids 0-slope blowup), logarithmic above 1/A.", -1, 0),
            ($"Encode Quiet 13-bit PCM = {samples[0].Pcm}", $"Falls in linear Chord {e0.Chord} -> step={e0.Step} -> preserves 1-LSB resolution!", 0, 1),
            ($"Encode Mid-Level PCM = {samples[1].Pcm}", $"Chord {e1.Chord} (shift {e1.Chord}), mantissa step={e1.Step} -> finer step than uniform 8-bit.", 1, 2),
            ($"Encode Loud Peak PCM = {samples[2].Pcm}", $"Sign={e2.Sign}, Chord {e2.Chord}, step={e2.Step} -> coarser step on loud peaks.", 2, 3),
            ("G.711 Bit Toggle (^ 0x55) & Wire Byte", $"Flip even bits (XOR 0x55) -> wire byte 0x{e2.Code:X2} for clock transitions.", 2, 4),
            ("G.711 A-Law Decode Summary", "13-bit dynamic range compressed into 8 bits/sample (64 kbps E1).", 2, 5)
        };

        var steps = new List<(int, Action<SKCanvas, SKTypeface, SKTypeface>)>();
        for (int s = 0; s < stages.Length; s++)
        {
            int idx = s;
            var st = stages[idx];
            int delay = idx == stages.Length - 1 ? 2600 : 1050;

            steps.Add((delay, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "A-law Algorithm (ITU-T G.711)", idx, stages.Length, st.Title, st.Detail);

                var leftPanel = new SKRect(18, 84, 444, 344);
                var rightPanel = new SKRect(454, 84, 882, 344);
                var botPanel = new SKRect(18, 354, 882, 452);

                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, "A-Law Curve (A=87.6)");
                var vp = new PlotViewport(new SKRect(leftPanel.Left + 28, leftPanel.Top + 40, leftPanel.Right - 16, leftPanel.Bottom - 26), -1.05, 1.05, -1.05, 1.05);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "Normalized x", "F(x)", true);
                VisualizerPrimitives.DrawCurve(canvas, vp, linPts, RenderHelpers.TextMuted, 1.5f, dashed: true);
                VisualizerPrimitives.DrawCurve(canvas, vp, curvePts, RenderHelpers.Cyan, 2.6f);

                if (st.SampleIdx >= 0)
                {
                    var pts = new List<(double, double, SKColor, float, string?)>();
                    for (int k = 0; k <= st.SampleIdx; k++)
                    {
                        double nx = samples[k].Pcm / 4096.0;
                        pts.Add((nx, Compress(nx), k == st.SampleIdx ? RenderHelpers.Amber : RenderHelpers.Emerald, 5f, $"{samples[k].Pcm}"));
                    }
                    VisualizerPrimitives.DrawScatterPoints(canvas, vp, pts);
                }

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, "13-Bit PCM -> 8-Bit A-Law Mapping");
                var activeS = st.SampleIdx >= 0 ? samples[st.SampleIdx] : samples[0];
                var enc = EncodeALawSample(activeS.Pcm);
                VisualizerPrimitives.DrawKeyValueLines(canvas, rightPanel, rightPanel.Top + 48,
                [
                    ("Input Sample", $"{activeS.Name} (13-bit)", RenderHelpers.Cyan),
                    ("Sign Bit (b7)", $"{enc.Sign} ({(enc.Sign == 1 ? "+" : "-")})", RenderHelpers.TextPrimary),
                    ("Chord / Exp (b6..4)", $"Chord {enc.Chord} ({Convert.ToString(enc.Chord, 2).PadLeft(3, '0')})", RenderHelpers.Amber),
                    ("Mantissa Step (b3..0)", $"Step {enc.Step} ({Convert.ToString(enc.Step, 2).PadLeft(4, '0')})", RenderHelpers.Emerald),
                    ("Wire Byte (^ 0x55)", $"0x{enc.Code:X2} ({Convert.ToString(enc.Code, 2).PadLeft(8, '0')})", VisualizerPrimitives.Violet),
                    ("Decoded PCM", $"{enc.Decoded} (err={Math.Abs(activeS.Pcm - enc.Decoded)})", RenderHelpers.Emerald)
                ], 30f);

                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "8-Bit A-Law Codeword Anatomy");
                VisualizerPrimitives.DrawBitBlocks(canvas, botPanel,
                [
                    (enc.Sign.ToString(), "Sign (1b)", RenderHelpers.Cyan),
                    (Convert.ToString(enc.Chord, 2).PadLeft(3, '0'), "Chord (3b)", RenderHelpers.Amber),
                    (Convert.ToString(enc.Step, 2).PadLeft(4, '0'), "Step (4b)", RenderHelpers.Emerald),
                    ("^ 0x55", st.Stage >= 4 ? "Even-bit flip" : "Raw", st.Stage >= 4 ? VisualizerPrimitives.Violet : RenderHelpers.NodeDefault),
                    ($"0x{enc.Code:X2}", "G.711 Byte", RenderHelpers.Emerald)
                ], activeIndex: Math.Min(4, st.Stage));

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "A-Law Curve (A=87.6)"),
                    (RenderHelpers.Amber, "Active Chord / Sample"),
                    (RenderHelpers.Emerald, "Mantissa / Decoded"),
                    (VisualizerPrimitives.Violet, "XOR 0x55 Line Byte")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 20. Mu-law Algorithm (G.711 mu=255, ASCII "Mu-law" in all canvas text)
    // =========================================================================
    private static void GenerateMuLawAlgorithm(string outputPath)
    {
        const double mu = 255.0;
        double Compress(double x) => Math.Sign(x) * Math.Log(1.0 + mu * Math.Abs(x)) / Math.Log(1.0 + mu);

        // Standard ITU-T G.711 Mu-law 14-bit signed PCM -> 8-bit codeword (with bias 0x84 = 132)
        static (byte Code, int Sign, int Biased, int Chord, int Step, int Decoded) EncodeMuLawSample(int pcm14)
        {
            int sign = pcm14 < 0 ? 1 : 0; // 1 = negative before 1's complement
            int mag = Math.Min(8159, Math.Abs(pcm14)); // 14-bit range clipped at 8159 (equivalent to 32635 >> 2)
            int biased = mag + 33; // 0x84 >> 2 = 33 in 14-bit units (or 132 in 16-bit)
            int chord = 0;
            int tmp = biased >> 6;
            while (tmp > 0 && chord < 7) { tmp >>= 1; chord++; }
            int step = (biased >> (chord + 1)) & 0x0F;
            byte raw = (byte)((sign << 7) | (chord << 4) | step);
            byte wire = (byte)~raw; // 1's complement

            int recon = (((step << 1) + 33) << chord) - 33;
            if (sign == 1) recon = -recon;
            return (wire, sign, biased, chord, step, recon);
        }

        var samples = new (int Pcm, string Label)[]
        {
            (48, "Quiet (+48)"),
            (-4200, "Loud (-4200)")
        };

        var curvePts = new List<(double X, double Y)>();
        var linPts = new List<(double X, double Y)>();
        for (int i = -40; i <= 40; i++)
        {
            double x = i / 40.0;
            curvePts.Add((x, Compress(x)));
            linPts.Add((x, x));
        }

        var m0 = EncodeMuLawSample(samples[0].Pcm);
        var m1 = EncodeMuLawSample(samples[1].Pcm);

        var stages = new (string Title, string Detail, int SampleIdx, int Stage)[]
        {
            ("Continuous Mu-Law Curve (mu = 255)", "F(x) = sgn(x) * ln(1 + 255|x|) / ln(256) packs 14-bit speech into 8 bits.", -1, 0),
            ("Add Bias (+33 in 14-bit / +132 in 16-bit)", "Bias aligns 15-segment chord boundaries neatly on powers of 2.", 0, 1),
            ($"Encode Quiet 14-bit PCM = {samples[0].Pcm}", $"Biased={m0.Biased} -> Chord {m0.Chord}, Mantissa Step {m0.Step} -> high resolution near zero.", 0, 2),
            ($"Encode Loud 14-bit PCM = {samples[1].Pcm}", $"Biased={m1.Biased} -> Chord {m1.Chord}, Mantissa Step {m1.Step} -> wider step at high peak.", 1, 3),
            ("1's Complement Bit Inversion (~byte)", $"Invert all 8 bits -> wire byte 0x{m1.Code:X2} boosts 1-bit transition density.", 1, 4),
            ("G.711 Mu-Law Decode Verified", "Restores ~14-bit dynamic range (+33 dB gain over linear 8-bit PCM).", 1, 5)
        };

        var steps = new List<(int, Action<SKCanvas, SKTypeface, SKTypeface>)>();
        for (int s = 0; s < stages.Length; s++)
        {
            int idx = s;
            var st = stages[idx];
            int delay = idx == stages.Length - 1 ? 2600 : 1050;

            steps.Add((delay, (canvas, _, _) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Mu-law Algorithm (ITU-T G.711)", idx, stages.Length, st.Title, st.Detail);

                var leftPanel = new SKRect(18, 84, 444, 344);
                var rightPanel = new SKRect(454, 84, 882, 344);
                var botPanel = new SKRect(18, 354, 882, 452);

                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 10);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 10);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, "Mu-Law Companding Curve (mu=255)");
                var vp = new PlotViewport(new SKRect(leftPanel.Left + 28, leftPanel.Top + 40, leftPanel.Right - 16, leftPanel.Bottom - 26), -1.05, 1.05, -1.05, 1.05);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "Normalized x", "F(x)", true);
                VisualizerPrimitives.DrawCurve(canvas, vp, linPts, RenderHelpers.TextMuted, 1.5f, dashed: true);
                VisualizerPrimitives.DrawCurve(canvas, vp, curvePts, RenderHelpers.Cyan, 2.6f);

                if (st.SampleIdx >= 0)
                {
                    var pts = new List<(double, double, SKColor, float, string?)>();
                    for (int k = 0; k <= st.SampleIdx; k++)
                    {
                        double nx = samples[k].Pcm / 8192.0;
                        pts.Add((nx, Compress(nx), k == st.SampleIdx ? RenderHelpers.Amber : RenderHelpers.Emerald, 5f, $"{samples[k].Pcm}"));
                    }
                    VisualizerPrimitives.DrawScatterPoints(canvas, vp, pts);
                }

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, "14-Bit PCM -> 8-Bit Mu-Law Steps");
                var activeS = st.SampleIdx >= 0 ? samples[st.SampleIdx] : samples[0];
                var enc = EncodeMuLawSample(activeS.Pcm);
                VisualizerPrimitives.DrawKeyValueLines(canvas, rightPanel, rightPanel.Top + 48,
                [
                    ("Input 14-bit PCM", activeS.Label, RenderHelpers.Cyan),
                    ("Add Bias (+33)", $"{Math.Abs(activeS.Pcm)} + 33 = {enc.Biased}", RenderHelpers.Amber),
                    ("Chord / Exp (3b)", $"Chord {enc.Chord} ({Convert.ToString(enc.Chord, 2).PadLeft(3, '0')})", RenderHelpers.Amber),
                    ("Mantissa Step (4b)", $"Step {enc.Step} ({Convert.ToString(enc.Step, 2).PadLeft(4, '0')})", RenderHelpers.Emerald),
                    ("Wire Byte (~raw)", $"0x{enc.Code:X2} ({Convert.ToString(enc.Code, 2).PadLeft(8, '0')})", VisualizerPrimitives.Violet),
                    ("Decoded 14-bit", $"{enc.Decoded} (err={Math.Abs(activeS.Pcm - enc.Decoded)})", RenderHelpers.Emerald)
                ], 30f);

                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "8-Bit Mu-Law Codeword Packing");
                VisualizerPrimitives.DrawBitBlocks(canvas, botPanel,
                [
                    (enc.Sign.ToString(), "Sign (1b)", RenderHelpers.Cyan),
                    (Convert.ToString(enc.Chord, 2).PadLeft(3, '0'), "Chord (3b)", RenderHelpers.Amber),
                    (Convert.ToString(enc.Step, 2).PadLeft(4, '0'), "Step (4b)", RenderHelpers.Emerald),
                    ("1's Comp (~)", st.Stage >= 4 ? "Inverted" : "Pending", st.Stage >= 4 ? VisualizerPrimitives.Violet : RenderHelpers.NodeDefault),
                    ($"0x{enc.Code:X2}", "PCMU Wire Byte", RenderHelpers.Emerald)
                ], activeIndex: Math.Min(4, st.Stage));

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Mu-Law Curve (mu=255)"),
                    (RenderHelpers.Amber, "Bias & Chord Segment"),
                    (RenderHelpers.Emerald, "Mantissa / Decoded PCM"),
                    (VisualizerPrimitives.Violet, "1's Complement Byte")
                ]);
            }));
        }

        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }
}
