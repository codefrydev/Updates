using System.Text;
using SkiaSharp;

namespace GenerateAlgorithmGifs;

internal static class CompressionCodingVisualizers
{
    private static readonly SKColor DarkBg = SKColor.Parse("#0F172A");

    internal static IReadOnlyList<VisualizerEntry> All { get; } =
    [
        new("lossless-compression", "lossless-compression.gif", GenerateLosslessCompression),
        new("entropy-encoding", "entropy-encoding.gif", GenerateEntropyEncoding),
        new("huffman-coding", "huffman-coding.gif", GenerateHuffmanCoding),
        new("adaptive-huffman-coding", "adaptive-huffman-coding.gif", GenerateAdaptiveHuffmanCoding),
        new("arithmetic-coding", "arithmetic-coding.gif", GenerateArithmeticCoding),
        new("range-encoding", "range-encoding.gif", GenerateRangeEncoding),
        new("context-adaptive-binary-arithmetic-coding", "context-adaptive-binary-arithmetic-coding.gif", GenerateCabac),
        new("shannon-coding", "shannon-coding.gif", GenerateShannonCoding),
        new("shannon-fano-coding", "shannon-fano-coding.gif", GenerateShannonFanoCoding),
        new("run-length-encoding", "run-length-encoding.gif", GenerateRunLengthEncoding),
        new("delta-encoding", "delta-encoding.gif", GenerateDeltaEncoding),
        new("incremental-encoding", "incremental-encoding.gif", GenerateIncrementalEncoding),
        new("move-to-front-transform", "move-to-front-transform.gif", GenerateMoveToFrontTransform),
        new("burrows-wheeler-transform", "burrows-wheeler-transform.gif", GenerateBurrowsWheelerTransform),
        new("dictionary-coder", "dictionary-coder.gif", GenerateDictionaryCoder),
        new("lz77-and-lz78", "lz77-and-lz78.gif", GenerateLz77AndLz78),
        new("lempel-ziv-welch", "lempel-ziv-welch.gif", GenerateLzw),
        new("lempel-ziv-markov-chain-algorithm", "lempel-ziv-markov-chain-algorithm.gif", GenerateLzma),
        new("lempel-ziv-oberhumer", "lempel-ziv-oberhumer.gif", GenerateLzo),
        new("lzjb", "lzjb.gif", GenerateLzjb),
        new("lzx", "lzx.gif", GenerateLzx),
        new("lzop", "lzop.gif", GenerateLzop),
        new("deflate", "deflate.gif", GenerateDeflate),
        new("gzip", "gzip.gif", GenerateGzip),
        new("bzip2", "bzip2.gif", GenerateBzip2),
        new("brotli", "brotli.gif", GenerateBrotli),
        new("zstandard", "zstandard.gif", GenerateZstandard),
        new("paq", "paq.gif", GeneratePaq),
        new("prediction-by-partial-matching", "prediction-by-partial-matching.gif", GeneratePpm),
        new("context-tree-weighting", "context-tree-weighting.gif", GenerateContextTreeWeighting),
        new("golomb-coding", "golomb-coding.gif", GenerateGolombCoding),
        new("unary-coding", "unary-coding.gif", GenerateUnaryCoding),
        new("elias-gamma-coding", "elias-gamma-coding.gif", GenerateEliasGammaCoding),
        new("elias-delta-coding", "elias-delta-coding.gif", GenerateEliasDeltaCoding),
        new("elias-omega-coding", "elias-omega-coding.gif", GenerateEliasOmegaCoding),
        new("exponential-golomb-coding", "exponential-golomb-coding.gif", GenerateExpGolombCoding),
        new("universal-code", "universal-code.gif", GenerateUniversalCode),
        new("negafibonacci-coding", "negafibonacci-coding.gif", GenerateNegaFibonacciCoding),
        new("gray-code", "gray-code.gif", GenerateGrayCode),
        new("microsoft-point-to-point-compression", "microsoft-point-to-point-compression.gif", GenerateMppc),
        new("compression-and-encoding", "compression-and-encoding.gif", GenerateCompressionGuide),
    ];

    // =========================================================================
    // 1. Lossless compression
    // =========================================================================
    private static void GenerateLosslessCompression(string outputPath)
    {
        const string raw = "AAAABBBCCDAA";
        var chars = raw.Select(c => c.ToString()).ToArray();
        var runs = new (int Count, string Sym, string Code)[]
        {
            (4, "A", "0"),
            (3, "B", "10"),
            (2, "C", "110"),
            (1, "D", "111"),
            (2, "A", "0")
        };

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f < 6; f++)
        {
            int frame = f;
            int delay = f == 5 ? 2600 : 1150;
            steps.Add((delay, (canvas, reg, bold) =>
            {
                string[] titles =
                [
                    "Raw Input Stream (96 bits)",
                    "Frequency & Entropy Analysis",
                    "Run-Length Tokenization",
                    "Prefix Bit-Packing (21 payload bits)",
                    "Prefix-Free Decoding Pass",
                    "Exact Lossless Round-Trip Verified"
                ];
                string[] details =
                [
                    "Input: \"AAAABBBCCDAA\" = 12 ASCII bytes (96 bits) with high symbol redundancy.",
                    "Counts: A=6 (p=0.50), B=3 (p=0.25), C=2 (p=0.17), D=1 (p=0.08). Shannon limit H*12 = 20.7 bits.",
                    "Group consecutive runs -> (4,A), (3,B), (2,C), (1,D), (2,A): 5 compact tokens.",
                    "Assign prefix codes A=0, B=10, C=110, D=111 -> bitstream 0000 101010 110110 111 00.",
                    "Decoder reads prefix bits sequentially without separator ambiguity: 0->A, 10->B, 110->C, 111->D.",
                    "Output \"AAAABBBCCDAA\" == Input byte-for-byte! 96 bits -> 21 bits (4.57x payload compression)."
                ];
                VisualizerPrimitives.DrawTitleHeader(canvas, "Lossless Compression", frame, 6, titles[frame], details[frame]);

                var pipePanel = new SKRect(18, 86, 882, 224);
                RenderHelpers.DrawRoundedPanel(canvas, pipePanel, 12);
                VisualizerPrimitives.DrawPanelTitle(canvas, pipePanel, "End-to-End Lossless Pipeline",
                    frame == 5 ? "CRC Match: 100% Exact" : $"Stage {frame + 1}/6",
                    frame == 5 ? RenderHelpers.Emerald : RenderHelpers.Cyan);

                VisualizerPrimitives.DrawPipelineFlow(canvas, pipePanel,
                [
                    ("1. Raw Bytes", "12B (96b)", frame == 0, frame > 0),
                    ("2. Model", "A:6 B:3 C:2 D:1", frame == 1, frame > 1),
                    ("3. Transform", "5 RLE runs", frame == 2, frame > 2),
                    ("4. Entropy", "21 bits", frame == 3, frame > 3),
                    ("5. Decode", "Exact inverse", frame >= 4, frame == 5)
                ]);

                var leftPanel = new SKRect(18, 236, 486, 448);
                var rightPanel = new SKRect(500, 236, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel,
                    frame < 4 ? "Input Symbol Stream" : "Reconstructed Output Stream");
                var fills = new SKColor[chars.Length];
                for (int i = 0; i < chars.Length; i++)
                {
                    fills[i] = frame switch
                    {
                        0 => RenderHelpers.Cyan,
                        1 => chars[i] == "A" ? RenderHelpers.Emerald : chars[i] == "B" ? RenderHelpers.Amber : VisualizerPrimitives.Violet,
                        4 => i < 8 ? RenderHelpers.Emerald : RenderHelpers.Cyan,
                        5 => RenderHelpers.Emerald,
                        _ => RenderHelpers.NodeDefault
                    };
                }
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(32, 290, 472, 360), chars, fills,
                    chars.Select((_, i) => i.ToString()).ToArray(),
                    frame >= 3 ? chars.Select(c => c == "A" ? "0" : c == "B" ? "10" : c == "C" ? "110" : "111").ToArray() : null);

                VisualizerPrimitives.DrawKeyValueLines(canvas, leftPanel, 392f,
                [
                    ("Raw Size", "12 bytes = 96 bits (8 bits/char)", RenderHelpers.TextMuted),
                    ("Round-Trip", frame == 5 ? "PASS (exact bit-for-bit match)" : "In progress...", frame == 5 ? RenderHelpers.Emerald : RenderHelpers.Amber)
                ]);

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, "Encoded Tokens & Bitstream");
                if (frame < 2)
                {
                    VisualizerPrimitives.DrawKeyValueLines(canvas, rightPanel, 286f,
                    [
                        ("A (count=6)", "p = 0.500 -> -log2(p) = 1.00 bit", RenderHelpers.Emerald),
                        ("B (count=3)", "p = 0.250 -> -log2(p) = 2.00 bits", RenderHelpers.Amber),
                        ("C (count=2)", "p = 0.167 -> -log2(p) = 2.58 bits", VisualizerPrimitives.Violet),
                        ("D (count=1)", "p = 0.083 -> -log2(p) = 3.58 bits", RenderHelpers.Rose),
                        ("Entropy Sum", "H(X) = 1.729 bits/sym (20.7 bits)", RenderHelpers.Cyan)
                    ], 26f);
                }
                else
                {
                    var blocks = runs.Select((r, idx) =>
                        frame == 2
                            ? ($"({r.Count},{r.Sym})", $"run {idx + 1}", RenderHelpers.Amber)
                            : (string.Concat(Enumerable.Repeat(r.Code, r.Count)), $"{r.Count}x{r.Sym}", idx % 2 == 0 ? RenderHelpers.Cyan : RenderHelpers.Emerald)
                    ).ToArray();
                    VisualizerPrimitives.DrawBitBlocks(canvas, rightPanel, blocks, frame == 3 ? 2 : -1);
                }

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Active Stage"),
                    (RenderHelpers.Amber, "Transformed / Model"),
                    (RenderHelpers.Emerald, "Verified Lossless"),
                    (VisualizerPrimitives.Violet, "Prefix Coded")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 2. Entropy encoding
    // =========================================================================
    private static void GenerateEntropyEncoding(string outputPath)
    {
        var syms = new[] { "A", "B", "C", "D" };
        double[] probs = [0.50, 0.25, 0.125, 0.125];
        double[] selfInfo = [1.0, 2.0, 3.0, 3.0];
        string[] codes = ["0", "10", "110", "111"];
        const string msg = "AABACAD";

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f < 6; f++)
        {
            int frame = f;
            steps.Add((f == 5 ? 2600 : 1150, (canvas, reg, bold) =>
            {
                string[] titles =
                [
                    "Skewed Source Distribution",
                    "Self-Information I(x) = -log2(p)",
                    "Shannon Entropy H(X) = 1.75 bits/sym",
                    "Optimal Prefix Code Assignment",
                    "Variable-Length Bit Packing",
                    "Kraft Inequality & Fixed vs Entropy"
                ];
                string[] details =
                [
                    "Source alphabet {A, B, C, D} has non-uniform probabilities [0.50, 0.25, 0.125, 0.125].",
                    "Rare symbols carry more information: I(A)=1b, I(B)=2b, I(C)=3b, I(D)=3b.",
                    "Expected code length lower bound: H(X) = 0.5*1 + 0.25*2 + 0.125*3 + 0.125*3 = 1.75 bits.",
                    "Assign shorter codes to frequent symbols: A->0, B->10, C->110, D->111.",
                    "Encode \"AABACAD\": fixed 2-bit takes 14 bits; entropy coding takes 12 bits.",
                    "Kraft sum = 2^-1 + 2^-2 + 2^-3 + 2^-3 = 1.000 (code is complete and optimal!)."
                ];
                VisualizerPrimitives.DrawTitleHeader(canvas, "Entropy Encoding", frame, 6, titles[frame], details[frame]);

                var leftPanel = new SKRect(18, 86, 480, 448);
                var rightPanel = new SKRect(494, 86, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel,
                    frame == 0 ? "Symbol Probabilities (%)" : "Optimal Bits (-log2 p * 10)",
                    "H = 1.75 b/sym", RenderHelpers.Cyan);

                int[] vals = frame == 0
                    ? [50, 25, 13, 13]
                    : [10, 20, 30, 30];
                var barStates = new BarCellState[4];
                for (int i = 0; i < 4; i++)
                    barStates[i] = frame >= 3 ? BarCellState.Sorted : (frame == 1 ? BarCellState.Active : BarCellState.Pivot);
                VisualizerPrimitives.DrawBarArray(canvas, leftPanel, vals, frame == 0 ? 55 : 35, barStates,
                    syms.Select((s, i) => frame >= 3 ? $"{s}:{codes[i]}" : $"{s}:{probs[i]:0.###}").ToArray());

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, "Code Table & Message Encoding");
                var cells = new string[4, 4];
                var fills = new SKColor[4, 4];
                for (int r = 0; r < 4; r++)
                {
                    cells[r, 0] = syms[r];
                    cells[r, 1] = $"{probs[r]:0.000}";
                    cells[r, 2] = frame >= 1 ? $"{selfInfo[r]:0.0}b" : "?";
                    cells[r, 3] = frame >= 3 ? codes[r] : "-";
                    for (int c = 0; c < 4; c++)
                        fills[r, c] = frame >= 3 && c == 3 ? RenderHelpers.Emerald : (frame == 1 && c == 2 ? RenderHelpers.Amber : RenderHelpers.NodeDefault);
                }
                VisualizerPrimitives.DrawMatrixGrid(canvas, new SKRect(504, 96, 872, 266),
                    null, ["Sym", "p(x)", "-log2(p)", "Code"], cells, fills, frame == 2 ? ((int, int)?)(0, 2) : null);

                if (frame >= 4)
                {
                    var blocks = msg.Select(ch =>
                    {
                        int idx = Array.IndexOf(syms, ch.ToString());
                        return (codes[idx], ch.ToString(), idx == 0 ? RenderHelpers.Emerald : RenderHelpers.Cyan);
                    }).ToArray();
                    VisualizerPrimitives.DrawBitBlocks(canvas, new SKRect(496, 260, 880, 385), blocks);
                    VisualizerPrimitives.DrawKeyValueLines(canvas, rightPanel, 405f,
                    [
                        ("Encoded \"AABACAD\"", "0 0 10 0 110 0 111 (12 bits vs 14 fixed)", RenderHelpers.Emerald),
                        ("Kraft Sum", frame == 5 ? "0.5 + 0.25 + 0.125 + 0.125 = 1.000" : "Checking prefix tree...", RenderHelpers.Cyan)
                    ]);
                }
                else
                {
                    VisualizerPrimitives.DrawKeyValueLines(canvas, rightPanel, 290f,
                    [
                        ("Fixed 2-bit", "2.00 bits/symbol (14 bits total)", RenderHelpers.TextMuted),
                        ("Entropy H(X)", "1.75 bits/symbol (12.25 bits)", RenderHelpers.Cyan),
                        ("Code Rule", "Length l_i = ceil(-log2 p_i)", RenderHelpers.Amber)
                    ], 26f);
                }

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Probability / Bit"),
                    (RenderHelpers.Amber, "Information -log2(p)"),
                    (RenderHelpers.Emerald, "Optimal Prefix Code")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 3. Huffman coding
    // =========================================================================
    private static void GenerateHuffmanCoding(string outputPath)
    {
        // Real min-heap merge on D:1, C:2, B:3, E:4, A:6 (total 16)
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f < 6; f++)
        {
            int frame = f;
            steps.Add((f == 5 ? 2600 : 1200, (canvas, reg, bold) =>
            {
                string[] titles =
                [
                    "Initialize Min-Heap Leaves",
                    "Merge Two Lowest: D(1) + C(2) -> N1(3)",
                    "Merge Next Lowest: N1(3) + B(3) -> N2(6)",
                    "Merge Remaining: E(4) + A(6) -> N3(10)",
                    "Final Root Merge: N2(6) + N3(10) -> Root(16)",
                    "Assign 0/1 Edges & Prefix Codewords"
                ];
                string[] details =
                [
                    "Frequencies: D:1, C:2, B:3, E:4, A:6. Push all 5 symbols into min-priority queue.",
                    "Pop D(1) and C(2) -> create internal node N1(3), push back into heap: [B:3, N1:3, E:4, A:6].",
                    "Pop N1(3) and B(3) -> create internal node N2(6), push back into heap: [E:4, A:6, N2:6].",
                    "Pop E(4) and A(6) -> create internal node N3(10), push back into heap: [N2:6, N3:10].",
                    "Pop N2(6) and N3(10) -> root node Root(16). All 5 symbols placed in binary prefix tree!",
                    "Left edge = 0, Right edge = 1 -> A:11, E:10, B:01, D:000, C:001. Avg = 2.19 bits/sym."
                ];
                VisualizerPrimitives.DrawTitleHeader(canvas, "Huffman Coding", frame, 6, titles[frame], details[frame]);

                var treePanel = new SKRect(18, 86, 580, 448);
                var infoPanel = new SKRect(594, 86, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, treePanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, infoPanel, 12);
                VisualizerPrimitives.DrawPanelTitle(canvas, treePanel, "Huffman Tree Construction");

                var nodes = new List<TreeNodeVis>();
                if (frame == 0)
                {
                    nodes.Add(new(85, 340, "D", "f=1", NodeVisState.Queued));
                    nodes.Add(new(190, 340, "C", "f=2", NodeVisState.Queued));
                    nodes.Add(new(295, 340, "B", "f=3", NodeVisState.Default));
                    nodes.Add(new(400, 340, "E", "f=4", NodeVisState.Default));
                    nodes.Add(new(505, 340, "A", "f=6", NodeVisState.Default));
                }
                else if (frame == 1)
                {
                    nodes.Add(new(138, 250, "N1", "f=3", NodeVisState.Active));
                    nodes.Add(new(85, 355, "D", "1", NodeVisState.Visited, 0, "0"));
                    nodes.Add(new(190, 355, "C", "2", NodeVisState.Visited, 0, "1"));
                    nodes.Add(new(295, 355, "B", "f=3", NodeVisState.Queued));
                    nodes.Add(new(400, 355, "E", "f=4", NodeVisState.Default));
                    nodes.Add(new(505, 355, "A", "f=6", NodeVisState.Default));
                }
                else if (frame == 2)
                {
                    nodes.Add(new(210, 185, "N2", "f=6", NodeVisState.Active));
                    nodes.Add(new(135, 275, "N1", "3", NodeVisState.Visited, 0, "0"));
                    nodes.Add(new(285, 275, "B", "3", NodeVisState.Visited, 0, "1"));
                    nodes.Add(new(85, 368, "D", "1", NodeVisState.Visited, 1, "0"));
                    nodes.Add(new(185, 368, "C", "2", NodeVisState.Visited, 1, "1"));
                    nodes.Add(new(415, 275, "E", "f=4", NodeVisState.Queued));
                    nodes.Add(new(515, 275, "A", "f=6", NodeVisState.Queued));
                }
                else if (frame == 3)
                {
                    nodes.Add(new(205, 195, "N2", "f=6", NodeVisState.Queued));
                    nodes.Add(new(135, 285, "N1", "3", NodeVisState.Visited, 0, "0"));
                    nodes.Add(new(275, 285, "B", "3", NodeVisState.Visited, 0, "1"));
                    nodes.Add(new(85, 375, "D", "1", NodeVisState.Visited, 1, "0"));
                    nodes.Add(new(185, 375, "C", "2", NodeVisState.Visited, 1, "1"));
                    nodes.Add(new(455, 195, "N3", "f=10", NodeVisState.Active));
                    nodes.Add(new(395, 285, "E", "4", NodeVisState.Visited, 5, "0"));
                    nodes.Add(new(515, 285, "A", "6", NodeVisState.Visited, 5, "1"));
                }
                else
                {
                    var stLeaf = frame == 5 ? NodeVisState.Path : NodeVisState.Visited;
                    nodes.Add(new(320, 132, "16", "Root", frame == 4 ? NodeVisState.Active : NodeVisState.Path));
                    nodes.Add(new(200, 212, "6", "N2", NodeVisState.Visited, 0, "0"));
                    nodes.Add(new(450, 212, "10", "N3", NodeVisState.Visited, 0, "1"));
                    nodes.Add(new(132, 298, "3", "N1", NodeVisState.Visited, 1, "0"));
                    nodes.Add(new(268, 298, "B", "01", stLeaf, 1, "1"));
                    nodes.Add(new(395, 298, "E", "10", stLeaf, 2, "0"));
                    nodes.Add(new(510, 298, "A", "11", stLeaf, 2, "1"));
                    nodes.Add(new(82, 384, "D", "000", stLeaf, 3, "0"));
                    nodes.Add(new(182, 384, "C", "001", stLeaf, 3, "1"));
                }
                VisualizerPrimitives.DrawTree(canvas, treePanel, nodes, 20f);

                VisualizerPrimitives.DrawPanelTitle(canvas, infoPanel, "Min-Heap & Codewords");
                string[] heapDesc =
                [
                    "[D:1, C:2, B:3, E:4, A:6]",
                    "[B:3, N1:3, E:4, A:6]",
                    "[E:4, A:6, N2:6]",
                    "[N2:6, N3:10]",
                    "[Root:16] (complete)",
                    "Tree finalized"
                ];
                VisualizerPrimitives.DrawKeyValueLines(canvas, infoPanel, 136f,
                [
                    ("Heap", heapDesc[frame], RenderHelpers.Cyan),
                    ("A (freq 6)", frame >= 5 ? "11 (2 bits)" : "pending", RenderHelpers.Emerald),
                    ("E (freq 4)", frame >= 5 ? "10 (2 bits)" : "pending", RenderHelpers.Emerald),
                    ("B (freq 3)", frame >= 5 ? "01 (2 bits)" : "pending", RenderHelpers.Amber),
                    ("D (freq 1)", frame >= 5 ? "000 (3 bits)" : "pending", VisualizerPrimitives.Violet),
                    ("C (freq 2)", frame >= 5 ? "001 (3 bits)" : "pending", VisualizerPrimitives.Violet),
                    ("Total Bits", frame == 5 ? "35 bits vs 48 fixed (3b)" : "Building bottom-up...", RenderHelpers.Cyan)
                ], 28f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Amber, "Next Heap Pair"),
                    (RenderHelpers.Cyan, "Merged Node"),
                    (RenderHelpers.Emerald, "Final Codewords")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 4. Adaptive Huffman coding
    // =========================================================================
    private static void GenerateAdaptiveHuffmanCoding(string outputPath)
    {
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f < 6; f++)
        {
            int frame = f;
            steps.Add((f == 5 ? 2600 : 1200, (canvas, reg, bold) =>
            {
                string[] titles =
                [
                    "Initialize NYT (Not Yet Transmitted) Root",
                    "Read 'A' (Unseen) -> Split NYT Node",
                    "Read 'B' (Unseen) -> Split NYT Again",
                    "Read 'B' (Seen) -> Weight Violates Sibling Order!",
                    "FGK Sibling Swap -> Rebalance Tree",
                    "Read 'C' (Unseen) -> Final Adaptive Tree"
                ];
                string[] details =
                [
                    "Stream: \"ABBC\". Start with single NYT node (weight 0, order #51). Zero prior table needed.",
                    "First 'A': emit 8-bit 'A', spawn NYT(0) + A(1) under Root(1).",
                    "First 'B': emit NYT='0' + 8-bit 'B', split NYT into NYT(0) + B(1). Root weight -> 2.",
                    "Second 'B': emit code '01', increment B: 1->2. Now B(2) > A(1) at lower order # -> swap!",
                    "Swap B(2) with A(1) to preserve sibling property (weights non-decreasing with node #). B gets code '0'!",
                    "First 'C': emit NYT='10' + 8-bit 'C'. Adaptive tree keeps frequent 'B' at depth 1 (code '0')."
                ];
                VisualizerPrimitives.DrawTitleHeader(canvas, "Adaptive Huffman Coding", frame, 6, titles[frame], details[frame]);

                var treePanel = new SKRect(18, 86, 570, 448);
                var infoPanel = new SKRect(584, 86, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, treePanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, infoPanel, 12);
                VisualizerPrimitives.DrawPanelTitle(canvas, treePanel, "FGK Dynamic Huffman Tree");

                var nodes = new List<TreeNodeVis>();
                if (frame == 0)
                {
                    nodes.Add(new(294, 175, "NYT", "w=0 #51", NodeVisState.Active));
                }
                else if (frame == 1)
                {
                    nodes.Add(new(294, 145, "1", "#51", NodeVisState.Visited));
                    nodes.Add(new(205, 250, "NYT", "w=0 #49", NodeVisState.Queued, 0, "0"));
                    nodes.Add(new(385, 250, "A", "w=1 #50", NodeVisState.Active, 0, "1"));
                }
                else if (frame == 2)
                {
                    nodes.Add(new(300, 140, "2", "#51", NodeVisState.Visited));
                    nodes.Add(new(205, 235, "1", "#49", NodeVisState.Visited, 0, "0"));
                    nodes.Add(new(405, 235, "A", "w=1 #50", NodeVisState.Default, 0, "1"));
                    nodes.Add(new(140, 340, "NYT", "w=0 #47", NodeVisState.Queued, 1, "0"));
                    nodes.Add(new(270, 340, "B", "w=1 #48", NodeVisState.Active, 1, "1"));
                }
                else if (frame == 3)
                {
                    nodes.Add(new(300, 140, "3", "#51", NodeVisState.Visited));
                    nodes.Add(new(205, 235, "2", "#49", NodeVisState.Highlight, 0, "0"));
                    nodes.Add(new(405, 235, "A", "w=1 #50", NodeVisState.Rejected, 0, "1"));
                    nodes.Add(new(140, 340, "NYT", "w=0 #47", NodeVisState.Queued, 1, "0"));
                    nodes.Add(new(270, 340, "B", "w=2 #48!", NodeVisState.Rejected, 1, "1"));
                }
                else if (frame == 4)
                {
                    nodes.Add(new(300, 140, "3", "#51", NodeVisState.Path));
                    nodes.Add(new(205, 235, "1", "#49", NodeVisState.Visited, 0, "0"));
                    nodes.Add(new(405, 235, "B", "w=2 #50", NodeVisState.Path, 0, "1"));
                    nodes.Add(new(140, 340, "NYT", "w=0 #47", NodeVisState.Queued, 1, "0"));
                    nodes.Add(new(270, 340, "A", "w=1 #48", NodeVisState.Active, 1, "1"));
                }
                else
                {
                    nodes.Add(new(300, 132, "4", "#51", NodeVisState.Path));
                    nodes.Add(new(195, 218, "2", "#49", NodeVisState.Visited, 0, "0"));
                    nodes.Add(new(415, 218, "B", "w=2 #50", NodeVisState.Path, 0, "1"));
                    nodes.Add(new(130, 304, "1", "#47", NodeVisState.Visited, 1, "0"));
                    nodes.Add(new(265, 304, "A", "w=1 #48", NodeVisState.Visited, 1, "1"));
                    nodes.Add(new(80, 388, "NYT", "w=0 #45", NodeVisState.Queued, 3, "0"));
                    nodes.Add(new(182, 388, "C", "w=1 #46", NodeVisState.Active, 3, "1"));
                }
                VisualizerPrimitives.DrawTree(canvas, treePanel, nodes, 20f);

                VisualizerPrimitives.DrawPanelTitle(canvas, infoPanel, "Stream & Sibling Invariant");
                string[] emitted =
                [
                    "(none)",
                    "raw('A')",
                    "raw('A') + 0 + raw('B')",
                    "... + 01 (B code)",
                    "B weight 2 -> #50",
                    "... + 00 + raw('C')"
                ];
                char curCh = "ABBC"[Math.Clamp(frame - 1, 0, 3)];
                VisualizerPrimitives.DrawKeyValueLines(canvas, infoPanel, 136f,
                [
                    ("Input", "A  B  B  C", RenderHelpers.TextPrimary),
                    ("Cursor", frame == 0 ? "start" : $"char #{Math.Min(frame, 4)} '{curCh}'", RenderHelpers.Cyan),
                    ("Emitted", emitted[frame], RenderHelpers.Amber),
                    ("Code(B)", frame >= 4 ? "1 (1 bit!)" : (frame >= 2 ? "01 (2 bits)" : "-"), RenderHelpers.Emerald),
                    ("Code(A)", frame >= 4 ? "01 (2 bits)" : (frame >= 1 ? "1 (1 bit)" : "-"), VisualizerPrimitives.Violet),
                    ("Invariant", frame == 3 ? "VIOLATED: #48(2) > #50(1)" : "w(#i) <= w(#j) for i < j", frame == 3 ? RenderHelpers.Rose : RenderHelpers.Emerald)
                ], 30f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Amber, "NYT Node"),
                    (RenderHelpers.Cyan, "Updated Leaf"),
                    (RenderHelpers.Rose, "Order Violation"),
                    (RenderHelpers.Emerald, "Balanced Sibling Order")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 5. Arithmetic coding
    // =========================================================================
    private static void GenerateArithmeticCoding(string outputPath)
    {
        // Real interval subdivision for "ABAC" with A:[0,0.5), B:[0.5,0.75), C:[0.75,1.0)
        const string input = "ABAC";
        var symRanges = new Dictionary<char, (double Lo, double Hi)>
        {
            ['A'] = (0.00, 0.50),
            ['B'] = (0.50, 0.75),
            ['C'] = (0.75, 1.00)
        };

        var history = new List<(string Label, double Lo, double Hi, char? Sym)>
        {
            ("Init [0, 1)", 0.0, 1.0, null)
        };
        double lo = 0.0, hi = 1.0;
        foreach (char ch in input)
        {
            double span = hi - lo;
            var (sLo, sHi) = symRanges[ch];
            double newLo = lo + span * sLo;
            double newHi = lo + span * sHi;
            history.Add(($"'{ch}'", newLo, newHi, ch));
            lo = newLo;
            hi = newHi;
        }
        history.Add(("Tag 0.3046875", lo, hi, null));

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f < history.Count; f++)
        {
            int frame = f;
            steps.Add((f == history.Count - 1 ? 2600 : 1200, (canvas, reg, bold) =>
            {
                var cur = history[frame];
                string stepTitle = frame == 0
                    ? "Initialize Unit Interval [0, 1)"
                    : frame <= input.Length
                        ? $"Subdivide for '{cur.Sym}' -> [{cur.Lo:0.######}, {cur.Hi:0.######})"
                        : "Pick Binary Tag Inside Final Interval";
                string detail = frame == 0
                    ? "Model: A=[0, 0.5), B=[0.5, 0.75), C=[0.75, 1.0). Encode \"ABAC\" into single real fraction."
                    : frame <= input.Length
                        ? $"New interval = lo + span * range('{cur.Sym}') -> width = {(cur.Hi - cur.Lo):0.######}."
                        : "Midpoint 0.3046875 = 0.0100111_2 (7 bits) uniquely decodes back to \"ABAC\"!";

                VisualizerPrimitives.DrawTitleHeader(canvas, "Arithmetic Coding", frame, history.Count, stepTitle, detail);

                var mainPanel = new SKRect(18, 86, 882, 344);
                var botPanel = new SKRect(18, 356, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, mainPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 12);
                VisualizerPrimitives.DrawPanelTitle(canvas, mainPanel, "Zooming Interval Ladder [lo, hi)",
                    $"Width: {(cur.Hi - cur.Lo):0.000000}", RenderHelpers.Cyan);

                // Draw stacked interval zoom bars up to current frame
                int shown = Math.Min(frame + 1, 5);
                for (int r = 0; r < shown; r++)
                {
                    var item = history[r];
                    float y = 132f + r * 40f;
                    float barX = 140f;
                    float barW = 700f;

                    using var lblFont = new SKFont(bold, 12f);
                    using var lblPaint = new SKPaint { Color = r == frame ? RenderHelpers.Cyan : RenderHelpers.TextMuted, IsAntialias = true };
                    canvas.DrawText(r == 0 ? "Start [0,1)" : $"Step {r}: '{item.Sym}'", 32f, y + 18f, SKTextAlign.Left, lblFont, lblPaint);

                    // Draw A (0..0.5), B (0.5..0.75), C (0.75..1.0) inside bar
                    float xA = barX;
                    float wA = barW * 0.50f;
                    float xB = xA + wA;
                    float wB = barW * 0.25f;
                    float xC = xB + wB;
                    float wC = barW * 0.25f;

                    char? nextSym = r + 1 <= input.Length && r < frame ? input[r] : (r == frame && frame > 0 && frame <= input.Length ? history[r].Sym : null);
                    DrawSubBar(canvas, new SKRect(xA, y, xA + wA - 2, y + 26f), "A", RenderHelpers.Emerald, nextSym == 'A');
                    DrawSubBar(canvas, new SKRect(xB, y, xB + wB - 2, y + 26f), "B", RenderHelpers.Amber, nextSym == 'B');
                    DrawSubBar(canvas, new SKRect(xC, y, xC + wC, y + 26f), "C", VisualizerPrimitives.Violet, nextSym == 'C');

                    using var valFont = new SKFont(reg, 10.5f);
                    using var valPaint = new SKPaint { Color = RenderHelpers.TextMuted, IsAntialias = true };
                    canvas.DrawText($"[{item.Lo:0.####}, {item.Hi:0.####})", barX + barW - 4f, y - 3f, SKTextAlign.Right, valFont, valPaint);
                }

                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "Encoded Fractional Tag & Prefix");
                VisualizerPrimitives.DrawKeyValueLines(canvas, botPanel, 400f,
                [
                    ("Current Range", $"[{cur.Lo:0.000000}, {cur.Hi:0.000000})", RenderHelpers.Cyan),
                    ("Binary Tag", frame == history.Count - 1 ? "0.0100111_2 = 39/128 = 0.3046875 (7 bits vs 8 fixed)" : "Refining sub-interval...", frame == history.Count - 1 ? RenderHelpers.Emerald : RenderHelpers.Amber)
                ], 24f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Emerald, "A [0.0, 0.5)"),
                    (RenderHelpers.Amber, "B [0.5, 0.75)"),
                    (VisualizerPrimitives.Violet, "C [0.75, 1.0)"),
                    (RenderHelpers.Cyan, "Selected Sub-Interval")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    private static void DrawSubBar(SKCanvas canvas, SKRect rect, string text, SKColor accent, bool selected)
    {
        using var bg = new SKPaint { Color = selected ? accent : DarkBg, IsAntialias = true };
        using var border = new SKPaint
        {
            Color = selected ? RenderHelpers.TextPrimary : accent,
            IsAntialias = true,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = selected ? 2.2f : 1.3f
        };
        canvas.DrawRoundRect(rect, 4, 4, bg);
        canvas.DrawRoundRect(rect, 4, 4, border);
        var (_, bold) = RenderHelpers.GetSharedFonts();
        using var font = new SKFont(bold, 12f);
        using var txt = new SKPaint { Color = selected ? DarkBg : accent, IsAntialias = true };
        canvas.DrawText(text, rect.MidX, rect.MidY + 4.5f, SKTextAlign.Center, font, txt);
    }

    // =========================================================================
    // 6. Range encoding
    // =========================================================================
    private static void GenerateRangeEncoding(string outputPath)
    {
        // 16-bit integer range encoder on "AAAB" with A:[0,3)/4, B:[3,4)/4
        const string input = "AAAB";
        var snapshots = new List<(string Title, string Detail, uint Low, uint Range, string EmittedBytes, char? Sym)>();

        uint low = 0;
        uint range = 0x10000;
        var outBytes = new List<byte>();

        snapshots.Add(("Init 16-bit Range [low, range)",
            "Integer arithmetic without floats: low = 0x0000, range = 0x10000. Model: A=[0..3)/4, B=[3..4)/4.",
            low, range, "(none)", null));

        foreach (char ch in input)
        {
            uint symLo = ch == 'A' ? 0u : 3u;
            uint symFreq = ch == 'A' ? 3u : 1u;
            uint step = range / 4u;
            low += step * symLo;
            range = step * symFreq;

            snapshots.Add(($"Narrow Interval for '{ch}'",
                $"step = range/4 -> low = 0x{low:X4}, range = 0x{range:X4} (integer math only).",
                low, range, outBytes.Count == 0 ? "(none)" : string.Join(" ", outBytes.Select(b => $"0x{b:X2}")), ch));

            while (range < 0x100)
            {
                byte topByte = (byte)((low >> 8) & 0xFF);
                outBytes.Add(topByte);
                low = (low << 8) & 0xFFFF;
                range <<= 8;
                snapshots.Add(($"Renormalize: Emit Byte 0x{topByte:X2}",
                    $"range < 0x0100 -> shift out top byte 0x{topByte:X2}, scale low/range << 8 -> [0x{low:X4}, +0x{range:X4}).",
                    low, range, string.Join(" ", outBytes.Select(b => $"0x{b:X2}")), ch));
            }
        }

        byte flushHi = (byte)((low >> 8) & 0xFF);
        byte flushLo = (byte)(low & 0xFF);
        outBytes.Add(flushHi);
        outBytes.Add(flushLo);
        snapshots.Add(("Flush Final Low Bytes",
            $"Emit remaining low bytes -> compressed stream: {string.Join(" ", outBytes.Select(b => $"0x{b:X2}"))} ({outBytes.Count} bytes).",
            low, range, string.Join(" ", outBytes.Select(b => $"0x{b:X2}")), null));

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f < snapshots.Count; f++)
        {
            int frame = f;
            steps.Add((f == snapshots.Count - 1 ? 2600 : 1150, (canvas, reg, bold) =>
            {
                var s = snapshots[frame];
                VisualizerPrimitives.DrawTitleHeader(canvas, "Range Encoding", frame, snapshots.Count, s.Title, s.Detail);

                var topPanel = new SKRect(18, 86, 882, 260);
                var botPanel = new SKRect(18, 274, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, topPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, topPanel, "16-bit Integer Interval [low, low + range)",
                    $"low=0x{s.Low:X4}  range=0x{s.Range:X4}", RenderHelpers.Cyan);

                // Visual 0x0000..0xFFFF bar
                var track = new SKRect(44, 150, 856, 198);
                using var tBg = new SKPaint { Color = DarkBg, IsAntialias = true };
                using var tBorder = new SKPaint { Color = RenderHelpers.PanelBorder, IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 1.5f };
                canvas.DrawRoundRect(track, 6, 6, tBg);
                canvas.DrawRoundRect(track, 6, 6, tBorder);

                float x1 = track.Left + (s.Low / 65536f) * track.Width;
                float w = Math.Max(8f, (s.Range / 65536f) * track.Width);
                var activeRect = new SKRect(x1, track.Top + 4f, Math.Min(track.Right, x1 + w), track.Bottom - 4f);
                using var aBg = new SKPaint { Color = s.Title.StartsWith("Renorm") ? RenderHelpers.Amber : RenderHelpers.Emerald, IsAntialias = true };
                canvas.DrawRoundRect(activeRect, 4, 4, aBg);

                VisualizerPrimitives.DrawKeyValueLines(canvas, topPanel, 224f,
                [
                    ("Top Byte", $"0x{(s.Low >> 8) & 0xFF:X2} (shifts out whenever range < 0x0100)", RenderHelpers.Amber),
                    ("Renorm Rule", "Byte-wise output (8x fewer ops than bit-by-bit arithmetic coding)", RenderHelpers.TextMuted)
                ], 22f);

                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "Input Stream & Byte-Renormalized Output");
                var blocks = outBytes.Take(s.EmittedBytes == "(none)" ? 0 : s.EmittedBytes.Split(' ').Length)
                    .Select((b, idx) => ($"0x{b:X2}", $"byte {idx}", RenderHelpers.Emerald))
                    .ToList();
                if (blocks.Count == 0)
                    blocks.Add(("(waiting)", "renorm", RenderHelpers.NodeDefault));
                VisualizerPrimitives.DrawBitBlocks(canvas, botPanel, blocks, blocks.Count - 1);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Emerald, "Active [low, low+range) & Emitted Bytes"),
                    (RenderHelpers.Amber, "Byte Renormalization"),
                    (RenderHelpers.Cyan, "Hex Register State")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 7. CABAC
    // =========================================================================
    private static void GenerateCabac(string outputPath)
    {
        // Unary binarization of coeff=5 -> "111110", tracking (MPS, pState) & interval
        int[] bins = [1, 1, 1, 1, 1, 0];
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        double pMps = 0.62;
        double range = 510.0;
        var outBits = new List<string>();

        for (int f = 0; f < 7; f++)
        {
            int frame = f;
            double snapP = pMps;
            double snapR = range;
            string snapBits = outBits.Count == 0 ? "(empty)" : string.Join("", outBits);
            bool isLps = frame >= 1 && bins[frame - 1] == 0;

            steps.Add((f == 6 ? 2600 : 1100, (canvas, reg, bold) =>
            {
                string title = frame == 0
                    ? "Binarize Syntax Element (5 -> 111110)"
                    : $"Bin {frame - 1} = {bins[frame - 1]} ({(isLps ? "LPS!" : "MPS")})";
                string detail = frame == 0
                    ? "CABAC step 1: map integer coeff=5 to binary bins [1,1,1,1,1,0] before context arithmetic coding."
                    : isLps
                        ? $"Least Probable Symbol hit! Select R_LPS = {snapR:0}, drop MPS prob -> {snapP:0.00}, renormalize bits."
                        : $"Most Probable Symbol hit! Select R_MPS = R - R_LPS ({snapR:0}), boost MPS prob -> {snapP:0.00}.";

                VisualizerPrimitives.DrawTitleHeader(canvas, "CABAC (Context-Adaptive Binary Arithmetic Coding)", frame, 7, title, detail);

                var pipePanel = new SKRect(18, 86, 882, 214);
                var leftPanel = new SKRect(18, 228, 466, 448);
                var rightPanel = new SKRect(480, 228, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, pipePanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, pipePanel, "3-Stage CABAC Pipeline");
                VisualizerPrimitives.DrawPipelineFlow(canvas, pipePanel,
                [
                    ("1. Binarizer", "5 -> 111110", frame == 0, frame > 0),
                    ("2. Context Model", $"MPS=1 p={snapP:0.00}", frame >= 1 && frame <= 5, frame == 6),
                    ("3. Binary AC", $"R={snapR:0} bits:{snapBits}", frame >= 1, frame == 6)
                ]);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, "Bin Stream & MPS/LPS Decisions");
                var labels = bins.Select(b => b.ToString()).ToArray();
                var fills = bins.Select((b, idx) =>
                {
                    if (idx + 1 == frame) return b == 1 ? RenderHelpers.Emerald : RenderHelpers.Rose;
                    if (idx + 1 < frame) return RenderHelpers.Cyan;
                    return RenderHelpers.NodeDefault;
                }).ToArray();
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(34, 282, 450, 354), labels, fills,
                    bins.Select((_, i) => $"b{i}").ToArray(),
                    bins.Select((b, i) => i + 1 <= frame ? (b == 1 ? "MPS" : "LPS") : "?").ToArray());

                VisualizerPrimitives.DrawKeyValueLines(canvas, leftPanel, 386f,
                [
                    ("Context State", $"MPS = 1,  p(MPS) = {snapP:0.00},  p(LPS) = {1 - snapP:0.00}", RenderHelpers.Amber),
                    ("Output Bits", snapBits, RenderHelpers.Emerald)
                ]);

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, "Binary Interval Split (R_MPS vs R_LPS)");
                var barRect = new SKRect(500, 286, 862, 336);
                float splitX = barRect.Left + (float)(barRect.Width * snapP);
                using var mpsPaint = new SKPaint { Color = isLps ? RenderHelpers.NodeDefault : RenderHelpers.Emerald, IsAntialias = true };
                using var lpsPaint = new SKPaint { Color = isLps ? RenderHelpers.Rose : RenderHelpers.Amber, IsAntialias = true };
                canvas.DrawRoundRect(new SKRect(barRect.Left, barRect.Top, splitX - 2, barRect.Bottom), 5, 5, mpsPaint);
                canvas.DrawRoundRect(new SKRect(splitX + 2, barRect.Top, barRect.Right, barRect.Bottom), 5, 5, lpsPaint);

                VisualizerPrimitives.DrawKeyValueLines(canvas, rightPanel, 368f,
                [
                    ("R_MPS width", $"{snapR * snapP:0.0} (64-state LUT, mult-free)", RenderHelpers.Emerald),
                    ("R_LPS width", $"{snapR * (1 - snapP):0.0} (triggers renorm on hit)", RenderHelpers.Rose),
                    ("Used In", "H.264/AVC and H.265/HEVC video", RenderHelpers.TextMuted)
                ]);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Emerald, "MPS Selected"),
                    (RenderHelpers.Rose, "LPS Selected"),
                    (RenderHelpers.Cyan, "Processed Bin"),
                    (RenderHelpers.Amber, "Adapted Context")
                ]);
            }));

            if (f < bins.Length)
            {
                if (bins[f] == 1)
                {
                    range *= pMps;
                    pMps = Math.Min(0.92, pMps + 0.06);
                }
                else
                {
                    range *= (1.0 - pMps);
                    pMps = Math.Max(0.52, pMps - 0.18);
                }
                while (range < 256.0)
                {
                    outBits.Add(bins[f] == 1 ? "0" : "1");
                    range *= 2.0;
                }
            }
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 8. Shannon coding
    // =========================================================================
    private static void GenerateShannonCoding(string outputPath)
    {
        var syms = new[] { "A", "B", "C", "D" };
        double[] probs = [0.40, 0.30, 0.20, 0.10];
        double[] cumF = [0.00, 0.40, 0.70, 0.90];
        int[] lens = [2, 2, 3, 4];
        string[] binF = ["0.0000...", "0.0110...", "0.1011...", "0.1110..."];
        string[] codes = ["00", "01", "101", "1110"];

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f < 6; f++)
        {
            int frame = f;
            steps.Add((f == 5 ? 2600 : 1150, (canvas, reg, bold) =>
            {
                string[] titles =
                [
                    "Sort Symbols by Descending Probability",
                    "Compute Cumulative Probabilities F_i",
                    "Compute Code Lengths l_i = ceil(-log2 p_i)",
                    "Binary Fractional Expansion of F_i",
                    "Truncate F_i to First l_i Bits",
                    "Verify Prefix-Free Property & Average Length"
                ];
                string[] details =
                [
                    "Order alphabet descending: A(0.40), B(0.30), C(0.20), D(0.10).",
                    "Cumulative sum F_i = sum_{j<i} p_j -> F = [0.00, 0.40, 0.70, 0.90].",
                    "Lengths l_i = ceil(-log2 p_i) -> l = [2, 2, 3, 4] bits.",
                    "Convert each F_i into base-2 fraction: 0.40 -> 0.0110..., 0.70 -> 0.1011..., 0.90 -> 0.1110...",
                    "Take first l_i fractional bits: A->00, B->01, C->101, D->1110.",
                    "No codeword is a prefix of another! Expected length L = 2.40 bits/sym (vs H = 1.85)."
                ];
                VisualizerPrimitives.DrawTitleHeader(canvas, "Shannon Coding", frame, 6, titles[frame], details[frame]);

                var tblPanel = new SKRect(18, 86, 882, 344);
                var botPanel = new SKRect(18, 356, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, tblPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, tblPanel, "Shannon Construction Table",
                    frame == 5 ? "L_avg = 2.40 bits/sym" : $"Phase {frame + 1}/6", RenderHelpers.Cyan);

                var cells = new string[4, 6];
                var fills = new SKColor[4, 6];
                for (int r = 0; r < 4; r++)
                {
                    cells[r, 0] = syms[r];
                    cells[r, 1] = $"{probs[r]:0.00}";
                    cells[r, 2] = frame >= 1 ? $"{cumF[r]:0.00}" : "-";
                    cells[r, 3] = frame >= 2 ? $"{lens[r]}" : "-";
                    cells[r, 4] = frame >= 3 ? binF[r] : "-";
                    cells[r, 5] = frame >= 4 ? codes[r] : "-";
                    for (int c = 0; c < 6; c++)
                    {
                        fills[r, c] = (frame == 1 && c == 2) || (frame == 2 && c == 3) || (frame == 3 && c == 4)
                            ? RenderHelpers.Amber
                            : (frame >= 4 && c == 5 ? RenderHelpers.Emerald : RenderHelpers.NodeDefault);
                    }
                }
                VisualizerPrimitives.DrawMatrixGrid(canvas, tblPanel, null,
                    ["Sym", "p_i", "F_i", "l_i", "Binary(F_i)", "Code"], cells, fills,
                    frame >= 1 && frame <= 4 ? ((int, int)?)(0, frame + 1) : null);

                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "Sub-Interval Guarantee");
                VisualizerPrimitives.DrawKeyValueLines(canvas, botPanel, 398f,
                [
                    ("Why Prefix-Free?", "Since F_{i+1} - F_i = p_i >= 2^{-l_i}, truncated binary intervals cannot overlap.", RenderHelpers.Cyan),
                    ("Shannon Bound", "H(X) <= L_shannon < H(X) + 1 (Huffman can beat it by joint tree merge).", RenderHelpers.TextMuted)
                ], 23f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Amber, "Active Column"),
                    (RenderHelpers.Emerald, "Prefix-Free Codeword"),
                    (RenderHelpers.Cyan, "Entropy Bound")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 9. Shannon-Fano coding
    // =========================================================================
    private static void GenerateShannonFanoCoding(string outputPath)
    {
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f < 6; f++)
        {
            int frame = f;
            steps.Add((f == 5 ? 2600 : 1200, (canvas, reg, bold) =>
            {
                string[] titles =
                [
                    "Sort Symbols Descending [A:15, B:7, C:6, D:6, E:5]",
                    "Split 1: {A,B} (22) vs {C,D,E} (17)",
                    "Split Left {A:15} vs {B:7} -> A=00, B=01",
                    "Split Right {C:6, D:6} (12) vs {E:5}",
                    "Split {C:6} vs {D:6} -> C=100, D=101",
                    "Complete Shannon-Fano Prefix Tree"
                ];
                string[] details =
                [
                    "Total weight = 39. Top-down divide-and-conquer partitions sorted symbols into balanced weight halves.",
                    "Best balance point: |22 - 17| = 5. Assign prefix '0' to {A,B} and '1' to {C,D,E}.",
                    "Left group {A:15, B:7} splits into leaves A(00) and B(01).",
                    "Right group {C:6, D:6, E:5} splits into {C,D} (sum 12, prefix 10) vs E (5, prefix 11).",
                    "Remaining pair {C:6, D:6} splits evenly into C(100) and D(101).",
                    "Codes: A=00, B=01, C=100, D=101, E=11 -> avg length 89/39 = 2.28 bits/sym."
                ];
                VisualizerPrimitives.DrawTitleHeader(canvas, "Shannon-Fano Coding", frame, 6, titles[frame], details[frame]);

                var treePanel = new SKRect(18, 86, 580, 448);
                var rightPanel = new SKRect(594, 86, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, treePanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 12);
                VisualizerPrimitives.DrawPanelTitle(canvas, treePanel, "Top-Down Balanced Partition Tree");

                var nodes = new List<TreeNodeVis>
                {
                    new(300, 134, "39", "A..E", frame == 0 ? NodeVisState.Active : NodeVisState.Visited)
                };
                if (frame >= 1)
                {
                    nodes.Add(new(175, 224, "22", "A,B", frame == 1 ? NodeVisState.Active : NodeVisState.Visited, 0, "0"));
                    nodes.Add(new(430, 224, "17", "C,D,E", frame == 1 ? NodeVisState.Active : NodeVisState.Visited, 0, "1"));
                }
                if (frame >= 2)
                {
                    nodes.Add(new(105, 316, "A", "00 (15)", frame == 2 || frame == 5 ? NodeVisState.Path : NodeVisState.Visited, 1, "0"));
                    nodes.Add(new(240, 316, "B", "01 (7)", frame == 2 || frame == 5 ? NodeVisState.Path : NodeVisState.Visited, 1, "1"));
                }
                if (frame >= 3)
                {
                    nodes.Add(new(365, 316, "12", "C,D", frame == 3 ? NodeVisState.Active : NodeVisState.Visited, 2, "0"));
                    nodes.Add(new(495, 316, "E", "11 (5)", frame == 3 || frame == 5 ? NodeVisState.Path : NodeVisState.Visited, 2, "1"));
                }
                if (frame >= 4)
                {
                    nodes.Add(new(310, 396, "C", "100 (6)", frame >= 4 ? NodeVisState.Path : NodeVisState.Visited, 5, "0"));
                    nodes.Add(new(425, 396, "D", "101 (6)", frame >= 4 ? NodeVisState.Path : NodeVisState.Visited, 5, "1"));
                }
                VisualizerPrimitives.DrawTree(canvas, treePanel, nodes, 20f);

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, "Group Splits & Codes");
                VisualizerPrimitives.DrawKeyValueLines(canvas, rightPanel, 136f,
                [
                    ("A (w=15)", frame >= 2 ? "00  (2 bits)" : "in {A..E}", frame >= 2 ? RenderHelpers.Emerald : RenderHelpers.TextMuted),
                    ("B (w=7)", frame >= 2 ? "01  (2 bits)" : "in {A..E}", frame >= 2 ? RenderHelpers.Emerald : RenderHelpers.TextMuted),
                    ("C (w=6)", frame >= 4 ? "100 (3 bits)" : frame >= 3 ? "10?" : "in {C,D,E}", frame >= 4 ? RenderHelpers.Cyan : RenderHelpers.Amber),
                    ("D (w=6)", frame >= 4 ? "101 (3 bits)" : frame >= 3 ? "10?" : "in {C,D,E}", frame >= 4 ? RenderHelpers.Cyan : RenderHelpers.Amber),
                    ("E (w=5)", frame >= 3 ? "11  (2 bits)" : "in {C,D,E}", frame >= 3 ? RenderHelpers.Emerald : RenderHelpers.TextMuted),
                    ("vs Huffman", frame == 5 ? "SF: 2.28b  |  Huffman: 2.21b" : "Top-down greedy split", RenderHelpers.Cyan)
                ], 34f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Active Partition"),
                    (RenderHelpers.Emerald, "Assigned Leaf Code"),
                    (RenderHelpers.Amber, "Sub-Group Pending")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 10. Run-length encoding
    // =========================================================================
    private static void GenerateRunLengthEncoding(string outputPath)
    {
        const string input = "AAAABBBCCDAA";
        var runs = new List<(int Start, int End, int Count, char Sym)>();
        for (int i = 0; i < input.Length;)
        {
            int j = i;
            while (j < input.Length && input[j] == input[i]) j++;
            runs.Add((i, j - 1, j - i, input[i]));
            i = j;
        }

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f <= runs.Count; f++)
        {
            int frame = f;
            bool done = frame == runs.Count;
            steps.Add((done ? 2600 : 1100, (canvas, reg, bold) =>
            {
                string title = done
                    ? "RLE Encoding Complete (12 -> 5 Pairs)"
                    : $"Scan Run #{frame + 1}: '{runs[frame].Sym}' x {runs[frame].Count}";
                string detail = done
                    ? "Output: 4A 3B 2C 1D 2A (10 chars vs 12; huge gains on long runs like Fax/BMP)."
                    : $"Indices [{runs[frame].Start}..{runs[frame].End}] match '{runs[frame].Sym}' -> emit ({runs[frame].Count}, {runs[frame].Sym}).";

                VisualizerPrimitives.DrawTitleHeader(canvas, "Run-Length Encoding (RLE)", frame, runs.Count + 1, title, detail);

                var inPanel = new SKRect(18, 86, 882, 248);
                var outPanel = new SKRect(18, 262, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, inPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, outPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, inPanel, "Input Stream Scan",
                    done ? "12 chars scanned" : $"Cursor [{runs[frame].Start}..{runs[frame].End}]", RenderHelpers.Cyan);

                var labels = input.Select(c => c.ToString()).ToArray();
                var fills = new SKColor[input.Length];
                for (int i = 0; i < input.Length; i++)
                {
                    if (done) fills[i] = RenderHelpers.Emerald;
                    else if (i >= runs[frame].Start && i <= runs[frame].End) fills[i] = RenderHelpers.Cyan;
                    else if (i < runs[frame].Start) fills[i] = RenderHelpers.Emerald;
                    else fills[i] = RenderHelpers.NodeDefault;
                }
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(34, 146, 866, 224), labels, fills,
                    labels.Select((_, i) => $"[{i}]").ToArray(),
                    labels.Select((_, i) => !done && i >= runs[frame].Start && i <= runs[frame].End ? "run" : null).ToArray());

                VisualizerPrimitives.DrawPanelTitle(canvas, outPanel, "Emitted (Count, Symbol) Pairs");
                int emittedCount = done ? runs.Count : frame + 1;
                var blocks = runs.Take(emittedCount)
                    .Select((r, idx) => ($"{r.Count}{r.Sym}", $"run {idx + 1}", idx == frame && !done ? RenderHelpers.Amber : RenderHelpers.Emerald))
                    .ToArray();
                VisualizerPrimitives.DrawBitBlocks(canvas, outPanel, blocks, done ? -1 : emittedCount - 1);

                VisualizerPrimitives.DrawKeyValueLines(canvas, outPanel, 388f,
                [
                    ("Serialized", string.Join(" ", runs.Take(emittedCount).Select(r => $"({r.Count},{r.Sym})")), RenderHelpers.Cyan),
                    ("Note", "Singletons like (1,D) expand 1->2 bytes unless PackBits control headers are used.", RenderHelpers.TextMuted)
                ], 22f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Active Run"),
                    (RenderHelpers.Amber, "Newly Emitted Pair"),
                    (RenderHelpers.Emerald, "Encoded / Done")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 11. Delta encoding
    // =========================================================================
    private static void GenerateDeltaEncoding(string outputPath)
    {
        int[] samples = [100, 103, 105, 104, 108, 110, 107];
        int[] deltas = new int[samples.Length];
        deltas[0] = samples[0];
        for (int i = 1; i < samples.Length; i++)
            deltas[i] = samples[i] - samples[i - 1];

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f < 6; f++)
        {
            int frame = f;
            steps.Add((f == 5 ? 2600 : 1150, (canvas, reg, bold) =>
            {
                string[] titles =
                [
                    "Raw Correlated Samples (8 bits each)",
                    "Store Base Sample x[0] = 100",
                    "Compute Differences d[1..3] = [+3, +2, -1]",
                    "Compute Differences d[4..6] = [+4, +2, -3]",
                    "Decode via Prefix Sum x[i] = x[i-1] + d[i]",
                    "Lossless Round-Trip & Bit Savings"
                ];
                string[] details =
                [
                    "Input [100, 103, 105, 104, 108, 110, 107]: large values (7-8 bits), tiny step changes!",
                    "Emit base value 100 first so receiver has anchor reference.",
                    "Subtract adjacent samples: 103-100=+3, 105-103=+2, 104-105=-1 (fit in 4 signed bits!).",
                    "Continue differences: 108-104=+4, 110-108=+2, 107-110=-3. Max magnitude = 4.",
                    "Decoder accumulates running sum: 100 -> 103 -> 105 -> 104 -> 108 -> 110 -> 107.",
                    "Encoded [100, +3, +2, -1, +4, +2, -3]: 8 + 6*4 = 32 bits vs 56 bits raw (43% saved)."
                ];
                VisualizerPrimitives.DrawTitleHeader(canvas, "Delta Encoding", frame, 6, titles[frame], details[frame]);

                var topPanel = new SKRect(18, 86, 882, 294);
                var botPanel = new SKRect(18, 306, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, topPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, topPanel, "Signal Samples vs Reconstructed Values",
                    frame >= 4 ? "Decoding: Prefix Sum" : "Encoding: Adjacent Diff", RenderHelpers.Cyan);

                var barStates = new BarCellState[samples.Length];
                for (int i = 0; i < samples.Length; i++)
                {
                    if (frame == 0) barStates[i] = BarCellState.Default;
                    else if (frame == 1) barStates[i] = i == 0 ? BarCellState.Pivot : BarCellState.Default;
                    else if (frame == 2) barStates[i] = i <= 3 ? (i == 0 ? BarCellState.Pivot : BarCellState.Active) : BarCellState.Default;
                    else if (frame == 3) barStates[i] = i == 0 ? BarCellState.Pivot : BarCellState.Active;
                    else barStates[i] = BarCellState.Sorted;
                }
                VisualizerPrimitives.DrawBarArray(canvas, topPanel, samples, 120, barStates,
                    samples.Select((_, i) => frame >= 1 && (frame >= 3 || (frame == 2 && i <= 3) || (frame == 1 && i == 0))
                        ? (i == 0 ? "base" : (deltas[i] >= 0 ? $"+{deltas[i]}" : deltas[i].ToString()))
                        : null).ToArray());

                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "Delta Stream (Base + Signed Residuals)");
                int computed = frame switch { 0 => 0, 1 => 1, 2 => 4, _ => samples.Length };
                var dLabels = deltas.Select((d, i) => i < computed ? (i == 0 ? d.ToString() : (d >= 0 ? $"+{d}" : d.ToString())) : "?").ToArray();
                var dFills = deltas.Select((_, i) =>
                {
                    if (i >= computed) return RenderHelpers.NodeDefault;
                    if (i == 0) return RenderHelpers.Cyan;
                    return frame >= 4 ? RenderHelpers.Emerald : RenderHelpers.Amber;
                }).ToArray();
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(34, 344, 866, 424), dLabels, dFills,
                    deltas.Select((_, i) => i == 0 ? "x[0]" : $"d[{i}]").ToArray(),
                    deltas.Select((_, i) => i < computed ? (i == 0 ? "8b" : "4b") : null).ToArray());

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Base Anchor"),
                    (RenderHelpers.Amber, "Delta Residual"),
                    (RenderHelpers.Emerald, "Decoded / Verified")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 12. Incremental encoding (Front coding)
    // =========================================================================
    private static void GenerateIncrementalEncoding(string outputPath)
    {
        string[] words = ["compress", "compression", "compressor", "compute", "computer", "computing"];
        var encoded = new List<(int Lcp, string Suffix)>();
        for (int i = 0; i < words.Length; i++)
        {
            if (i == 0)
            {
                encoded.Add((0, words[0]));
            }
            else
            {
                int k = 0;
                while (k < words[i - 1].Length && k < words[i].Length && words[i - 1][k] == words[i][k])
                    k++;
                encoded.Add((k, words[i][k..]));
            }
        }

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f <= words.Length; f++)
        {
            int frame = f;
            bool done = frame == words.Length;
            steps.Add((done ? 2600 : 1100, (canvas, reg, bold) =>
            {
                string title = done
                    ? "Front-Coding Complete (56 -> 25 Suffix Chars)"
                    : frame == 0
                        ? "Sorted Dictionary Input (56 chars)"
                        : $"Compare \"{words[frame]}\" with \"{words[frame - 1]}\" -> LCP = {encoded[frame].Lcp}";
                string detail = done
                    ? "Every sorted entry stores only (shared_prefix_len, suffix) - used in SSTables, Lucene & B-trees."
                    : frame == 0
                        ? "Sorted entries share long common prefixes; store base word (0, \"compress\") first."
                        : $"First {encoded[frame].Lcp} chars \"{words[frame][..encoded[frame].Lcp]}\" match previous word -> emit ({encoded[frame].Lcp}, \"{encoded[frame].Suffix}\").";

                VisualizerPrimitives.DrawTitleHeader(canvas, "Incremental Encoding (Front Coding)", frame, words.Length + 1, title, detail);

                var tblPanel = new SKRect(18, 86, 882, 356);
                var botPanel = new SKRect(18, 368, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, tblPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, tblPanel, "Sorted Dictionary -> (PrefixLen, Suffix)",
                    done ? "55% char reduction" : $"Word {Math.Min(frame + 1, words.Length)}/{words.Length}", RenderHelpers.Cyan);

                var cells = new string[words.Length, 4];
                var fills = new SKColor[words.Length, 4];
                for (int r = 0; r < words.Length; r++)
                {
                    bool processed = done || r <= frame;
                    bool active = !done && r == frame;
                    cells[r, 0] = $"#{r}";
                    cells[r, 1] = words[r];
                    cells[r, 2] = processed ? encoded[r].Lcp.ToString() : "-";
                    cells[r, 3] = processed ? $"({encoded[r].Lcp}, \"{encoded[r].Suffix}\")" : "pending";
                    for (int c = 0; c < 4; c++)
                    {
                        fills[r, c] = active
                            ? (c >= 2 ? RenderHelpers.Amber : RenderHelpers.Cyan)
                            : processed
                                ? (c >= 2 ? RenderHelpers.Emerald : RenderHelpers.NodeDefault)
                                : RenderHelpers.NodeDefault;
                    }
                }
                VisualizerPrimitives.DrawMatrixGrid(canvas, tblPanel, null,
                    ["Idx", "Original Word", "LCP", "Front-Coded Pair"], cells, fills, done ? null : ((int, int)?)(frame, 3));

                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "Decoder Reconstruction Rule");
                VisualizerPrimitives.DrawKeyValueLines(canvas, botPanel, 412f,
                [
                    ("Reconstruct", "word[i] = word[i-1][0..LCP] + suffix[i]   (fast sequential prefix scan)", RenderHelpers.Cyan)
                ]);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Active Word"),
                    (RenderHelpers.Amber, "Computed (LCP, Suffix)"),
                    (RenderHelpers.Emerald, "Encoded Entry")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 13. Move-to-front transform
    // =========================================================================
    private static void GenerateMoveToFrontTransform(string outputPath)
    {
        const string input = "banana";
        var symList = new List<char> { 'a', 'b', 'n' };
        var snapshots = new List<(string Title, string Detail, char[] ListSnapshot, int[] OutIndices, int ActivePos, int? HitIdx)>();

        snapshots.Add(("Initialize Alphabet List ['a', 'b', 'n']",
            "MTF maintains a dynamic symbol list. Frequent/clustered characters stay near index 0!",
            symList.ToArray(), Array.Empty<int>(), -1, null));

        var emitted = new List<int>();
        for (int i = 0; i < input.Length; i++)
        {
            char ch = input[i];
            int idx = symList.IndexOf(ch);
            emitted.Add(idx);
            symList.RemoveAt(idx);
            symList.Insert(0, ch);

            snapshots.Add(($"Read '{ch}' -> Emit {idx}, Move '{ch}' to Front",
                $"Found '{ch}' at index {idx}. Output {idx}, then move '{ch}' to index 0 -> [{string.Join(", ", symList)}].",
                symList.ToArray(), emitted.ToArray(), i, idx));
        }

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f < snapshots.Count; f++)
        {
            int frame = f;
            steps.Add((f == snapshots.Count - 1 ? 2600 : 1100, (canvas, reg, bold) =>
            {
                var s = snapshots[frame];
                VisualizerPrimitives.DrawTitleHeader(canvas, "Move-to-Front (MTF) Transform", frame, snapshots.Count, s.Title, s.Detail);

                var topPanel = new SKRect(18, 86, 882, 224);
                var leftPanel = new SKRect(18, 236, 444, 448);
                var rightPanel = new SKRect(458, 236, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, topPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, topPanel, "Input String \"banana\"",
                    frame == snapshots.Count - 1 ? "Transform Complete" : $"Step {frame}/{input.Length}", RenderHelpers.Cyan);

                var inLabels = input.Select(c => c.ToString()).ToArray();
                var inFills = input.Select((_, i) =>
                    i == s.ActivePos ? RenderHelpers.Cyan : (i < s.ActivePos ? RenderHelpers.Emerald : RenderHelpers.NodeDefault)).ToArray();
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(44, 134, 856, 204), inLabels, inFills,
                    inLabels.Select((_, i) => $"[{i}]").ToArray(),
                    inLabels.Select((_, i) => i < s.OutIndices.Length ? $"->{s.OutIndices[i]}" : null).ToArray());

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, "Dynamic Symbol List (Index 0 = Front)");
                var listLabels = s.ListSnapshot.Select(c => $"'{c}'").ToArray();
                var listFills = s.ListSnapshot.Select((_, i) =>
                    frame > 0 && i == 0 ? RenderHelpers.Amber : RenderHelpers.NodeDefault).ToArray();
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(44, 294, 418, 376), listLabels, listFills,
                    ["idx 0", "idx 1", "idx 2"],
                    frame > 0 ? new string?[] { "moved!", null, null } : null);

                VisualizerPrimitives.DrawKeyValueLines(canvas, leftPanel, 404f,
                [
                    ("Reversible", "Decoder keeps identical list and looks up list[idx]!", RenderHelpers.TextMuted)
                ]);

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, "Emitted Index Stream");
                var outLabels = Enumerable.Range(0, input.Length)
                    .Select(i => i < s.OutIndices.Length ? s.OutIndices[i].ToString() : "?")
                    .ToArray();
                var outFills = Enumerable.Range(0, input.Length)
                    .Select(i => i == s.OutIndices.Length - 1 ? RenderHelpers.Amber : (i < s.OutIndices.Length ? RenderHelpers.Emerald : RenderHelpers.NodeDefault))
                    .ToArray();
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(478, 294, 862, 376), outLabels, outFills);

                VisualizerPrimitives.DrawKeyValueLines(canvas, rightPanel, 404f,
                [
                    ("Output", s.OutIndices.Length == 0 ? "(empty)" : $"[{string.Join(", ", s.OutIndices)}] (low integers -> RLE/Huffman!)", RenderHelpers.Emerald)
                ]);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Current Input Char"),
                    (RenderHelpers.Amber, "Moved to Index 0 / New Output"),
                    (RenderHelpers.Emerald, "Processed")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 14. Burrows-Wheeler transform
    // =========================================================================
    private static void GenerateBurrowsWheelerTransform(string outputPath)
    {
        const string word = "BANANA$";
        int n = word.Length;
        var rotations = Enumerable.Range(0, n)
            .Select(i => word[i..] + word[..i])
            .ToArray();
        var sorted = rotations
            .Select((rot, origIdx) => (Rot: rot, OrigIdx: origIdx))
            .OrderBy(x => x.Rot, StringComparer.Ordinal)
            .ToArray();
        string firstCol = new(sorted.Select(x => x.Rot[0]).ToArray());
        string lastCol = new(sorted.Select(x => x.Rot[n - 1]).ToArray());
        int primaryIdx = Array.FindIndex(sorted, x => x.OrigIdx == 0);

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f < 6; f++)
        {
            int frame = f;
            steps.Add((f == 5 ? 2600 : 1250, (canvas, reg, bold) =>
            {
                string[] titles =
                [
                    "Input String \"BANANA$\" (with EOF '$')",
                    "Generate All 7 Cyclic Rotations",
                    "Sort Rotation Matrix Lexicographically",
                    "Extract Last Column L = \"ANNB$AA\"",
                    "Notice Equal-Char Runs in L (\"NN\", \"AA\")",
                    "Invertible via LF-Mapping (L -> F)"
                ];
                string[] details =
                [
                    "BWT permutes \"BANANA$\" into a run-friendly string without losing any information.",
                    "Build 7x7 matrix of cyclic left-shifts of \"BANANA$\".",
                    "Sort rows lexicographically ('$'< 'A'< 'B'< 'N'). Original row lands at primary index 4.",
                    $"First col F = \"{firstCol}\", Last col L = \"{lastCol}\". Output = (\"{lastCol}\", idx={primaryIdx}).",
                    "Equal-char contexts group next to each other -> 'N's and 'A's cluster for MTF + RLE!",
                    "Because i-th 'A' in L equals i-th 'A' in F (LF property), original string reconstructs cleanly."
                ];
                VisualizerPrimitives.DrawTitleHeader(canvas, "Burrows-Wheeler Transform (BWT)", frame, 6, titles[frame], details[frame]);

                var matPanel = new SKRect(18, 86, 540, 448);
                var infoPanel = new SKRect(554, 86, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, matPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, infoPanel, 12);

                string[] activeRows = frame <= 1 ? rotations : sorted.Select(x => x.Rot).ToArray();
                VisualizerPrimitives.DrawPanelTitle(canvas, matPanel,
                    frame <= 1 ? "Unsorted Cyclic Rotations" : "Sorted Rotation Matrix (F ... L)",
                    frame >= 3 ? $"L = \"{lastCol}\"" : null, RenderHelpers.Emerald);

                var cells = new string[n, n];
                var fills = new SKColor[n, n];
                for (int r = 0; r < n; r++)
                {
                    for (int c = 0; c < n; c++)
                    {
                        cells[r, c] = activeRows[r][c].ToString();
                        if (frame == 0)
                            fills[r, c] = r == 0 ? RenderHelpers.Cyan : RenderHelpers.NodeDefault;
                        else if (frame == 1)
                            fills[r, c] = c == n - 1 ? RenderHelpers.NodeDefault : RenderHelpers.NodeDefault;
                        else if (frame == 2)
                            fills[r, c] = r == primaryIdx ? RenderHelpers.Cyan : RenderHelpers.NodeDefault;
                        else if (frame >= 3)
                        {
                            if (c == n - 1) fills[r, c] = RenderHelpers.Emerald;
                            else if (c == 0 && frame >= 5) fills[r, c] = RenderHelpers.Amber;
                            else if (r == primaryIdx) fills[r, c] = RenderHelpers.Cyan;
                            else fills[r, c] = RenderHelpers.NodeDefault;
                        }
                    }
                }
                var colHdrs = Enumerable.Range(0, n)
                    .Select(c => frame >= 3 && c == 0 ? "F" : (frame >= 3 && c == n - 1 ? "L" : $"c{c}"))
                    .ToArray();
                var rowHdrs = Enumerable.Range(0, n).Select(r => $"r{r}").ToArray();
                VisualizerPrimitives.DrawMatrixGrid(canvas, matPanel, rowHdrs, colHdrs, cells, fills,
                    frame >= 2 ? ((int, int)?)(primaryIdx, n - 1) : null);

                VisualizerPrimitives.DrawPanelTitle(canvas, infoPanel, "BWT Output & Properties");
                VisualizerPrimitives.DrawKeyValueLines(canvas, infoPanel, 136f,
                [
                    ("Input", "\"BANANA$\"", RenderHelpers.TextPrimary),
                    ("First Col F", frame >= 2 ? $"\"{firstCol}\"" : "(unsorted)", RenderHelpers.Amber),
                    ("Last Col L", frame >= 3 ? $"\"{lastCol}\"" : "(pending sort)", RenderHelpers.Emerald),
                    ("Primary Idx", frame >= 3 ? $"row {primaryIdx} (\"BANANA$\")" : "-", RenderHelpers.Cyan),
                    ("Clustering", frame >= 4 ? "NN and AA grouped together!" : "Waiting for sort...", RenderHelpers.Emerald),
                    ("Inverse LF", frame >= 5 ? "L[0]='A' (1st A) -> F[1] -> 'N'..." : "Used in bzip2", VisualizerPrimitives.Violet)
                ], 34f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Original Row (idx 4)"),
                    (RenderHelpers.Emerald, "Last Column L (Output)"),
                    (RenderHelpers.Amber, "Sorted First Column F")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 15. Dictionary coder
    // =========================================================================
    private static void GenerateDictionaryCoder(string outputPath)
    {
        const string input = "TOBEORNOTTOBEORTOBEORNOT";
        // Simulate greedy dictionary phrase matching with dynamic growth
        var trace = new List<(int Pos, int Len, int DictIdx, string Phrase, string Action, List<(int Idx, string Word)> DictSnap, List<string> TokensSnap)>();
        var dict = new List<string> { "TOBE", "OR", "NOT" };
        var tokens = new List<string>();
        int pos = 0;

        trace.Add((0, 0, -1, "", "Initial Seed Dictionary: {0:TOBE, 1:OR, 2:NOT}", dict.Select((w, i) => (i, w)).ToList(), []));

        while (pos < input.Length)
        {
            int bestIdx = -1;
            int bestLen = 0;
            for (int i = 0; i < dict.Count; i++)
            {
                string w = dict[i];
                if (w.Length > bestLen && pos + w.Length <= input.Length && input.AsSpan(pos, w.Length).SequenceEqual(w))
                {
                    bestLen = w.Length;
                    bestIdx = i;
                }
            }

            if (bestIdx >= 0)
            {
                string matched = dict[bestIdx];
                tokens.Add($"D[{bestIdx}]");
                string action = $"Match \"{matched}\" at pos {pos} -> emit D[{bestIdx}]";
                if (pos + bestLen < input.Length && dict.Count < 6)
                {
                    string nextPhrase = input.Substring(pos, Math.Min(input.Length - pos, bestLen + 2));
                    if (!dict.Contains(nextPhrase))
                    {
                        dict.Add(nextPhrase);
                        action += $" + add D[{dict.Count - 1}]=\"{nextPhrase}\"";
                    }
                }
                trace.Add((pos, bestLen, bestIdx, matched, action, dict.Select((w, i) => (i, w)).ToList(), [.. tokens]));
                pos += bestLen;
            }
            else
            {
                string lit = input[pos].ToString();
                tokens.Add($"'{lit}'");
                trace.Add((pos, 1, -1, lit, $"No match at pos {pos} -> emit literal '{lit}'", dict.Select((w, i) => (i, w)).ToList(), [.. tokens]));
                pos++;
            }
        }

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f < trace.Count; f++)
        {
            int frame = f;
            var t = trace[frame];
            bool done = frame == trace.Count - 1;
            Action<SKCanvas, SKTypeface, SKTypeface> draw = (canvas, reg, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Dictionary Coder", frame, trace.Count,
                    frame == 0 ? "Initialize Phrase Dictionary" : t.Action,
                    $"Input ({input.Length}B): \"{input}\" -> {t.TokensSnap.Count} tokens emitted so far.");

                var topPanel = new SKRect(18, 86, 882, 224);
                var leftPanel = new SKRect(18, 236, 446, 448);
                var rightPanel = new SKRect(460, 236, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, topPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, topPanel, "Input Byte Stream & Longest-Match Probe");
                var chars = input.Select(c => c.ToString()).ToArray();
                var cFills = new SKColor[chars.Length];
                for (int i = 0; i < chars.Length; i++)
                {
                    if (frame > 0 && i >= t.Pos && i < t.Pos + t.Len)
                        cFills[i] = t.DictIdx >= 0 ? RenderHelpers.Emerald : RenderHelpers.Amber;
                    else if (i < t.Pos)
                        cFills[i] = RenderHelpers.Cyan;
                    else
                        cFills[i] = RenderHelpers.NodeDefault;
                }
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(28, 134, 872, 204), chars, cFills,
                    chars.Select((_, i) => i % 4 == 0 ? i.ToString() : null).ToArray());

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, "Phrase Dictionary Table");
                var rows = t.DictSnap.Select(d =>
                    ($"D[{d.Idx}]", $"\"{d.Word}\" (len={d.Word.Length})", (SKColor?)(d.Idx == t.DictIdx ? RenderHelpers.Emerald : RenderHelpers.TextPrimary)))
                    .ToList();
                VisualizerPrimitives.DrawKeyValueLines(canvas, leftPanel, 282f, rows, 25f);

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, "Emitted Token Stream");
                (string Bits, string Tag, SKColor Color)[] blocks = t.TokensSnap.Count == 0
                    ? [("(empty)", "start", RenderHelpers.NodeDefault)]
                    : t.TokensSnap.Select((tok, idx) => (tok, $"t{idx}", idx == t.TokensSnap.Count - 1 ? RenderHelpers.Amber : RenderHelpers.Cyan)).ToArray();
                VisualizerPrimitives.DrawBitBlocks(canvas, rightPanel, blocks, t.TokensSnap.Count - 1);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Emerald, "Matched Dictionary Phrase"),
                    (RenderHelpers.Amber, "Literal / Latest Token"),
                    (RenderHelpers.Cyan, "Already Encoded")
                ]);
            };
            steps.Add((1000, draw));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 16. LZ77 and LZ78
    // =========================================================================
    private static void GenerateLz77AndLz78(string outputPath)
    {
        const string input = "ABABCBABABC";
        // Real LZ77 pass
        var lz77Tokens = new List<(int Pos, int Dist, int Len, char Next)>();
        int p77 = 0;
        while (p77 < input.Length)
        {
            int bestD = 0, bestL = 0;
            for (int d = 1; d <= p77; d++)
            {
                int l = 0;
                while (p77 + l < input.Length - 1 && input[p77 - d + l] == input[p77 + l])
                    l++;
                if (l > bestL) { bestL = l; bestD = d; }
            }
            char next = input[Math.Min(p77 + bestL, input.Length - 1)];
            lz77Tokens.Add((p77, bestD, bestL, next));
            p77 += bestL + 1;
        }

        // Real LZ78 pass
        var lz78Trie = new Dictionary<string, int> { [""] = 0 };
        var lz78Tokens = new List<(int ParentIdx, char Next, int NewIdx, string NewPhrase)>();
        int p78 = 0;
        while (p78 < input.Length)
        {
            string cur = "";
            int lastIdx = 0;
            while (p78 < input.Length && lz78Trie.TryGetValue(cur + input[p78], out int idx))
            {
                cur += input[p78];
                lastIdx = idx;
                p78++;
            }
            char ch = p78 < input.Length ? input[p78++] : '$';
            string newPhrase = cur + ch;
            int newId = lz78Trie.Count;
            if (!lz78Trie.ContainsKey(newPhrase))
                lz78Trie[newPhrase] = newId;
            lz78Tokens.Add((lastIdx, ch, newId, newPhrase));
        }

        int totalFrames = Math.Max(lz77Tokens.Count, lz78Tokens.Count) + 1;
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f < totalFrames; f++)
        {
            int frame = f;
            bool done = frame == totalFrames - 1;
            steps.Add((done ? 2600 : 1200, (canvas, reg, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "LZ77 vs LZ78 Comparison", frame, totalFrames,
                    done ? "Side-by-Side Parsing Complete" : $"Step {frame + 1}: Sliding Window vs Dynamic Trie",
                    $"Input \"{input}\": LZ77 emits (dist, len, next) from search buffer; LZ78 emits (trieIdx, next) into growing trie.");

                var topPanel = new SKRect(18, 86, 882, 260);
                var botPanel = new SKRect(18, 272, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, topPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 12);

                // Top: LZ77
                int k77 = Math.Min(frame, lz77Tokens.Count - 1);
                var tok77 = lz77Tokens[k77];
                VisualizerPrimitives.DrawPanelTitle(canvas, topPanel,
                    "LZ77: Sliding Window [Search Buffer | Lookahead]",
                    $"Latest: ({tok77.Dist}, {tok77.Len}, '{tok77.Next}')", RenderHelpers.Cyan);

                var chars = input.Select(c => c.ToString()).ToArray();
                var f77 = new SKColor[input.Length];
                for (int i = 0; i < input.Length; i++)
                {
                    if (tok77.Len > 0 && i >= tok77.Pos - tok77.Dist && i < tok77.Pos - tok77.Dist + tok77.Len)
                        f77[i] = RenderHelpers.Amber;
                    else if (i >= tok77.Pos && i <= Math.Min(input.Length - 1, tok77.Pos + tok77.Len))
                        f77[i] = RenderHelpers.Cyan;
                    else if (i < tok77.Pos)
                        f77[i] = RenderHelpers.Emerald;
                    else
                        f77[i] = RenderHelpers.NodeDefault;
                }
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(34, 130, 866, 198), chars, f77,
                    chars.Select((_, i) => i < tok77.Pos ? "buf" : "ahead").ToArray());
                VisualizerPrimitives.DrawKeyValueLines(canvas, topPanel, 224f,
                [
                    ("LZ77 Tokens", string.Join(" ", lz77Tokens.Take(Math.Min(frame + 1, lz77Tokens.Count)).Select(t => $"({t.Dist},{t.Len},{t.Next})")), RenderHelpers.Emerald)
                ]);

                // Bottom: LZ78
                int k78 = Math.Min(frame + 1, lz78Tokens.Count);
                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel,
                    "LZ78: Explicit Dictionary Trie (idx, char)",
                    $"Entries: {k78 + 1}", VisualizerPrimitives.Violet);
                var blocks78 = lz78Tokens.Take(k78)
                    .Select((t, idx) => ($"({t.ParentIdx},'{t.Next}')", $"{t.NewIdx}:\"{t.NewPhrase}\"", idx == k78 - 1 ? RenderHelpers.Amber : VisualizerPrimitives.Violet))
                    .ToArray();
                VisualizerPrimitives.DrawBitBlocks(canvas, botPanel, blocks78, k78 - 1);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "LZ77 Lookahead Match"),
                    (RenderHelpers.Amber, "LZ77 Search Match / Active LZ78"),
                    (RenderHelpers.Emerald, "LZ77 History"),
                    (VisualizerPrimitives.Violet, "LZ78 Trie Entries")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 17. Lempel-Ziv-Welch (LZW)
    // =========================================================================
    private static void GenerateLzw(string outputPath)
    {
        const string input = "TOBEORNOTTOBEOR";
        var dict = new Dictionary<string, int>();
        foreach (char c in input.Distinct())
            dict[c.ToString()] = c;
        int nextCode = 256;

        var snapshots = new List<(string Title, string Detail, int Cursor, string P, string C, int? OutCode, string? Added, Dictionary<string, int> DictSnap, List<int> Outputs)>();
        string p = input[0].ToString();
        var outputs = new List<int>();
        snapshots.Add(("Init LZW Table (ASCII 0..255)",
            $"Input \"{input}\": initialize P = \"{p}\". Codes 0..255 hold single chars; new phrases start at 256.",
            0, p, "", null, null, new Dictionary<string, int>(dict), []));

        for (int i = 1; i < input.Length; i++)
        {
            char c = input[i];
            string pc = p + c;
            if (dict.ContainsKey(pc))
            {
                p = pc;
                snapshots.Add(($"\"{pc}\" Found in Table -> Extend P",
                    $"P+C = \"{pc}\" is already code {dict[pc]}. Keep extending P = \"{p}\".",
                    i, p, c.ToString(), null, null, new Dictionary<string, int>(dict), [.. outputs]));
            }
            else
            {
                int emit = dict[p];
                outputs.Add(emit);
                int addedCode = nextCode++;
                dict[pc] = addedCode;
                string prevP = p;
                p = c.ToString();
                if (snapshots.Count < 10 || i >= input.Length - 2)
                {
                    snapshots.Add(($"Emit {emit} (\"{prevP}\"), Add {addedCode}=\"{pc}\"",
                        $"\"{pc}\" unseen: emit code({prevP})={emit}, insert {addedCode}:\"{pc}\", reset P=\"{p}\".",
                        i, prevP, c.ToString(), emit, $"{addedCode}=\"{pc}\"", new Dictionary<string, int>(dict), [.. outputs]));
                }
            }
        }
        int lastEmit = dict[p];
        outputs.Add(lastEmit);
        snapshots.Add(($"Flush Final P = \"{p}\" -> Emit {lastEmit}",
            $"End of stream: emit {lastEmit}. Total: {outputs.Count} codes vs {input.Length} bytes; decoder rebuilds identical table!",
            input.Length - 1, p, "EOF", lastEmit, null, new Dictionary<string, int>(dict), [.. outputs]));

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f < snapshots.Count; f++)
        {
            int frame = f;
            var s = snapshots[frame];
            Action<SKCanvas, SKTypeface, SKTypeface> draw = (canvas, reg, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Lempel-Ziv-Welch (LZW)", frame, snapshots.Count, s.Title, s.Detail);

                var topPanel = new SKRect(18, 86, 882, 214);
                var leftPanel = new SKRect(18, 226, 470, 448);
                var rightPanel = new SKRect(484, 226, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, topPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, topPanel, "Input Stream & Current Scan",
                    $"P = \"{s.P}\"  C = '{s.C}'", RenderHelpers.Cyan);
                var chars = input.Select(ch => ch.ToString()).ToArray();
                var cFills = Enumerable.Range(0, input.Length).Select(i =>
                    i == s.Cursor ? RenderHelpers.Amber : (i < s.Cursor ? RenderHelpers.Emerald : RenderHelpers.NodeDefault)).ToArray();
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(34, 130, 866, 196), chars, cFills);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, "New Dictionary Entries (>= 256)");
                var addedItems = s.DictSnap.Where(kv => kv.Value >= 256).OrderBy(kv => kv.Value).ToList();
                var rows = addedItems.TakeLast(7).Select(kv =>
                    ($"Code {kv.Value}", $"\"{kv.Key}\"", (SKColor?)(kv.Value == addedItems.Last().Value ? RenderHelpers.Amber : RenderHelpers.Emerald)))
                    .ToList();
                if (rows.Count == 0) rows.Add(("256+", "(none yet)", RenderHelpers.TextMuted));
                VisualizerPrimitives.DrawKeyValueLines(canvas, leftPanel, 272f, rows, 24f);

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, "Emitted LZW Code Stream");
                (string Bits, string Tag, SKColor Color)[] outBlocks = s.Outputs.Count == 0
                    ? [("(none)", "init", RenderHelpers.NodeDefault)]
                    : s.Outputs.Select((code, idx) => (code.ToString(), code >= 256 ? "dict" : ((char)code).ToString(),
                        idx == s.Outputs.Count - 1 ? RenderHelpers.Amber : RenderHelpers.Cyan)).ToArray();
                VisualizerPrimitives.DrawBitBlocks(canvas, rightPanel, outBlocks, s.Outputs.Count - 1);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Amber, "Current C / New Entry"),
                    (RenderHelpers.Cyan, "Emitted Code"),
                    (RenderHelpers.Emerald, "Scanned Input / Table")
                ]);
            };
            steps.Add((1000, draw));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 18. LZMA (Lempel-Ziv-Markov chain algorithm)
    // =========================================================================
    private static void GenerateLzma(string outputPath)
    {
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        string[] states = ["0 (Lit-Lit)", "0 (Lit-Lit)", "7 (Lit-Match)", "7 (Match-Lit)", "8 (Lit-Rep)", "10 (Rep-Rep)"];
        string[] reps = ["rep0=0, rep1=0", "rep0=0, rep1=0", "rep0=4, rep1=0", "rep0=4, rep1=0", "rep0=4 (reused!)", "rep0=4 (hit)"];
        string[] probs = ["isMatch=0.50", "isMatch=0.35", "isMatch=0.68", "isRep=0.55", "isRepG0=0.78", "range=0x04A2"];

        for (int f = 0; f < 6; f++)
        {
            int frame = f;
            steps.Add((f == 5 ? 2600 : 1150, (canvas, reg, bold) =>
            {
                string[] titles =
                [
                    "Input Stream + BT4 Match Finder Init",
                    "Encode Literal 'A' (Markov State 0)",
                    "BT4 Finds Match (dist=4, len=3) -> Update rep0=4",
                    "Literal 'C' Updates Markov State (7 -> 4)",
                    "Repeat-Match Cache Hit on rep0=4 (Zero Dist Bits!)",
                    "Context-Modeled Range Coder Finalizes Bitstream"
                ];
                string[] details =
                [
                    "Stream \"ABABCBABABC\": LZMA pairs a binary-tree match finder with a Markov-state range coder.",
                    "No prior match -> isMatch=0, encode literal 'A' with context prob[prevByte].",
                    "Match \"AB\" at dist=4, len=2 -> push dist=4 into 4-slot repeat cache (rep0=4), state -> 7.",
                    "Literal 'C' transitions 12-state Markov FSM; context probs adapt on every encoded bit.",
                    "At \"ABAB\", distance 4 equals rep0 -> encode isRep=1, isRepG0=0 instead of full 32-bit distance!",
                    "Range coder compresses match/rep flags, lengths, and literals near Shannon entropy (used in 7z/xz)."
                ];
                VisualizerPrimitives.DrawTitleHeader(canvas, "LZMA (Lempel-Ziv-Markov Chain)", frame, 6, titles[frame], details[frame]);

                var pipePanel = new SKRect(18, 86, 882, 224);
                var leftPanel = new SKRect(18, 236, 468, 448);
                var rightPanel = new SKRect(482, 236, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, pipePanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, pipePanel, "LZMA Architecture Pipeline");
                VisualizerPrimitives.DrawPipelineFlow(canvas, pipePanel,
                [
                    ("1. Match Finder", frame >= 2 ? "BT4 d=4 l=3" : "Scanning...", frame == 0 || frame == 2, frame > 2),
                    ("2. Rep0..3 Cache", reps[frame], frame == 4, frame > 4),
                    ("3. Markov FSM", states[frame], frame == 1 || frame == 3, frame > 3),
                    ("4. Range Coder", probs[frame], frame == 5, false)
                ]);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, "Markov State & Repeat Cache");
                VisualizerPrimitives.DrawKeyValueLines(canvas, leftPanel, 282f,
                [
                    ("FSM State", states[frame], RenderHelpers.Cyan),
                    ("Rep0 (MRU)", frame >= 2 ? "4 (\"ABAB\" offset)" : "0", frame == 4 ? RenderHelpers.Emerald : RenderHelpers.TextPrimary),
                    ("Rep1..Rep3", "[0, 0, 0]", RenderHelpers.TextMuted),
                    ("Pos State", $"pos & pbMask = {frame & 3}", RenderHelpers.Amber)
                ], 30f);

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, "Adaptive Bit Probabilities (11-bit)");
                int[] pVals = frame switch
                {
                    0 => [50, 50, 50, 50],
                    1 => [35, 50, 50, 62],
                    2 => [68, 40, 50, 62],
                    3 => [55, 55, 50, 70],
                    _ => [72, 78, 84, 75]
                };
                var pStates = new BarCellState[] { BarCellState.Pivot, BarCellState.Active, BarCellState.Sorted, BarCellState.Compare };
                VisualizerPrimitives.DrawBarArray(canvas, rightPanel, pVals, 100, pStates,
                    ["isMatch", "isRep", "isRepG0", "LitProb"]);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Match / FSM Active"),
                    (RenderHelpers.Amber, "Adapted Prob / Rep Flag"),
                    (RenderHelpers.Emerald, "Rep0 Cache Hit")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 19. LZO (Lempel-Ziv-Oberhumer)
    // =========================================================================
    private static void GenerateLzo(string outputPath)
    {
        const string input = "ABCDABCDXYABCDABCD";
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f < 6; f++)
        {
            int frame = f;
            steps.Add((f == 5 ? 2600 : 1100, (canvas, reg, bold) =>
            {
                string[] titles =
                [
                    "Initialize Direct-Mapped Hash Table (No Chains)",
                    "Hash Probe \"ABCD\" -> Miss, Buffer Literal Run",
                    "Hash Probe at pos 4 -> Hit pos 0! (dist=4, len=4)",
                    "Literals \"XY\" -> Accumulate Literal Run",
                    "Hash Probe at pos 10 -> Match len=8!",
                    "Emit Compact LZO1X Tokens (Fast Decompression)"
                ];
                string[] details =
                [
                    "LZO trades ~2% ratio for blazing speed: single 4-byte hash lookup, zero linked-list chains.",
                    "Hash(ABCD) -> slot empty. Store dict[h]=0, advance literal run count (lit=4).",
                    "At pos 4, dict[Hash(ABCD)] == 0! Match len=4 -> flush 4 literals + M2 match (d=4, l=4).",
                    "Bytes 'X','Y' miss hash -> literal run (lit=2).",
                    "At pos 10, hash hits pos 0 -> extend forward up to len=8 (\"ABCDABCD\")!",
                    "Decompressor copies 4/8 bytes at a time with minimal branches (hundreds of MB/s)."
                ];
                VisualizerPrimitives.DrawTitleHeader(canvas, "LZO (Lempel-Ziv-Oberhumer)", frame, 6, titles[frame], details[frame]);

                var topPanel = new SKRect(18, 86, 882, 224);
                var leftPanel = new SKRect(18, 236, 468, 448);
                var rightPanel = new SKRect(482, 236, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, topPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, topPanel, "Input Buffer \"ABCDABCDXYABCDABCD\"",
                    frame == 5 ? "18B -> 6 tokens" : $"Stage {frame + 1}/6", RenderHelpers.Cyan);

                var chars = input.Select(c => c.ToString()).ToArray();
                var cFills = new SKColor[chars.Length];
                for (int i = 0; i < chars.Length; i++)
                {
                    if (frame == 1 && i < 4) cFills[i] = RenderHelpers.Amber;
                    else if (frame == 2 && i >= 4 && i < 8) cFills[i] = RenderHelpers.Emerald;
                    else if (frame == 3 && i >= 8 && i < 10) cFills[i] = RenderHelpers.Amber;
                    else if (frame >= 4 && i >= 10) cFills[i] = RenderHelpers.Emerald;
                    else if (frame > 1 && i < 8) cFills[i] = RenderHelpers.Cyan;
                    else cFills[i] = RenderHelpers.NodeDefault;
                }
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(30, 132, 870, 204), chars, cFills);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, "Direct-Mapped Hash Table (4B -> Offset)");
                VisualizerPrimitives.DrawKeyValueLines(canvas, leftPanel, 282f,
                [
                    ("h(\"ABCD\")", frame >= 1 ? "pos 0 -> updated pos 10" : "empty", RenderHelpers.Emerald),
                    ("h(\"XYAB\")", frame >= 3 ? "pos 8 (miss)" : "empty", RenderHelpers.Amber),
                    ("Collision Policy", "Overwrite directly (O(1) per byte!)", RenderHelpers.Cyan),
                    ("Match Types", "M1/M2 (<=2KB), M3 (<=16KB), M4 (<=48KB)", RenderHelpers.TextMuted)
                ], 30f);

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, "LZO1X Output Tokens");
                var toks = new List<(string Bits, string Tag, SKColor Color)>();
                if (frame >= 2) toks.Add(("LIT(4):ABCD", "4B", RenderHelpers.Amber));
                if (frame >= 2) toks.Add(("M2(d=4,l=4)", "2B", RenderHelpers.Emerald));
                if (frame >= 4) toks.Add(("LIT(2):XY", "2B", RenderHelpers.Amber));
                if (frame >= 4) toks.Add(("M2(d=10,l=8)", "2B", RenderHelpers.Emerald));
                if (frame == 5) toks.Add(("EOF(M4)", "3B", RenderHelpers.Cyan));
                if (toks.Count == 0) toks.Add(("(scanning...)", "O(1)", RenderHelpers.NodeDefault));
                VisualizerPrimitives.DrawBitBlocks(canvas, rightPanel, toks, toks.Count - 1);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Amber, "Literal Run"),
                    (RenderHelpers.Emerald, "Hash Match Token"),
                    (RenderHelpers.Cyan, "Encoded / EOF")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 20. LZJB
    // =========================================================================
    private static void GenerateLzjb(string outputPath)
    {
        const string input = "ABCDABCD1234ABCD";
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f < 6; f++)
        {
            int frame = f;
            steps.Add((f == 5 ? 2600 : 1100, (canvas, reg, bold) =>
            {
                string[] titles =
                [
                    "LZJB: ZFS Fast Compression (~50 lines of C)",
                    "Items 0..3: Emit Literals 'A','B','C','D' (copymap bits = 0)",
                    "Item 4: Hash Hit at offset=4 -> Match len=4 (copymap bit = 1!)",
                    "Items 5..8: Literals '1','2','3','4' (copymap bits = 0)",
                    "Item 9: Hash Hit at offset=12 -> Match len=4 (copymap bit = 1)",
                    "Pack 8-Item Copymap Byte + 16-bit (len, offset) Tokens"
                ];
                string[] details =
                [
                    "LZJB uses an 8-bit copymap control byte before every 8 items: 0=literal byte, 1=2-byte match.",
                    "First 4 bytes miss 1024-entry lempel[] ring table -> emit raw bytes, set copymap bits 0..3 = 0.",
                    "At pos 4, lempel[hash(\"ABC\")] hits pos 0! Emit 16-bit match (len-3=1, offset=4), set bit 4 = 1.",
                    "Next 4 chars \"1234\" miss -> emit 4 literals with copymap bits = 0.",
                    "At pos 12, \"ABCD\" matches pos 0 (offset=12, len=4) -> set copymap bit = 1.",
                    "Notice how compact ZFS metadata stays: 1 copymap byte per 8 tokens, fixed 1024-entry hash!"
                ];
                VisualizerPrimitives.DrawTitleHeader(canvas, "LZJB (Lempel-Ziv Jeff Bonwick)", frame, 6, titles[frame], details[frame]);

                var topPanel = new SKRect(18, 86, 882, 224);
                var botPanel = new SKRect(18, 236, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, topPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, topPanel, "Input Stream \"ABCDABCD1234ABCD\"");
                var chars = input.Select(c => c.ToString()).ToArray();
                var fills = new SKColor[chars.Length];
                for (int i = 0; i < chars.Length; i++)
                {
                    if (frame >= 2 && i >= 4 && i < 8) fills[i] = RenderHelpers.Emerald;
                    else if (frame >= 4 && i >= 12) fills[i] = RenderHelpers.Emerald;
                    else if (frame >= 1 && i < 4) fills[i] = RenderHelpers.Amber;
                    else if (frame >= 3 && i >= 8 && i < 12) fills[i] = RenderHelpers.Amber;
                    else fills[i] = RenderHelpers.NodeDefault;
                }
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(34, 132, 866, 204), chars, fills);

                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "8-Bit Copymap Byte + Output Packet");
                var bits = new[]
                {
                    frame >= 1 ? "0" : "?", frame >= 1 ? "0" : "?", frame >= 1 ? "0" : "?", frame >= 1 ? "0" : "?",
                    frame >= 2 ? "1" : "?", frame >= 3 ? "0" : "?", frame >= 3 ? "0" : "?", frame >= 3 ? "0" : "?"
                };
                var bitFills = bits.Select(b => b == "1" ? RenderHelpers.Emerald : (b == "0" ? RenderHelpers.Amber : RenderHelpers.NodeDefault)).ToArray();
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(44, 280, 440, 348), bits, bitFills,
                    ["i0:A", "i1:B", "i2:C", "i3:D", "i4:M", "i5:1", "i6:2", "i7:3"], null);

                var blocks = new List<(string Bits, string Tag, SKColor Color)>
                {
                    ("map=0x10", "8-item flags", RenderHelpers.Cyan)
                };
                if (frame >= 1) blocks.Add(("A B C D", "4 lit", RenderHelpers.Amber));
                if (frame >= 2) blocks.Add(("(l=4,off=4)", "2B match", RenderHelpers.Emerald));
                if (frame >= 3) blocks.Add(("1 2 3 4", "4 lit", RenderHelpers.Amber));
                if (frame >= 4) blocks.Add(("(l=4,off=12)", "2B match", RenderHelpers.Emerald));
                VisualizerPrimitives.DrawBitBlocks(canvas, new SKRect(460, 260, 870, 430), blocks, blocks.Count - 1);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Copymap Control Byte"),
                    (RenderHelpers.Amber, "0 = Literal Byte"),
                    (RenderHelpers.Emerald, "1 = (len, offset) Match")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 21. LZX
    // =========================================================================
    private static void GenerateLzx(string outputPath)
    {
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f < 6; f++)
        {
            int frame = f;
            steps.Add((f == 5 ? 2600 : 1150, (canvas, reg, bold) =>
            {
                string[] titles =
                [
                    "LZX Block Framing & E8 Call Translation",
                    "3-Slot LRU Repeated Offset Queue (R0, R1, R2)",
                    "First Match \"HEADER\" -> Push Offset into R0",
                    "Next Match Reuses R0 (0 Extra Offset Bits!)",
                    "Aligned-Offset + Canonical Huffman Trees",
                    "LZX Bitstream Emitted (CAB / CHM / WIM)"
                ];
                string[] details =
                [
                    "LZX preprocesses x86 E8 CALL offsets for executables, then splits into 32KB chunk blocks.",
                    "Initialize recent-offset LRU queue: R0=1, R1=1, R2=1 (saves huge bits on structured records!).",
                    "Match \"HEADER\" at offset=12 -> update queue R0=12, R1=1, R2=1.",
                    "Second repeat at offset=12 hits R0! Encoded via MainTree slot instead of 16-bit offset.",
                    "Aligned-offset block adds 3-bit AlignedTree for low offset bits + MainTree + LengthTree.",
                    "Canonical Huffman codes transmitted via compact delta bit-lengths (up to 2MB sliding window)."
                ];
                VisualizerPrimitives.DrawTitleHeader(canvas, "LZX Compression", frame, 6, titles[frame], details[frame]);

                var pipePanel = new SKRect(18, 86, 882, 224);
                var leftPanel = new SKRect(18, 236, 466, 448);
                var rightPanel = new SKRect(480, 236, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, pipePanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, pipePanel, "LZX Encoding Pipeline");
                VisualizerPrimitives.DrawPipelineFlow(canvas, pipePanel,
                [
                    ("1. E8 Filter", "x86 rel->abs", frame == 0, frame > 0),
                    ("2. Match + R0..R2", frame >= 2 ? "R0=12 hit!" : "R0=1 R1=1", frame >= 1 && frame <= 3, frame > 3),
                    ("3. Aligned Tree", "low 3 bits", frame == 4, frame > 4),
                    ("4. Canonical Huff", "Main + Len", frame >= 4, frame == 5)
                ]);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, "LRU Repeated-Offset Queue");
                string[] rVals = frame switch
                {
                    0 or 1 => ["R0=1", "R1=1", "R2=1"],
                    2 => ["R0=12", "R1=1", "R2=1"],
                    _ => ["R0=12*", "R1=1", "R2=1"]
                };
                var rFills = new SKColor[]
                {
                    frame >= 2 ? (frame >= 3 ? RenderHelpers.Emerald : RenderHelpers.Cyan) : RenderHelpers.NodeDefault,
                    RenderHelpers.NodeDefault,
                    RenderHelpers.NodeDefault
                };
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(44, 286, 440, 360), rVals, rFills,
                    ["Most Recent", "2nd Recent", "3rd Recent"],
                    [frame >= 3 ? "R0 Hit!" : "MRU", null, null]);
                VisualizerPrimitives.DrawKeyValueLines(canvas, leftPanel, 392f,
                [
                    ("Window Size", "32 KB .. 2 MB (vs DEFLATE 32 KB)", RenderHelpers.Cyan)
                ]);

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, "Dual Canonical Huffman Trees");
                VisualizerPrimitives.DrawKeyValueLines(canvas, rightPanel, 282f,
                [
                    ("MainTree", "256 literals + (len_hdr, pos_slot) symbols", RenderHelpers.Amber),
                    ("LengthTree", "249 extra match-length symbols (len >= 9)", RenderHelpers.Emerald),
                    ("AlignedTree", frame >= 4 ? "8-entry tree for lower 3 offset bits" : "Used in BlockType=3", VisualizerPrimitives.Violet),
                    ("Block Types", "1: Verbatim  2: Aligned  3: Uncompressed", RenderHelpers.TextMuted)
                ], 30f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Active Stage / Updated R0"),
                    (RenderHelpers.Emerald, "R0 Cache Reuse"),
                    (RenderHelpers.Amber, "Canonical Tree Symbols")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 22. Lzop
    // =========================================================================
    private static void GenerateLzop(string outputPath)
    {
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f < 6; f++)
        {
            int frame = f;
            steps.Add((f == 5 ? 2600 : 1150, (canvas, reg, bold) =>
            {
                string[] titles =
                [
                    "Write Lzop File Header (Magic + Method)",
                    "Read 256 KB Input Block & Compute Adler32",
                    "Compress Block with LZO1X Fast Hash",
                    "Compare Compressed Size vs Raw Block",
                    "Attach Block Header + Checksum Trailer",
                    "Emit End-of-Stream Zero Length Marker"
                ];
                string[] details =
                [
                    "Emit 9-byte magic (0x89 'L''Z''O'...) + version + LZO1X method + header CRC.",
                    "Compute Adler32(s1=1+sum, s2=sum s1) over raw block \"LOG_ENTRY_LOG_ENTRY\" (19B).",
                    "Run LZO1X hash matcher: emit LIT(10) \"LOG_ENTRY_\" + M2 match (dist=10, len=9).",
                    "Compressed size (13B) < Uncompressed size (19B) -> emit compressed payload (else store raw!).",
                    "Block frame: [UncompSize=19 | CompSize=13 | Adler32=0x3D1F0512 | LZO1X Data].",
                    "Write 4-byte 0x00000000 block size to signal clean EOF. Supports fast multi-block streaming."
                ];
                VisualizerPrimitives.DrawTitleHeader(canvas, "Lzop File Format & Framing", frame, 6, titles[frame], details[frame]);

                var pipePanel = new SKRect(18, 86, 882, 224);
                var botPanel = new SKRect(18, 236, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, pipePanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, pipePanel, "Lzop Framing Pipeline");
                VisualizerPrimitives.DrawPipelineFlow(canvas, pipePanel,
                [
                    ("1. File Header", "89 L Z O", frame == 0, frame > 0),
                    ("2. Adler32", "0x3D1F0512", frame == 1, frame > 1),
                    ("3. LZO1X", "19B -> 13B", frame == 2 || frame == 3, frame > 3),
                    ("4. Block Frame", "Hdr+Payload", frame == 4, frame > 4),
                    ("5. EOF Marker", "0x00000000", frame == 5, false)
                ]);

                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "Serialized .lzo Byte Stream Layout");
                var blocks = new List<(string Bits, string Tag, SKColor Color)>
                {
                    ("89 4C 5A 4F", "Magic", RenderHelpers.Cyan),
                    ("M=LZO1X", "Hdr+CRC", RenderHelpers.Cyan)
                };
                if (frame >= 1) blocks.Add(("U=19", "UncompLen", RenderHelpers.Amber));
                if (frame >= 3) blocks.Add(("C=13", "CompLen", RenderHelpers.Amber));
                if (frame >= 1) blocks.Add(("3D1F0512", "Adler32", VisualizerPrimitives.Violet));
                if (frame >= 2) blocks.Add(("LIT(10)+M2(10,9)", "LZO1X Payload", RenderHelpers.Emerald));
                if (frame >= 5) blocks.Add(("00000000", "EOF", RenderHelpers.Emerald));
                VisualizerPrimitives.DrawBitBlocks(canvas, botPanel, blocks, blocks.Count - 1);

                VisualizerPrimitives.DrawKeyValueLines(canvas, botPanel, 396f,
                [
                    ("Fallback Rule", "If CompSize >= UncompSize, lzop writes raw block (CompSize=UncompSize) to guarantee <= 0 expansion.", RenderHelpers.TextMuted)
                ]);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Lzop Header"),
                    (RenderHelpers.Amber, "Block Lengths"),
                    (VisualizerPrimitives.Violet, "Adler32 Checksum"),
                    (RenderHelpers.Emerald, "LZO1X Payload / EOF")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 23. DEFLATE
    // =========================================================================
    private static void GenerateDeflate(string outputPath)
    {
        const string input = "ABRACADABRAABRACADABRA"; // 22 bytes -> 11 literals + match(dist=11, len=11)
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f < 6; f++)
        {
            int frame = f;
            steps.Add((f == 5 ? 2600 : 1150, (canvas, reg, bold) =>
            {
                string[] titles =
                [
                    "DEFLATE Input (22 Bytes) & 32KB Sliding Window",
                    "Stage 1 (LZ77): Emit First 11 Literals \"ABRACADABRA\"",
                    "Stage 1 (LZ77): Match <len=11, dist=11> at pos 11!",
                    "Stage 2: Build Literal/Length & Distance Huffman Trees",
                    "Encode Block Header (BFINAL=1, BTYPE=10 Dynamic)",
                    "Final DEFLATE Bitstream (176 bits -> 62 bits)"
                ];
                string[] details =
                [
                    "RFC 1951 DEFLATE combines LZ77 backreferences (up to 32KB window) with Huffman coding.",
                    "Positions 0..10 have no >=3B match -> emit literals A,B,R,A,C,A,D,A,B,R,A.",
                    "At pos 11, \"ABRACADABRA\" matches pos 0 -> single token <len=11 (sym 265), dist=11 (code 6)>!",
                    "Count token frequencies: A:5, B:2, R:2, C:1, D:1, Len265:1, EOB256:1 -> optimal prefix codes.",
                    "Emit 3-bit block header (BFINAL=1, BTYPE=10) + RLE-packed Huffman tree bit-lengths.",
                    "Literals + <265, dist=6> + EOB(256) packed into 62 payload bits (vs 176 raw bits!)."
                ];
                VisualizerPrimitives.DrawTitleHeader(canvas, "DEFLATE (RFC 1951)", frame, 6, titles[frame], details[frame]);

                var topPanel = new SKRect(18, 86, 882, 224);
                var leftPanel = new SKRect(18, 236, 466, 448);
                var rightPanel = new SKRect(480, 236, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, topPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, topPanel, "DEFLATE Two-Stage Pipeline");
                VisualizerPrimitives.DrawPipelineFlow(canvas, topPanel,
                [
                    ("1. Raw Bytes", "22B (176b)", frame == 0, frame > 0),
                    ("2. LZ77 Window", frame >= 2 ? "11L + <11,11>" : "scanning", frame == 1 || frame == 2, frame > 2),
                    ("3. Huff Trees", "Lit/Len + Dist", frame == 3, frame > 3),
                    ("4. Block Hdr", "BFINAL=1 BT=10", frame == 4, frame > 4),
                    ("5. Bitstream", "62 payload b", frame == 5, false)
                ]);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, "LZ77 Tokens & Huffman Lengths");
                VisualizerPrimitives.DrawKeyValueLines(canvas, leftPanel, 282f,
                [
                    ("A (freq=5)", frame >= 3 ? "code 0   (1 bit)" : "literal", RenderHelpers.Emerald),
                    ("B, R (freq=2)", frame >= 3 ? "100, 101 (3 bits)" : "literals", RenderHelpers.Cyan),
                    ("C, D (freq=1)", frame >= 3 ? "1100, 1101 (4 bits)" : "literals", RenderHelpers.Amber),
                    ("Len 265 (l=11)", frame >= 2 ? "1110 + 1 extra bit" : "pending", VisualizerPrimitives.Violet),
                    ("Dist 6 (d=11)", frame >= 2 ? "code 6 + 2 extra bits" : "pending", VisualizerPrimitives.Violet)
                ], 28f);

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, "Encoded DEFLATE Block");
                var blocks = new List<(string Bits, string Tag, SKColor Color)>();
                if (frame >= 4) blocks.Add(("1 10", "BFINAL|BT", RenderHelpers.Amber));
                if (frame >= 4) blocks.Add(("HLIT/HDIST", "TreeHdr", VisualizerPrimitives.Violet));
                if (frame >= 1) blocks.Add(("A B R A C A D A B R A", "11 Lits", RenderHelpers.Cyan));
                if (frame >= 2) blocks.Add(("<len=11,d=11>", "Match", RenderHelpers.Emerald));
                if (frame >= 5) blocks.Add(("EOB(256)", "Stop", RenderHelpers.Rose));
                if (blocks.Count == 0) blocks.Add(("22 raw bytes", "waiting", RenderHelpers.NodeDefault));
                VisualizerPrimitives.DrawBitBlocks(canvas, rightPanel, blocks, blocks.Count - 1);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Literals (0..255)"),
                    (RenderHelpers.Emerald, "Backref Match (257..285)"),
                    (RenderHelpers.Amber, "Block Header"),
                    (VisualizerPrimitives.Violet, "Huffman Tree / Extra Bits")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 24. Gzip
    // =========================================================================
    private static void GenerateGzip(string outputPath)
    {
        const string input = "HELLO_HELLO!";
        // Real CRC-32 (IEEE 802.3 polynomial 0xEDB88320) computed on "HELLO_HELLO!"
        var crcSteps = new List<(int Count, uint Crc)>();
        uint crc = 0xFFFFFFFFu;
        for (int i = 0; i < input.Length; i++)
        {
            crc ^= (byte)input[i];
            for (int b = 0; b < 8; b++)
                crc = (crc & 1) != 0 ? (crc >> 1) ^ 0xEDB88320u : crc >> 1;
            crcSteps.Add((i + 1, crc ^ 0xFFFFFFFFu));
        }

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f < 6; f++)
        {
            int frame = f;
            uint curCrc = frame switch
            {
                0 => 0x00000000u,
                1 => crcSteps[4].Crc,
                2 => crcSteps[8].Crc,
                _ => crcSteps[^1].Crc
            };
            steps.Add((f == 5 ? 2600 : 1150, (canvas, reg, bold) =>
            {
                string[] titles =
                [
                    "Write 10-Byte RFC 1952 Gzip Header",
                    "Stream Input Through DEFLATE + CRC32 (Bytes 0..5)",
                    "DEFLATE Match \"HELLO\" + Update CRC32 (Bytes 6..11)",
                    "Finalize IEEE CRC32 Checksum",
                    "Append 4-Byte ISIZE (Original Length mod 2^32)",
                    "Complete .gz Stream Ready for Streaming Decode"
                ];
                string[] details =
                [
                    "RFC 1952 header: ID1=0x1F, ID2=0x8B, CM=0x08 (DEFLATE), FLG=0, MTIME, XFL, OS=0x03 (Unix).",
                    "First 6 bytes \"HELLO_\" feed into both DEFLATE LZ77 and running CRC32 (poly 0xEDB88320).",
                    "Second \"HELLO\" matches at dist=6, len=5! Trailing '!' emitted as literal.",
                    $"Final CRC32(\"HELLO_HELLO!\") = 0x{crcSteps[^1].Crc:X8} detects any bit corruption.",
                    $"ISIZE = {input.Length} (0x{input.Length:X8} little-endian) verifies uncompressed byte count.",
                    "Complete .gz file: [10B Header | DEFLATE Bitstream | 4B CRC32 | 4B ISIZE]."
                ];
                VisualizerPrimitives.DrawTitleHeader(canvas, "Gzip (RFC 1952)", frame, 6, titles[frame], details[frame]);

                var pipePanel = new SKRect(18, 86, 882, 224);
                var botPanel = new SKRect(18, 236, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, pipePanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, pipePanel, "Gzip Format Pipeline");
                VisualizerPrimitives.DrawPipelineFlow(canvas, pipePanel,
                [
                    ("1. RFC1952 Hdr", "1F 8B 08 ...", frame == 0, frame > 0),
                    ("2. DEFLATE", "LZ77 + Huff", frame == 1 || frame == 2, frame > 2),
                    ("3. CRC32", $"0x{curCrc:X8}", frame >= 1 && frame <= 3, frame > 3),
                    ("4. ISIZE", $"len = {input.Length}", frame == 4, frame > 4),
                    ("5. .gz Output", "Valid stream", frame == 5, false)
                ]);

                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "Gzip File Byte Layout (Little-Endian Trailer)");
                var blocks = new List<(string Bits, string Tag, SKColor Color)>
                {
                    ("1F 8B", "ID1 ID2", RenderHelpers.Cyan),
                    ("08 00", "CM=DEFLATE", RenderHelpers.Cyan),
                    ("MTIME+XFL+03", "6B Meta", RenderHelpers.NodeDefault)
                };
                if (frame >= 1) blocks.Add(("HELLO_ <5,6> !", "DEFLATE Stream", RenderHelpers.Emerald));
                if (frame >= 3) blocks.Add(($"0x{crcSteps[^1].Crc:X8}", "4B CRC32", RenderHelpers.Amber));
                if (frame >= 4) blocks.Add(($"0x{input.Length:X8}", "4B ISIZE", VisualizerPrimitives.Violet));
                VisualizerPrimitives.DrawBitBlocks(canvas, botPanel, blocks, blocks.Count - 1);

                VisualizerPrimitives.DrawKeyValueLines(canvas, botPanel, 392f,
                [
                    ("Gzip vs Zlib", "Gzip adds 10B header + CRC32 (file metadata); Zlib uses 2B header + Adler32 (faster).", RenderHelpers.TextMuted)
                ]);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "10B Header"),
                    (RenderHelpers.Emerald, "DEFLATE Payload"),
                    (RenderHelpers.Amber, "CRC32 Trailer"),
                    (VisualizerPrimitives.Violet, "ISIZE Trailer")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 25. Bzip2
    // =========================================================================
    private static void GenerateBzip2(string outputPath)
    {
        // Real 5-stage Bzip2 simulation on "AAAABANANA"
        const string input = "AAAABANANA";
        // Stage 1: RLE1 (runs >= 4 emit char*4 + repeat count byte) -> here "AAAA" -> "AAAA\0"
        string rle1 = "AAAA[0]BANANA";
        // Stage 2: BWT on "BANANA$" (core example) -> "ANNB$AA"
        const string bwtInput = "BANANA$";
        var rots = Enumerable.Range(0, bwtInput.Length).Select(i => bwtInput[i..] + bwtInput[..i]).OrderBy(s => s, StringComparer.Ordinal).ToArray();
        string bwtOut = new(rots.Select(r => r[^1]).ToArray()); // ANNB$AA
        // Stage 3: MTF on bwtOut with list ['$','A','B','N']
        var mtfList = new List<char> { '$', 'A', 'B', 'N' };
        var mtfOut = new List<int>();
        foreach (char c in bwtOut)
        {
            int idx = mtfList.IndexOf(c);
            mtfOut.Add(idx);
            mtfList.RemoveAt(idx);
            mtfList.Insert(0, c);
        }
        // mtfOut = [1, 3, 0, 3, 3, 3, 0] -> lots of zeros!

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f < 6; f++)
        {
            int frame = f;
            steps.Add((f == 5 ? 2600 : 1200, (canvas, reg, bold) =>
            {
                string[] titles =
                [
                    "Stage 1: Initial Run-Length Encoding (RLE1)",
                    "Stage 2: Burrows-Wheeler Transform (BWT)",
                    "Stage 3: Move-to-Front (MTF) Transform",
                    "Stage 4: Zero Run-Length (RUNA / RUNB)",
                    "Stage 5: Multi-Table Canonical Huffman Coding",
                    "Complete Bzip2 Block Pipeline (BZh9 + CRC32)"
                ];
                string[] details =
                [
                    $"RLE1 caps runs of >=4 identical bytes ({input} -> {rle1}) to protect BWT sort speed.",
                    $"BWT sorts cyclic rotations of \"{bwtInput}\" -> last column L = \"{bwtOut}\" (groups N's & A's!).",
                    $"MTF maps \"{bwtOut}\" -> [{string.Join(", ", mtfOut)}] turning local repeats into zeros!",
                    "Zero runs (0, 0, ...) are bijective base-2 encoded using RUNA (0) & RUNB (1) symbols.",
                    "50-symbol groups select best of 2..6 Huffman tables via selector MTF codes.",
                    "High ratio (beats DEFLATE on text) at cost of O(n log n) block sort per 900KB block."
                ];
                VisualizerPrimitives.DrawTitleHeader(canvas, "Bzip2 Compression Pipeline", frame, 6, titles[frame], details[frame]);

                var pipePanel = new SKRect(18, 86, 882, 224);
                var botPanel = new SKRect(18, 236, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, pipePanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, pipePanel, "5-Stage Bzip2 Transform & Entropy Chain");
                VisualizerPrimitives.DrawPipelineFlow(canvas, pipePanel,
                [
                    ("1. RLE1", "4B run cap", frame == 0, frame > 0),
                    ("2. BWT", $"\"{bwtOut}\"", frame == 1, frame > 1),
                    ("3. MTF", $"[{string.Join(",", mtfOut)}]", frame == 2, frame > 2),
                    ("4. Zero-RL", "RUNA / RUNB", frame == 3, frame > 3),
                    ("5. Multi-Huff", "2..6 tables", frame >= 4, frame == 5)
                ]);

                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "Live Data Representation at Current Stage");
                string[] cellData = frame switch
                {
                    0 => input.Select(c => c.ToString()).ToArray(),
                    1 => bwtOut.Select(c => c.ToString()).ToArray(),
                    2 => mtfOut.Select(x => x.ToString()).ToArray(),
                    3 => ["1", "3", "RUNA", "3", "3", "3", "RUNA"],
                    _ => ["01", "10", "00", "10", "10", "10", "00"]
                };
                var cFills = cellData.Select(s =>
                    s is "0" or "RUNA" or "00" ? RenderHelpers.Emerald :
                    s is "N" or "A" ? RenderHelpers.Cyan : RenderHelpers.Amber).ToArray();
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(44, 290, 856, 368), cellData, cFills);

                VisualizerPrimitives.DrawKeyValueLines(canvas, botPanel, 404f,
                [
                    ("Stage Note", frame >= 2 ? "Notice how BWT + MTF converts symbol clusters into 0s for RUNA/RUNB + Huffman!" : "Transforming symbols into compressible runs...", RenderHelpers.Cyan)
                ]);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Clustered Symbols"),
                    (RenderHelpers.Amber, "Non-Zero MTF / Token"),
                    (RenderHelpers.Emerald, "Zeros / RUNA Compressed")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 26. Brotli
    // =========================================================================
    private static void GenerateBrotli(string outputPath)
    {
        const string input = "function test() { return test; }";
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f < 6; f++)
        {
            int frame = f;
            steps.Add((f == 5 ? 2600 : 1150, (canvas, reg, bold) =>
            {
                string[] titles =
                [
                    "Brotli Input & 120KB Built-in Static Dictionary",
                    "Static Dictionary Match: \"function \" (ID 247)",
                    "Static Dictionary + Transform: \"return \" (ID 184)",
                    "Backward LZ77 Match: \"test\" (dist=20, len=4)",
                    "2nd-Order Context-Modeled Prefix Trees",
                    "Emit Meta-Block Bitstream (Web/HTTP Standard)"
                ];
                string[] details =
                [
                    "Input: \"function test() { return test; }\". Brotli embeds 13,504 English/HTML/JS words + 121 transforms!",
                    "Prefix \"function \" hits static dictionary word + Identity transform -> single compact command!",
                    "Substring \"return \" hits static dictionary even on the very first KB of a web page!",
                    "Second \"test\" matches sliding window at dist=20, len=4 (Insert-and-Copy length fused!).",
                    "Literals select among multiple Huffman trees using context = hash(prev 2 bytes, UTF-8 mode).",
                    "20-26% smaller than Gzip on HTML/CSS/JS while decoding at comparable memory speed."
                ];
                VisualizerPrimitives.DrawTitleHeader(canvas, "Brotli Compression (RFC 7932)", frame, 6, titles[frame], details[frame]);

                var pipePanel = new SKRect(18, 86, 882, 224);
                var leftPanel = new SKRect(18, 236, 468, 448);
                var rightPanel = new SKRect(482, 236, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, pipePanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, pipePanel, "Brotli Compression Architecture");
                VisualizerPrimitives.DrawPipelineFlow(canvas, pipePanel,
                [
                    ("1. Static Dict", "120KB + 121 xforms", frame == 0 || frame == 1 || frame == 2, frame > 2),
                    ("2. Window LZ77", "dist=20 len=4", frame == 3, frame > 3),
                    ("3. Context Map", "2-byte UTF-8 ctx", frame == 4, frame > 4),
                    ("4. Prefix Trees", "Lit/IAC/Dist", frame >= 4, frame == 5)
                ]);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, "Matched Segments in JS Input");
                VisualizerPrimitives.DrawKeyValueLines(canvas, leftPanel, 282f,
                [
                    ("\"function \"", frame >= 1 ? "StaticDict[247] + Transform(0)" : "scanning...", RenderHelpers.Emerald),
                    ("\"test() { \"", frame >= 2 ? "Context-coded literals" : "pending", RenderHelpers.Cyan),
                    ("\"return \"", frame >= 2 ? "StaticDict[184] + Space" : "pending", RenderHelpers.Emerald),
                    ("\"test\"", frame >= 3 ? "LZ77 Copy (len=4, dist=20)" : "pending", RenderHelpers.Amber),
                    ("\"; }\"", frame >= 4 ? "Literals + Meta-block end" : "pending", RenderHelpers.Cyan)
                ], 28f);

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, "Three Canonical Prefix Trees");
                VisualizerPrimitives.DrawKeyValueLines(canvas, rightPanel, 282f,
                [
                    ("Literal Tree", "Selected via ContextMap(prev2Bytes)", RenderHelpers.Cyan),
                    ("Insert&Copy", "Jointly encodes (litLen, copyLen) pair", RenderHelpers.Amber),
                    ("Distance Tree", "Supports 4-slot ring buffer + NDIRECT", RenderHelpers.Emerald),
                    ("Net Gain", frame == 5 ? "32B -> ~14B (cold 1st packet!)" : "Encoding meta-block...", VisualizerPrimitives.Violet)
                ], 30f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Emerald, "Static Dictionary Hit"),
                    (RenderHelpers.Amber, "LZ77 Copy / IAC Tree"),
                    (RenderHelpers.Cyan, "Context-Modeled Literals")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 27. Zstandard
    // =========================================================================
    private static void GenerateZstandard(string outputPath)
    {
        // Real tANS / FSE state table example (8-state table for A:5, B:2, C:1)
        // Spread: A at 0,2,4,5,7; B at 1,6; C at 3 -> states 8..15
        string[] spread = ["A", "B", "A", "C", "A", "A", "B", "A"];
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f < 6; f++)
        {
            int frame = f;
            steps.Add((f == 5 ? 2600 : 1150, (canvas, reg, bold) =>
            {
                string[] titles =
                [
                    "Zstandard (Zstd): LZ77 + Finite State Entropy (tANS)",
                    "Stage 1: Parse LZ77 Sequences (LitLen, MatchLen, Offset)",
                    "Stage 2: Build Normalized FSE Spread Table (Size 8)",
                    "FSE Encode 'A' (freq 5/8) -> Fractional Bits (~0.68b)!",
                    "FSE Encode 'B' & 'C' via State Transition + Bit Shift",
                    "Assemble Zstd Frame (Magic 0xFD2FB528 + xxHash64)"
                ];
                string[] details =
                [
                    "Zstd replaces Huffman with tANS (table-based Asymmetric Numeral Systems) for near-arithmetic density at table-lookup speed!",
                    "Input \"ZSTD_FAST_ZSTD_FAST\" -> Literals \"ZSTD_FAST_\" + Sequence (LL=10, ML=9, Off=10).",
                    "Normalized counts A=5, B=2, C=1 spread across 8 table states [A, B, A, C, A, A, B, A].",
                    "State transitions output 0 or 1 bits depending on state threshold - breaking Huffman's 1-bit integer floor!",
                    "Encode sequence streams (LL, ML, Off) with three interleaved FSE state machines.",
                    "Frame: [Magic | FrameHeader | Literals (Huff/Raw) | FSE Sequences | optional 32b xxHash]."
                ];
                VisualizerPrimitives.DrawTitleHeader(canvas, "Zstandard (Zstd & FSE/tANS)", frame, 6, titles[frame], details[frame]);

                var pipePanel = new SKRect(18, 86, 882, 224);
                var leftPanel = new SKRect(18, 236, 486, 448);
                var rightPanel = new SKRect(500, 236, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, pipePanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, pipePanel, "Zstandard Frame & Entropy Pipeline");
                VisualizerPrimitives.DrawPipelineFlow(canvas, pipePanel,
                [
                    ("1. LZ77 Seq", "LL=10 ML=9 O=10", frame <= 1, frame > 1),
                    ("2. FSE Table", "8-state spread", frame == 2, frame > 2),
                    ("3. tANS State", frame >= 3 ? "state'=base+(s>>k)" : "ready", frame == 3 || frame == 4, frame > 4),
                    ("4. Zstd Frame", "FD2FB528 + Hash", frame == 5, false)
                ]);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, "8-State FSE (tANS) Spread Table");
                var fills = spread.Select((s, idx) =>
                    frame == 3 && s == "A" && idx == 4 ? RenderHelpers.Emerald :
                    frame == 4 && s == "B" && idx == 1 ? RenderHelpers.Amber :
                    s == "A" ? RenderHelpers.Cyan :
                    s == "B" ? VisualizerPrimitives.Violet : RenderHelpers.Rose).ToArray();
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(34, 286, 470, 360), spread, fills,
                    Enumerable.Range(8, 8).Select(s => $"s={s}").ToArray(),
                    spread.Select(s => s == "A" ? "5/8" : s == "B" ? "2/8" : "1/8").ToArray());

                VisualizerPrimitives.DrawKeyValueLines(canvas, leftPanel, 392f,
                [
                    ("Why FSE > Huff?", "Huffman forces >= 1 bit/sym (max 5/8 -> 1b); FSE encodes A in ~0.68 bits!", RenderHelpers.Emerald)
                ]);

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, "State Transitions & Frame Layout");
                VisualizerPrimitives.DrawKeyValueLines(canvas, rightPanel, 282f,
                [
                    ("Repeat Offsets", "3 recent offsets (rep1, rep2, rep3)", RenderHelpers.Cyan),
                    ("FSE Streams", "LL_table, ML_table, OF_table", RenderHelpers.Amber),
                    ("Decode Speed", "Single table lookup + bit shift per symbol", RenderHelpers.Emerald),
                    ("Frame Magic", "0xFD2FB528 + 32-bit xxHash64 checksum", VisualizerPrimitives.Violet)
                ], 30f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "State A (5/8)"),
                    (VisualizerPrimitives.Violet, "State B (2/8)"),
                    (RenderHelpers.Rose, "State C (1/8)"),
                    (RenderHelpers.Emerald, "Active Transition")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 28. PAQ
    // =========================================================================
    private static void GeneratePaq(string outputPath)
    {
        // Real neural logistic context mixer updating weights on bit target
        double[] w = [0.60, 0.80, 0.40];
        double[] pModels = [0.75, 0.88, 0.60];
        int[] bits = [1, 1, 0, 1, 1, 1];
        static double Stretch(double p) => Math.Log(p / (1.0 - p));
        static double Squash(double x) => 1.0 / (1.0 + Math.Exp(-x));

        var snapshots = new List<(string Title, string Detail, double[] Weights, double[] Probs, double MixedP, int? Bit)>();
        for (int f = 0; f < 6; f++)
        {
            double[] x = pModels.Select(Stretch).ToArray();
            double z = w[0] * x[0] + w[1] * x[1] + w[2] * x[2];
            double pMix = Squash(z);
            int targetBit = bits[f];
            snapshots.Add((
                f == 0 ? "Query Bit Predictors (Order-1, Order-2, Match)"
                : f == 5 ? "Converged Weights Feed Arithmetic Coder"
                : $"Bit #{f} = {targetBit} -> Gradient Weight Update",
                f == 0 ? "PAQ predicts 1 bit at a time: stretch(p_k) = ln(p/(1-p)) -> weighted sum -> squash(z)."
                : $"Mixed p(1) = {pMix:0.000}. Observe bit={targetBit}: err = {targetBit - pMix:+0.00;-0.00} updates w_k += eta*err*x_k.",
                (double[])w.Clone(), (double[])pModels.Clone(), pMix, targetBit));

            double err = targetBit - pMix;
            for (int k = 0; k < 3; k++)
            {
                w[k] = Math.Clamp(w[k] + 0.25 * err * x[k], 0.10, 2.00);
                pModels[k] = Math.Clamp(pModels[k] + (targetBit == 1 ? 0.03 : -0.08), 0.15, 0.95);
            }
        }

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f < snapshots.Count; f++)
        {
            int frame = f;
            var s = snapshots[frame];
            steps.Add((f == snapshots.Count - 1 ? 2600 : 1150, (canvas, reg, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "PAQ Context-Mixing Compression", frame, snapshots.Count, s.Title, s.Detail);

                var pipePanel = new SKRect(18, 86, 882, 224);
                var leftPanel = new SKRect(18, 236, 480, 448);
                var rightPanel = new SKRect(494, 236, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, pipePanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, pipePanel, "PAQ Neural Bit-Prediction Pipeline");
                VisualizerPrimitives.DrawPipelineFlow(canvas, pipePanel,
                [
                    ("1. Context Models", $"p={s.Probs[0]:0.00},{s.Probs[1]:0.00},{s.Probs[2]:0.00}", frame == 0, frame > 0),
                    ("2. Logit Stretch", "x=ln(p/(1-p))", frame == 1, frame > 1),
                    ("3. Neural Mixer", $"p_mix={s.MixedP:0.000}", frame == 2 || frame == 3, frame > 3),
                    ("4. Arith + Learn", $"bit={s.Bit} -> dw", frame >= 4, frame == 5)
                ]);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, "Model Weights w_k (x100) & Predictions");
                int[] vals =
                [
                    (int)Math.Round(s.Weights[0] * 100),
                    (int)Math.Round(s.Weights[1] * 100),
                    (int)Math.Round(s.Weights[2] * 100),
                    (int)Math.Round(s.MixedP * 100)
                ];
                VisualizerPrimitives.DrawBarArray(canvas, leftPanel, vals, 180,
                    [BarCellState.Pivot, BarCellState.Sorted, BarCellState.Active, BarCellState.Compare],
                    [$"w0:{s.Weights[0]:0.00}", $"w1:{s.Weights[1]:0.00}", $"w2:{s.Weights[2]:0.00}", $"p:{s.MixedP:0.00}"]);

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, "Logistic Mixing Math");
                VisualizerPrimitives.DrawKeyValueLines(canvas, rightPanel, 282f,
                [
                    ("Order-1 Model", $"p1 = {s.Probs[0]:0.00}  (weight {s.Weights[0]:0.00})", RenderHelpers.Cyan),
                    ("Order-2 Model", $"p2 = {s.Probs[1]:0.00}  (weight {s.Weights[1]:0.00})", RenderHelpers.Emerald),
                    ("Match Model", $"p3 = {s.Probs[2]:0.00}  (weight {s.Weights[2]:0.00})", RenderHelpers.Amber),
                    ("Squashed Prob", $"p(bit=1) = {s.MixedP:0.000}", VisualizerPrimitives.Violet),
                    ("Online Update", "w_k += eta * (bit - p_mix) * stretch(p_k)", RenderHelpers.TextMuted)
                ], 28f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Order-1 Weight"),
                    (RenderHelpers.Emerald, "Order-2 Weight"),
                    (RenderHelpers.Amber, "Match Model"),
                    (VisualizerPrimitives.Violet, "Mixed Bit Probability")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 29. Prediction by partial matching (PPM)
    // =========================================================================
    private static void GeneratePpm(string outputPath)
    {
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f < 6; f++)
        {
            int frame = f;
            steps.Add((f == 5 ? 2600 : 1200, (canvas, reg, bold) =>
            {
                string[] titles =
                [
                    "Build Order-2 Context Trie on \"ABRACADABRA\"",
                    "Query Next Char after \"AB\" -> Try Order-2",
                    "Order-2 Hit! \"AB\" -> 'R' (prob 1/2)",
                    "Query Next Char after \"RA\" -> Try Order-2",
                    "Order-2 Miss -> Emit ESC, Fallback to Order-1 ('A')",
                    "Order-1 Hit + Exclusion Principle Updates Trie"
                ];
                string[] details =
                [
                    "PPM predicts each character from the longest matching recent context (Order-2 -> Order-1 -> Order-0).",
                    "Context = \"AB\": inspect Order-2 node 'A'->'B' in trie.",
                    "\"AB\" saw 'R' previously! Encode 'R' directly in Order-2 with zero escape overhead.",
                    "Now context = \"RA\", next unseen symbol = 'C'. Check Order-2 node 'R'->'A'.",
                    "\"RA\" has no 'C' child -> emit Escape(ESC) to drop from Order-2 to Order-1 context \"A\".",
                    "Order-1 \"A\" excludes already-seen {'B','R'} and encodes 'C' with boosted probability!"
                ];
                VisualizerPrimitives.DrawTitleHeader(canvas, "Prediction by Partial Matching (PPM)", frame, 6, titles[frame], details[frame]);

                var treePanel = new SKRect(18, 86, 566, 448);
                var infoPanel = new SKRect(580, 86, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, treePanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, infoPanel, 12);
                VisualizerPrimitives.DrawPanelTitle(canvas, treePanel, "Context Trie (Order 0 -> 1 -> 2)");

                var nodes = new List<TreeNodeVis>
                {
                    new(292, 134, "Root", "Ord-0", frame == 0 ? NodeVisState.Active : NodeVisState.Visited),
                    new(150, 224, "A", "cnt=5", frame == 1 || frame == 5 ? NodeVisState.Active : NodeVisState.Visited, 0, "A"),
                    new(420, 224, "R", "cnt=2", frame == 3 ? NodeVisState.Queued : NodeVisState.Visited, 0, "R"),
                    new(86, 314, "B", "Ord-2", frame == 1 || frame == 2 ? NodeVisState.Active : NodeVisState.Visited, 1, "B"),
                    new(214, 314, "C", "cnt=1", frame == 5 ? NodeVisState.Path : NodeVisState.Default, 1, "C"),
                    new(420, 314, "A", "Ord-2", frame == 3 || frame == 4 ? NodeVisState.Rejected : NodeVisState.Visited, 2, "A"),
                    new(86, 396, "R", "HIT!", frame == 2 ? NodeVisState.Path : NodeVisState.Visited, 3, "R"),
                    new(420, 396, "ESC", "miss C", frame == 4 ? NodeVisState.Rejected : NodeVisState.Default, 5, "esc")
                };
                VisualizerPrimitives.DrawTree(canvas, treePanel, nodes, 20f);

                VisualizerPrimitives.DrawPanelTitle(canvas, infoPanel, "Escape & Exclusion State");
                VisualizerPrimitives.DrawKeyValueLines(canvas, infoPanel, 136f,
                [
                    ("Window", "\"ABRACADABRA\"", RenderHelpers.TextPrimary),
                    ("Active Ctx", frame <= 2 ? "\"AB\" (target 'R')" : "\"RA\" (target 'C')", RenderHelpers.Cyan),
                    ("Order-2", frame == 2 ? "HIT 'R' (no ESC)" : frame >= 4 ? "MISS -> emit ESC" : "checking...", frame == 2 ? RenderHelpers.Emerald : RenderHelpers.Rose),
                    ("Order-1", frame >= 5 ? "Context \"A\" -> HIT 'C'!" : "standby", frame >= 5 ? RenderHelpers.Emerald : RenderHelpers.TextMuted),
                    ("Exclusion", frame >= 5 ? "Exclude {B,R} from Ord-1" : "Reduces denominator", RenderHelpers.Amber),
                    ("Coder", "Feeds p(sym) to Arithmetic", VisualizerPrimitives.Violet)
                ], 34f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Active Context"),
                    (RenderHelpers.Emerald, "Context Hit"),
                    (RenderHelpers.Rose, "Miss -> Emit ESC"),
                    (RenderHelpers.Amber, "Exclusion Boost")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 30. Context tree weighting (CTW)
    // =========================================================================
    private static void GenerateContextTreeWeighting(string outputPath)
    {
        // Real depth-1/2 KT estimator + CTW weighted probability updates on bit sequence
        // P_e(a, b) updated incrementally: P_e(next=1) = (b + 0.5)/(a + b + 1)
        int[] bits = [0, 1, 0, 1, 1, 0];
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        int a0 = 0, b0 = 0, a1 = 0, b1 = 0; // context 0 and context 1 counts
        double pe0 = 1.0, pe1 = 1.0, peRoot = 1.0, pwRoot = 1.0;
        int prevBit = 0;

        for (int f = 0; f < 6; f++)
        {
            int frame = f;
            int curBit = bits[f];
            int ctx = prevBit;

            double nextProb1 = ctx == 0
                ? (b0 + 0.5) / (a0 + b0 + 1.0)
                : (b1 + 0.5) / (a1 + b1 + 1.0);

            if (curBit == 0)
            {
                if (ctx == 0) { pe0 *= (a0 + 0.5) / (a0 + b0 + 1.0); a0++; }
                else { pe1 *= (a1 + 0.5) / (a1 + b1 + 1.0); a1++; }
            }
            else
            {
                if (ctx == 0) { pe0 *= (b0 + 0.5) / (a0 + b0 + 1.0); b0++; }
                else { pe1 *= (b1 + 0.5) / (a1 + b1 + 1.0); b1++; }
            }
            int totA = a0 + a1, totB = b0 + b1;
            peRoot *= (curBit == 0 ? (totA - 1 + 0.5) : (totB - 1 + 0.5)) / (totA + totB);
            pwRoot = 0.5 * peRoot + 0.5 * (pe0 * pe1);

            int sa0 = a0, sb0 = b0, sa1 = a1, sb1 = b1;
            double spe0 = pe0, spe1 = pe1, speR = peRoot, spwR = pwRoot;

            steps.Add((f == 5 ? 2600 : 1150, (canvas, reg, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Context Tree Weighting (CTW)", frame, 6,
                    $"Bit {frame}: x={curBit} under ctx={ctx} -> Update KT & P_w",
                    $"KT leaf predicts P(1|ctx={ctx})={nextProb1:0.00}. Mix P_w(root) = 0.5*P_e(root) + 0.5*P_w(0)*P_w(1) = {spwR:0.0000}.");

                var treePanel = new SKRect(18, 86, 560, 448);
                var infoPanel = new SKRect(574, 86, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, treePanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, infoPanel, 12);
                VisualizerPrimitives.DrawPanelTitle(canvas, treePanel, "Binary Context Tree (KT + Weighted Mix)");

                var nodes = new List<TreeNodeVis>
                {
                    new(288, 150, "Root", $"Pw={spwR:0.000}", NodeVisState.Path),
                    new(160, 290, "Ctx 0", $"({sa0},{sb0}) Pe={spe0:0.00}", ctx == 0 ? NodeVisState.Active : NodeVisState.Visited, 0, "prev=0"),
                    new(416, 290, "Ctx 1", $"({sa1},{sb1}) Pe={spe1:0.00}", ctx == 1 ? NodeVisState.Active : NodeVisState.Visited, 0, "prev=1")
                };
                VisualizerPrimitives.DrawTree(canvas, treePanel, nodes, 26f);

                VisualizerPrimitives.DrawPanelTitle(canvas, infoPanel, "KT Estimator & Block Weighting");
                VisualizerPrimitives.DrawKeyValueLines(canvas, infoPanel, 136f,
                [
                    ("Bit Stream", string.Join(" ", bits.Take(frame + 1)), RenderHelpers.Cyan),
                    ("Leaf Ctx 0", $"a={sa0}, b={sb0} -> Pe={spe0:0.000}", ctx == 0 ? RenderHelpers.Amber : RenderHelpers.TextMuted),
                    ("Leaf Ctx 1", $"a={sa1}, b={sb1} -> Pe={spe1:0.000}", ctx == 1 ? RenderHelpers.Amber : RenderHelpers.TextMuted),
                    ("Root P_e", $"{speR:0.0000} (memoryless)", RenderHelpers.TextPrimary),
                    ("Root P_w", $"{spwR:0.0000} (Bayes mix)", RenderHelpers.Emerald),
                    ("Guarantee", "Minimax optimal redundancy!", VisualizerPrimitives.Violet)
                ], 34f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Active Context Path"),
                    (RenderHelpers.Emerald, "Weighted Mixture P_w"),
                    (RenderHelpers.Amber, "Updated KT Counts (a,b)")
                ]);
            }));

            prevBit = curBit;
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 31. Golomb coding
    // =========================================================================
    private static void GenerateGolombCoding(string outputPath)
    {
        const int m = 5; // Non-power-of-2 to show truncated binary!
        int[] nums = [1, 4, 7, 10, 13];
        static (int Q, int R, string Unary, string RemBits) EncodeGolomb(int n, int mVal)
        {
            int q = n / mVal;
            int r = n % mVal;
            string unary = new string('1', q) + "0";
            int b = (int)Math.Ceiling(Math.Log2(mVal));
            int cutoff = (1 << b) - mVal;
            string rem = r < cutoff
                ? Convert.ToString(r, 2).PadLeft(b - 1, '0')
                : Convert.ToString(r + cutoff, 2).PadLeft(b, '0');
            return (q, r, unary, rem);
        }

        var encoded = nums.Select(n => (N: n, Code: EncodeGolomb(n, m))).ToArray();
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f <= nums.Length; f++)
        {
            int frame = f;
            bool done = frame == nums.Length;
            steps.Add((done ? 2600 : 1150, (canvas, reg, bold) =>
            {
                string title = done
                    ? "Golomb Coding Complete (M = 5, Truncated Binary)"
                    : $"Encode n = {encoded[frame].N}: q={encoded[frame].Code.Q}, r={encoded[frame].Code.R}";
                string detail = done
                    ? "Optimal prefix code for geometric distributions; M=2^k simplifies remainder to plain k-bit Rice code."
                    : $"q = {encoded[frame].N}/5 = {encoded[frame].Code.Q} -> unary '{encoded[frame].Code.Unary}'; r = {encoded[frame].Code.R} -> truncated '{encoded[frame].Code.RemBits}'.";

                VisualizerPrimitives.DrawTitleHeader(canvas, "Golomb Coding (M = 5)", frame, nums.Length + 1, title, detail);

                var tblPanel = new SKRect(18, 86, 882, 344);
                var botPanel = new SKRect(18, 356, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, tblPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, tblPanel, "Quotient (Unary) + Remainder (Truncated Binary)",
                    "b=3, cutoff=2^3-5=3", RenderHelpers.Cyan);

                var cells = new string[nums.Length, 5];
                var fills = new SKColor[nums.Length, 5];
                for (int r = 0; r < nums.Length; r++)
                {
                    bool vis = done || r <= frame;
                    bool act = !done && r == frame;
                    var e = encoded[r];
                    cells[r, 0] = $"n = {e.N}";
                    cells[r, 1] = vis ? $"q={e.Code.Q} ({e.Code.Unary})" : "-";
                    cells[r, 2] = vis ? $"r={e.Code.R}" : "-";
                    cells[r, 3] = vis ? e.Code.RemBits : "-";
                    cells[r, 4] = vis ? $"{e.Code.Unary}{e.Code.RemBits}" : "pending";
                    for (int c = 0; c < 5; c++)
                    {
                        fills[r, c] = act
                            ? (c == 1 ? RenderHelpers.Amber : c >= 3 ? RenderHelpers.Cyan : RenderHelpers.Emerald)
                            : vis && c == 4 ? RenderHelpers.Emerald : RenderHelpers.NodeDefault;
                    }
                }
                VisualizerPrimitives.DrawMatrixGrid(canvas, tblPanel, null,
                    ["Input n", "Unary(q)", "r = n%5", "TruncBin(r)", "Full Code"], cells, fills, done ? null : ((int, int)?)(frame, 4));

                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "Truncated Binary Cutoff Rule (M = 5)");
                VisualizerPrimitives.DrawKeyValueLines(canvas, botPanel, 400f,
                [
                    ("r < 3 (0,1,2)", "Use b-1 = 2 bits: 00, 01, 10  (saves 1 bit on small remainders!)", RenderHelpers.Cyan),
                    ("r >= 3 (3,4)", "Encode r+3 in b = 3 bits: 110, 111  (prefix-free!)", RenderHelpers.Amber)
                ], 22f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Amber, "Unary Quotient q"),
                    (RenderHelpers.Cyan, "Truncated Binary Remainder r"),
                    (RenderHelpers.Emerald, "Complete Golomb Codeword")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 32. Unary coding
    // =========================================================================
    private static void GenerateUnaryCoding(string outputPath)
    {
        int[] ks = [0, 1, 2, 3, 4, 5];
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f < 7; f++)
        {
            int frame = f;
            bool done = frame == 6;
            steps.Add((done ? 2600 : 1050, (canvas, reg, bold) =>
            {
                string title = done
                    ? "Unary Prefix-Free Code Complete (Optimal for p=2^-(k+1))"
                    : $"Encode k = {ks[frame]} -> {ks[frame]} Ones + Stop '0'";
                string detail = done
                    ? "Every codeword ends in a unique '0' delimiter -> instant prefix-free decoding without a length header."
                    : $"k = {ks[frame]} maps to \"{new string('1', ks[frame])}0\" ({ks[frame] + 1} bits). Decoder counts '1's until '0'.";

                VisualizerPrimitives.DrawTitleHeader(canvas, "Unary Coding", frame, 7, title, detail);

                var leftPanel = new SKRect(18, 86, 480, 448);
                var rightPanel = new SKRect(494, 86, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, "Bit-Length Growth L(k) = k + 1");
                int shown = done ? ks.Length : frame + 1;
                int[] lens = ks.Select((k, i) => i < shown ? k + 1 : 0).ToArray();
                var st = ks.Select((_, i) => i == frame && !done ? BarCellState.Active : (i < shown ? BarCellState.Sorted : BarCellState.Default)).ToArray();
                VisualizerPrimitives.DrawBarArray(canvas, leftPanel, lens, 7, st,
                    ks.Select(k => $"k={k}").ToArray());

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, "Emitted Unary Codewords (1^k 0)");
                var blocks = ks.Take(shown)
                    .Select((k, i) => (new string('1', k) + "0", $"k={k} ({k + 1}b)", i == frame && !done ? RenderHelpers.Amber : RenderHelpers.Emerald))
                    .ToArray();
                VisualizerPrimitives.DrawBitBlocks(canvas, rightPanel, blocks, done ? -1 : shown - 1);

                VisualizerPrimitives.DrawKeyValueLines(canvas, rightPanel, 386f,
                [
                    ("Decoder", "count = 0; while (readBit() == 1) count++;", RenderHelpers.Cyan),
                    ("Usage", "Quotient prefix inside Golomb / Rice / Elias codes", RenderHelpers.TextMuted)
                ], 24f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Amber, "Current Codeword"),
                    (RenderHelpers.Emerald, "Completed Prefix Code"),
                    (RenderHelpers.Cyan, "Stop-Bit State Machine")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 33. Elias gamma coding
    // =========================================================================
    private static void GenerateEliasGammaCoding(string outputPath)
    {
        int[] nums = [1, 3, 5, 9, 13];
        static (int L, string Zeros, string Bin, string Full) EncodeGamma(int n)
        {
            int l = (int)Math.Floor(Math.Log2(n));
            string zeros = new('0', l);
            string bin = Convert.ToString(n, 2);
            return (l, zeros, bin, zeros + bin);
        }

        var items = nums.Select(n => (N: n, G: EncodeGamma(n))).ToArray();
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f <= nums.Length; f++)
        {
            int frame = f;
            bool done = frame == nums.Length;
            steps.Add((done ? 2600 : 1150, (canvas, reg, bold) =>
            {
                string title = done
                    ? "Elias Gamma Decoding Verification (N=13)"
                    : $"Encode N = {items[frame].N}: L = floor(log2({items[frame].N})) = {items[frame].G.L}";
                string detail = done
                    ? "Decoder reads L=3 leading '0's, then reads next L+1=4 bits '1101' -> N = 13! Universal for N >= 1."
                    : $"Prepend {items[frame].G.L} zeros ('{items[frame].G.Zeros}') before {items[frame].G.L + 1}-bit binary '{items[frame].G.Bin}' -> \"{items[frame].G.Full}\".";

                VisualizerPrimitives.DrawTitleHeader(canvas, "Elias Gamma Coding", frame, nums.Length + 1, title, detail);

                var tblPanel = new SKRect(18, 86, 882, 344);
                var botPanel = new SKRect(18, 356, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, tblPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, tblPanel, "Gamma Encoding: [L zeros] + [Binary(N)]",
                    "Length = 2*floor(log2 N) + 1", RenderHelpers.Cyan);

                var cells = new string[nums.Length, 5];
                var fills = new SKColor[nums.Length, 5];
                for (int r = 0; r < nums.Length; r++)
                {
                    bool vis = done || r <= frame;
                    bool act = !done && r == frame;
                    var e = items[r];
                    cells[r, 0] = e.N.ToString();
                    cells[r, 1] = vis ? e.G.L.ToString() : "-";
                    cells[r, 2] = vis ? (e.G.Zeros.Length == 0 ? "(none)" : e.G.Zeros) : "-";
                    cells[r, 3] = vis ? e.G.Bin : "-";
                    cells[r, 4] = vis ? e.G.Full : "pending";
                    for (int c = 0; c < 5; c++)
                    {
                        fills[r, c] = act
                            ? (c == 2 ? RenderHelpers.Amber : c == 3 ? RenderHelpers.Cyan : RenderHelpers.Emerald)
                            : vis && c == 4 ? RenderHelpers.Emerald : RenderHelpers.NodeDefault;
                    }
                }
                VisualizerPrimitives.DrawMatrixGrid(canvas, tblPanel, null,
                    ["N", "L = floor(log2 N)", "L Zeros", "Binary(N)", "Gamma Code"], cells, fills, done ? null : ((int, int)?)(frame, 4));

                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "Prefix-Free Bit Decomposition (N = 13 -> 0001101)");
                var decBits = new[] { "0", "0", "0", "1", "1", "0", "1" };
                var decFills = new[]
                {
                    RenderHelpers.Amber, RenderHelpers.Amber, RenderHelpers.Amber,
                    RenderHelpers.Cyan, RenderHelpers.Cyan, RenderHelpers.Cyan, RenderHelpers.Cyan
                };
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(34, 386, 866, 440), decBits, decFills,
                    ["L++", "L++", "L++", "2^3", "2^2", "2^1", "2^0"]);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Amber, "L Leading Zeros (Unary Length)"),
                    (RenderHelpers.Cyan, "L+1 Bit Binary Value"),
                    (RenderHelpers.Emerald, "Complete Gamma Code")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 34. Elias delta coding
    // =========================================================================
    private static void GenerateEliasDeltaCoding(string outputPath)
    {
        int[] nums = [1, 4, 10, 20, 42];
        static (int L, string GammaLen, string LowerBits, string Full) EncodeDelta(int n)
        {
            int l = (int)Math.Floor(Math.Log2(n));
            int lenField = l + 1;
            int k = (int)Math.Floor(Math.Log2(lenField));
            string gammaLen = new string('0', k) + Convert.ToString(lenField, 2);
            string fullBin = Convert.ToString(n, 2);
            string lower = fullBin.Length > 1 ? fullBin[1..] : "";
            return (l, gammaLen, lower, gammaLen + lower);
        }

        var items = nums.Select(n => (N: n, D: EncodeDelta(n))).ToArray();
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f <= nums.Length; f++)
        {
            int frame = f;
            bool done = frame == nums.Length;
            steps.Add((done ? 2600 : 1150, (canvas, reg, bold) =>
            {
                string title = done
                    ? "Elias Delta Asymptotically Optimal (Beats Gamma for N >= 16)"
                    : $"Encode N = {items[frame].N}: Gamma(L+1={items[frame].D.L + 1}) + Lower {items[frame].D.L} Bits";
                string detail = done
                    ? "For N=42: Gamma takes 11 bits, Delta takes 10 bits; as N grows, Delta approaches log2(N) + 2*log2(log2 N)."
                    : $"N={items[frame].N} -> L={items[frame].D.L}. Gamma({items[frame].D.L + 1})='{items[frame].D.GammaLen}', drop leading '1' -> '{items[frame].D.LowerBits}' => \"{items[frame].D.Full}\".";

                VisualizerPrimitives.DrawTitleHeader(canvas, "Elias Delta Coding", frame, nums.Length + 1, title, detail);

                var tblPanel = new SKRect(18, 86, 882, 344);
                var botPanel = new SKRect(18, 356, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, tblPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, tblPanel, "Delta Coding: Gamma(L + 1) + Lower L Bits of N",
                    "Compresses the length prefix!", RenderHelpers.Cyan);

                var cells = new string[nums.Length, 5];
                var fills = new SKColor[nums.Length, 5];
                for (int r = 0; r < nums.Length; r++)
                {
                    bool vis = done || r <= frame;
                    bool act = !done && r == frame;
                    var e = items[r];
                    cells[r, 0] = $"{e.N} ({Convert.ToString(e.N, 2)})";
                    cells[r, 1] = vis ? $"L={e.D.L}" : "-";
                    cells[r, 2] = vis ? e.D.GammaLen : "-";
                    cells[r, 3] = vis ? (e.D.LowerBits.Length == 0 ? "(none)" : e.D.LowerBits) : "-";
                    cells[r, 4] = vis ? $"{e.D.Full} ({e.D.Full.Length}b)" : "pending";
                    for (int c = 0; c < 5; c++)
                    {
                        fills[r, c] = act
                            ? (c == 2 ? RenderHelpers.Amber : c == 3 ? RenderHelpers.Cyan : RenderHelpers.Emerald)
                            : vis && c == 4 ? RenderHelpers.Emerald : RenderHelpers.NodeDefault;
                    }
                }
                VisualizerPrimitives.DrawMatrixGrid(canvas, tblPanel, null,
                    ["N (bin)", "L", "Gamma(L+1)", "Lower L bits", "Delta Code"], cells, fills, done ? null : ((int, int)?)(frame, 4));

                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "Anatomy of Delta(42) = 00110 01010 (10 bits vs Gamma 11 bits)");
                VisualizerPrimitives.DrawBitBlocks(canvas, botPanel,
                [
                    ("00", "2 zeros", RenderHelpers.Amber),
                    ("110", "L+1 = 6", RenderHelpers.Amber),
                    ("01010", "lower 5b (42-32)", RenderHelpers.Cyan),
                    ("0011001010", "10 bits total", RenderHelpers.Emerald)
                ], done ? 3 : -1);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Amber, "Gamma-Encoded Length (L+1)"),
                    (RenderHelpers.Cyan, "Lower L Bits (Implicit Leading 1)"),
                    (RenderHelpers.Emerald, "Complete Delta Code")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 35. Elias omega coding
    // =========================================================================
    private static void GenerateEliasOmegaCoding(string outputPath)
    {
        // Recursive encoding of N = 17:
        // Start with "0" -> prepend 17 ("10001"), len=5 -> k=4 ("100"), len=3 -> k=2 ("10"), len=2 -> k=1 stop!
        // Final: "10 100 10001 0"
        var stages = new (string Title, string Detail, List<(string Bits, string Tag, SKColor Color)> Blocks, string DecodeNote)[]
        {
            ("Initialize Terminal Stop Bit '0'",
             "Elias omega recursively prepends binary lengths until k == 1. Start from the right with '0'.",
             [("0", "stop", RenderHelpers.Rose)],
             "Target N = 17"),
            ("Prepend Binary(17) = \"10001\" (len = 5)",
             "k = 17 > 1 -> prepend '10001' (5 bits). Next length to encode is len - 1 = 4.",
             [("10001", "17 (5b)", RenderHelpers.Cyan), ("0", "stop", RenderHelpers.Rose)],
             "Next k = 5 - 1 = 4"),
            ("Prepend Binary(4) = \"100\" (len = 3)",
             "k = 4 > 1 -> prepend '100' (3 bits). Next length to encode is len - 1 = 2.",
             [("100", "4 (3b)", RenderHelpers.Amber), ("10001", "17", RenderHelpers.Cyan), ("0", "stop", RenderHelpers.Rose)],
             "Next k = 3 - 1 = 2"),
            ("Prepend Binary(2) = \"10\" (len = 2 -> Stop!)",
             "k = 2 > 1 -> prepend '10' (2 bits). Next k = 2 - 1 = 1 -> recursion stops!",
             [("10", "2 (2b)", RenderHelpers.Emerald), ("100", "4", RenderHelpers.Amber), ("10001", "17", RenderHelpers.Cyan), ("0", "stop", RenderHelpers.Rose)],
             "Code = \"10 100 10001 0\" (11b)"),
            ("Decode Step 1..2: n=1 -> Read '10' -> n=2 -> Read '100' -> n=4",
             "Decoder starts with n=1: leading '1' means read (n+1) bits! '10'->n=2, then '100'->n=4.",
             [("10", "n:1->2", RenderHelpers.Emerald), ("100", "n:2->4", RenderHelpers.Emerald), ("10001", "next", RenderHelpers.NodeDefault), ("0", "stop", RenderHelpers.NodeDefault)],
             "n = 4 after 2 groups"),
            ("Decode Step 3: Read '10001' -> n=17, Hit '0' -> Return 17!",
             "Next bit is '1': read 4+1=5 bits ('10001' = 17). Next bit is '0' -> return N = 17!",
             [("10", "n=2", RenderHelpers.Cyan), ("100", "n=4", RenderHelpers.Cyan), ("10001", "n=17!", RenderHelpers.Emerald), ("0", "HALT", RenderHelpers.Rose)],
             "Verified Omega(17)!")
        };

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f < stages.Length; f++)
        {
            int frame = f;
            var st = stages[frame];
            steps.Add((f == stages.Length - 1 ? 2600 : 1200, (canvas, reg, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Elias Omega Coding (N = 17)", frame, stages.Length, st.Title, st.Detail);

                var topPanel = new SKRect(18, 86, 882, 268);
                var botPanel = new SKRect(18, 282, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, topPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, topPanel,
                    frame < 4 ? "Right-to-Left Recursive Prepending" : "Left-to-Right Prefix Decoding",
                    st.DecodeNote, RenderHelpers.Cyan);
                VisualizerPrimitives.DrawBitBlocks(canvas, topPanel, st.Blocks, frame < 4 ? 0 : Math.Min(frame - 2, 3));

                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "Reference Omega Table (k -> Bits)");
                var rows = new (string, string, SKColor?)[]
                {
                    ("1 -> 0 (1b)", "2 -> 10 0 (3b)", RenderHelpers.TextMuted),
                    ("3 -> 11 0 (3b)", "4 -> 10 100 0 (6b)", RenderHelpers.Cyan),
                    ("7 -> 10 111 0 (6b)", "17 -> 10 100 10001 0 (11b)", RenderHelpers.Emerald),
                    ("Asymptotic Rate", "log2(N) + log2(log2 N) + ... + O(1) (iterated log*)", RenderHelpers.Amber)
                };
                VisualizerPrimitives.DrawKeyValueLines(canvas, botPanel, 330f, rows, 26f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Emerald, "Current / Decoded Block"),
                    (RenderHelpers.Amber, "Intermediate Length"),
                    (RenderHelpers.Cyan, "Payload Bits"),
                    (RenderHelpers.Rose, "Terminal '0' Bit")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 36. Exponential-Golomb coding
    // =========================================================================
    private static void GenerateExpGolombCoding(string outputPath)
    {
        int[] ns = [0, 1, 2, 3, 6, 9];
        static (int X, int Zeros, string Code) ExpG(int n, int k)
        {
            int x = n + (1 << k);
            int l = (int)Math.Floor(Math.Log2(x));
            int z = Math.Max(0, l - k);
            return (x, z, new string('0', z) + Convert.ToString(x, 2));
        }

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f <= ns.Length; f++)
        {
            int frame = f;
            bool done = frame == ns.Length;
            steps.Add((done ? 2600 : 1100, (canvas, reg, bold) =>
            {
                string title = done
                    ? "Order-k Exp-Golomb Tuning (k=0 vs k=1)"
                    : $"Encode n = {ns[frame]}: x = n + 2^k";
                string detail = done
                    ? "Used in H.264/HEVC/AV1: k=0 (0->1, 1->010) favors 0; larger k flattens lengths for wider residuals."
                    : $"n={ns[frame]} -> k=0: x={ns[frame] + 1}, code='{ExpG(ns[frame], 0).Code}';  k=1: x={ns[frame] + 2}, code='{ExpG(ns[frame], 1).Code}'.";

                VisualizerPrimitives.DrawTitleHeader(canvas, "Exponential-Golomb Coding", frame, ns.Length + 1, title, detail);

                var tblPanel = new SKRect(18, 86, 882, 348);
                var botPanel = new SKRect(18, 360, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, tblPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, tblPanel, "Order-0 (k=0) vs Order-1 (k=1) Codewords",
                    "Code = 0^(floor(log2 x)-k) + bin(n + 2^k)", RenderHelpers.Cyan);

                var cells = new string[ns.Length, 5];
                var fills = new SKColor[ns.Length, 5];
                for (int r = 0; r < ns.Length; r++)
                {
                    bool vis = done || r <= frame;
                    bool act = !done && r == frame;
                    var c0 = ExpG(ns[r], 0);
                    var c1 = ExpG(ns[r], 1);
                    cells[r, 0] = ns[r].ToString();
                    cells[r, 1] = vis ? $"{c0.X}" : "-";
                    cells[r, 2] = vis ? $"{c0.Code} ({c0.Code.Length}b)" : "pending";
                    cells[r, 3] = vis ? $"{c1.X}" : "-";
                    cells[r, 4] = vis ? $"{c1.Code} ({c1.Code.Length}b)" : "pending";
                    for (int c = 0; c < 5; c++)
                    {
                        fills[r, c] = act
                            ? (c == 2 ? RenderHelpers.Emerald : c == 4 ? RenderHelpers.Cyan : RenderHelpers.Amber)
                            : vis && (c == 2 || c == 4) ? RenderHelpers.NodeDefault : RenderHelpers.NodeDefault;
                        if (vis && !act && c == 2) fills[r, c] = SKColor.Parse("#065F46");
                        if (vis && !act && c == 4) fills[r, c] = SKColor.Parse("#164E63");
                    }
                }
                VisualizerPrimitives.DrawMatrixGrid(canvas, tblPanel, null,
                    ["n", "n+1 (k=0)", "Exp-Golomb k=0", "n+2 (k=1)", "Exp-Golomb k=1"], cells, fills, done ? null : ((int, int)?)(frame, 2));

                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "Signed Mapping (H.264 se(v))");
                VisualizerPrimitives.DrawKeyValueLines(canvas, botPanel, 404f,
                [
                    ("Signed -> Unsigned", "0 -> 0,  +1 -> 1,  -1 -> 2,  +2 -> 3,  -2 -> 4  (interleaves +/- around zero)", RenderHelpers.Amber)
                ]);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Emerald, "Order k=0 (Peaked at 0)"),
                    (RenderHelpers.Cyan, "Order k=1 (Wider Residuals)"),
                    (RenderHelpers.Amber, "Offset x = n + 2^k")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 37. Universal code
    // =========================================================================
    private static void GenerateUniversalCode(string outputPath)
    {
        int[] ns = [1, 2, 4, 8, 16, 32];
        static int LenGamma(int n) => 2 * (int)Math.Floor(Math.Log2(n)) + 1;
        static int LenDelta(int n)
        {
            int l = (int)Math.Floor(Math.Log2(n));
            int k = (int)Math.Floor(Math.Log2(l + 1));
            return l + 2 * k + 1;
        }
        static int LenOmega(int n)
        {
            if (n == 1) return 1;
            int bits = 1;
            int k = n;
            while (k > 1)
            {
                int l = (int)Math.Floor(Math.Log2(k)) + 1;
                bits += l;
                k = l - 1;
            }
            return bits;
        }

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f < ns.Length; f++)
        {
            int frame = f;
            int maxN = ns[frame];
            steps.Add((f == ns.Length - 1 ? 2600 : 1150, (canvas, reg, bold) =>
            {
                VisualizerPrimitives.DrawTitleHeader(canvas, "Universal Codes Comparison", frame, ns.Length,
                    $"Evaluate Bit-Length Growth up to N = {maxN}",
                    $"At N={maxN}: Unary={maxN}b, Gamma={LenGamma(maxN)}b, Delta={LenDelta(maxN)}b, Omega={LenOmega(maxN)}b (optimal log2(N)={(int)Math.Ceiling(Math.Log2(maxN + 1))}b).");

                var plotPanel = new SKRect(18, 86, 510, 448);
                var tblPanel = new SKRect(524, 86, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, plotPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, tblPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, plotPanel, "Codeword Bits vs Integer N (1..32)");
                var vp = new PlotViewport(new SKRect(56, 134, 488, 412), 1, 32, 0, 22);
                VisualizerPrimitives.DrawPlotAxes(canvas, vp, "Integer N", "Bits L(N)", drawZeroLines: false);

                var ptsUnary = new List<(double X, double Y)>();
                var ptsGamma = new List<(double X, double Y)>();
                var ptsDelta = new List<(double X, double Y)>();
                var ptsOmega = new List<(double X, double Y)>();
                for (int x = 1; x <= maxN; x++)
                {
                    if (x <= 22) ptsUnary.Add((x, x));
                    ptsGamma.Add((x, LenGamma(x)));
                    ptsDelta.Add((x, LenDelta(x)));
                    ptsOmega.Add((x, LenOmega(x)));
                }
                VisualizerPrimitives.DrawCurve(canvas, vp, ptsUnary, RenderHelpers.Rose, 2.2f, dashed: true);
                VisualizerPrimitives.DrawCurve(canvas, vp, ptsGamma, RenderHelpers.Amber, 2.5f);
                VisualizerPrimitives.DrawCurve(canvas, vp, ptsDelta, RenderHelpers.Cyan, 2.5f);
                VisualizerPrimitives.DrawCurve(canvas, vp, ptsOmega, RenderHelpers.Emerald, 2.6f);

                VisualizerPrimitives.DrawScatterPoints(canvas, vp,
                [
                    (maxN, LenGamma(maxN), RenderHelpers.Amber, 4.5f, null),
                    (maxN, LenDelta(maxN), RenderHelpers.Cyan, 4.5f, null),
                    (maxN, LenOmega(maxN), RenderHelpers.Emerald, 4.5f, $"N={maxN}")
                ]);

                VisualizerPrimitives.DrawPanelTitle(canvas, tblPanel, "Bit-Length & Kraft Sum");
                var cells = new string[ns.Length, 4];
                var fills = new SKColor[ns.Length, 4];
                for (int r = 0; r < ns.Length; r++)
                {
                    bool vis = r <= frame;
                    cells[r, 0] = ns[r].ToString();
                    cells[r, 1] = vis ? $"{LenGamma(ns[r])}b" : "-";
                    cells[r, 2] = vis ? $"{LenDelta(ns[r])}b" : "-";
                    cells[r, 3] = vis ? $"{LenOmega(ns[r])}b" : "-";
                    for (int c = 0; c < 4; c++)
                        fills[r, c] = r == frame ? (c == 3 ? RenderHelpers.Emerald : RenderHelpers.Cyan) : RenderHelpers.NodeDefault;
                }
                VisualizerPrimitives.DrawMatrixGrid(canvas, new SKRect(530, 96, 876, 338), null,
                    ["N", "Gamma", "Delta", "Omega"], cells, fills, (frame, 3));

                VisualizerPrimitives.DrawKeyValueLines(canvas, tblPanel, 366f,
                [
                    ("Universality", "E[L(N)] <= c * H(X) for ANY monotonic distribution", RenderHelpers.Cyan),
                    ("Asymptotic", "Delta & Omega achieve ratio -> 1.0 as N -> inf", RenderHelpers.Emerald)
                ], 26f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Rose, "Unary (O(N))"),
                    (RenderHelpers.Amber, "Elias Gamma (2 log N)"),
                    (RenderHelpers.Cyan, "Elias Delta"),
                    (RenderHelpers.Emerald, "Elias Omega (Asymptotically Optimal)")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 38. NegaFibonacci coding
    // =========================================================================
    private static void GenerateNegaFibonacciCoding(string outputPath)
    {
        // Exact Negafibonacci basis: F_{-1}=1, F_{-2}=-1, F_{-3}=2, F_{-4}=-3, F_{-5}=5, F_{-6}=-8, F_{-7}=13
        int[] basis = [1, -1, 2, -3, 5, -8, 13, -21];
        static (string Code, int[] UsedIndices) EncodeNegaFib(int n, int[] b)
        {
            int[] bits = new int[b.Length];
            int rem = n;
            int k = b.Length - 1;
            while (k >= 0)
            {
                int mnSkip = 0, mxSkip = 0;
                for (int i = 0; i < k; i++)
                {
                    if (b[i] < 0) mnSkip += b[i];
                    else mxSkip += b[i];
                }
                if (rem < mnSkip || rem > mxSkip)
                {
                    bits[k] = 1;
                    rem -= b[k];
                    k -= 2;
                }
                else
                {
                    k--;
                }
            }
            int lastOne = Array.LastIndexOf(bits, 1);
            var used = Enumerable.Range(0, lastOne + 1).Where(i => bits[i] == 1).ToArray();
            string code = string.Concat(bits.Take(lastOne + 1)) + "1";
            return (code, used);
        }

        int[] targets = [1, -1, 4, -5, 6];
        var items = targets.Select(n => (N: n, Res: EncodeNegaFib(n, basis))).ToArray();

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f <= targets.Length; f++)
        {
            int frame = f;
            bool done = frame == targets.Length;
            steps.Add((done ? 2600 : 1200, (canvas, reg, bold) =>
            {
                int showIdx = done ? targets.Length - 1 : frame;
                var cur = items[showIdx];
                string sumExpr = string.Join(" + ", cur.Res.UsedIndices.Select(i => $"({basis[i]})"));
                string title = done
                    ? "NegaFibonacci Prefix-Free Codes for Signed Integers"
                    : $"Encode n = {cur.N} -> {sumExpr} = {cur.N}";
                string detail = done
                    ? "Alternating-sign basis encodes BOTH + and - integers with zero sign bit; no consecutive 1s -> '11' ends codeword!"
                    : $"Select non-adjacent basis weights {sumExpr} -> bits + trailing '1' delimiter = \"{cur.Res.Code}\".";

                VisualizerPrimitives.DrawTitleHeader(canvas, "NegaFibonacci Coding", frame, targets.Length + 1, title, detail);

                var topPanel = new SKRect(18, 86, 882, 228);
                var botPanel = new SKRect(18, 240, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, topPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, botPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, topPanel,
                    $"Basis Weights F_{{-k}} for Active Integer n = {cur.N}",
                    $"Code = \"{cur.Res.Code}\"", RenderHelpers.Emerald);

                var bLabels = basis.Take(6).Select(v => v.ToString()).ToArray();
                var bFills = Enumerable.Range(0, 6).Select(i =>
                    cur.Res.UsedIndices.Contains(i) ? RenderHelpers.Emerald : RenderHelpers.NodeDefault).ToArray();
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(44, 134, 856, 208), bLabels, bFills,
                    ["F_-1", "F_-2", "F_-3", "F_-4", "F_-5", "F_-6"],
                    Enumerable.Range(0, 6).Select(i => cur.Res.UsedIndices.Contains(i) ? "bit=1" : "0").ToArray());

                VisualizerPrimitives.DrawPanelTitle(canvas, botPanel, "Signed Integers -> Prefix-Free Codes (Trailing '11')");
                var cells = new string[targets.Length, 3];
                var fills = new SKColor[targets.Length, 3];
                for (int r = 0; r < targets.Length; r++)
                {
                    bool vis = done || r <= frame;
                    cells[r, 0] = targets[r].ToString();
                    cells[r, 1] = vis ? string.Join(" + ", items[r].Res.UsedIndices.Select(i => basis[i].ToString())) : "-";
                    cells[r, 2] = vis ? items[r].Res.Code : "pending";
                    for (int c = 0; c < 3; c++)
                        fills[r, c] = !done && r == frame
                            ? (c == 2 ? RenderHelpers.Emerald : RenderHelpers.Cyan)
                            : vis && c == 2 ? SKColor.Parse("#065F46") : RenderHelpers.NodeDefault;
                }
                VisualizerPrimitives.DrawMatrixGrid(canvas, botPanel, null,
                    ["Signed n", "Non-Adjacent Basis Sum", "NegaFibonacci Code (ends 11)"], cells, fills, done ? null : ((int, int)?)(frame, 2));

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Emerald, "Selected Basis Weight / Code"),
                    (RenderHelpers.Cyan, "Active Decomposition")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 39. Gray code
    // =========================================================================
    private static void GenerateGrayCode(string outputPath)
    {
        // 3-bit Binary-Reflected Gray Code: G(n) = n ^ (n >> 1) for n = 0..7
        int[] grays = Enumerable.Range(0, 8).Select(n => n ^ (n >> 1)).ToArray();

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f < 8; f++)
        {
            int frame = f;
            int n = frame;
            int g = grays[n];
            int prevG = frame > 0 ? grays[n - 1] : g;
            int diffMask = frame > 0 ? (g ^ prevG) : 0;
            string binN = Convert.ToString(n, 2).PadLeft(3, '0');
            string binShift = Convert.ToString(n >> 1, 2).PadLeft(3, '0');
            string binG = Convert.ToString(g, 2).PadLeft(3, '0');

            steps.Add((f == 7 ? 2600 : 1000, (canvas, reg, bold) =>
            {
                string title = frame == 0
                    ? "Start 3-Bit Gray Code: G(0) = 000"
                    : $"n={n}: {binN} XOR {binShift} = {binG} (1-Bit Change!)";
                string detail = frame == 0
                    ? "Binary-Reflected Gray Code G(n) = n ^ (n >> 1) ensures consecutive states differ by Hamming distance 1."
                    : $"Previous G({n - 1})={Convert.ToString(prevG, 2).PadLeft(3, '0')} -> G({n})={binG}: only bit {(int)Math.Log2(diffMask)} flipped (0 glitches in rotary encoders!).";

                VisualizerPrimitives.DrawTitleHeader(canvas, "Binary-Reflected Gray Code", frame, 8, title, detail);

                var leftPanel = new SKRect(18, 86, 466, 448);
                var rightPanel = new SKRect(480, 86, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, "Bitwise XOR Formula: G(n) = n ^ (n >> 1)");

                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(50, 146, 434, 206),
                    binN.Select(c => c.ToString()).ToArray(),
                    [RenderHelpers.Cyan, RenderHelpers.Cyan, RenderHelpers.Cyan],
                    ["b2", "b1", "b0"], [null, $"n={n}", null]);

                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(50, 224, 434, 284),
                    binShift.Select(c => c.ToString()).ToArray(),
                    [RenderHelpers.Amber, RenderHelpers.Amber, RenderHelpers.Amber],
                    null, [null, "n >> 1", null]);

                var gFills = Enumerable.Range(0, 3).Select(bitPos =>
                {
                    int bitMask = 1 << (2 - bitPos);
                    return (diffMask & bitMask) != 0 ? RenderHelpers.Rose : RenderHelpers.Emerald;
                }).ToArray();
                VisualizerPrimitives.DrawCellStrip(canvas, new SKRect(50, 306, 434, 372),
                    binG.Select(c => c.ToString()).ToArray(), gFills,
                    null, Enumerable.Range(0, 3).Select(bitPos => (diffMask & (1 << (2 - bitPos))) != 0 ? "FLIP" : "same").ToArray());

                VisualizerPrimitives.DrawKeyValueLines(canvas, leftPanel, 410f,
                [
                    ("Hamming Dist", frame == 0 ? "Initial state 000" : "d_H(G(n-1), G(n)) = 1 bit", RenderHelpers.Emerald)
                ]);

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, "Full 3-Bit Gray Sequence (0..7)");
                var cells = new string[8, 3];
                var fills = new SKColor[8, 3];
                for (int r = 0; r < 8; r++)
                {
                    bool vis = r <= frame;
                    cells[r, 0] = r.ToString();
                    cells[r, 1] = Convert.ToString(r, 2).PadLeft(3, '0');
                    cells[r, 2] = vis ? Convert.ToString(grays[r], 2).PadLeft(3, '0') : "-";
                    for (int c = 0; c < 3; c++)
                        fills[r, c] = r == frame ? (c == 2 ? RenderHelpers.Emerald : RenderHelpers.Cyan)
                            : vis && c == 2 ? SKColor.Parse("#065F46") : RenderHelpers.NodeDefault;
                }
                VisualizerPrimitives.DrawMatrixGrid(canvas, rightPanel, null, ["n", "Binary", "Gray G(n)"], cells, fills, (frame, 2));

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Cyan, "Input Binary n"),
                    (RenderHelpers.Amber, "Shifted (n >> 1)"),
                    (RenderHelpers.Rose, "Single Flipped Bit"),
                    (RenderHelpers.Emerald, "Gray Code G(n)")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 40. Microsoft Point-to-Point Compression (MPPC)
    // =========================================================================
    private static void GenerateMppc(string outputPath)
    {
        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f < 6; f++)
        {
            int frame = f;
            steps.Add((f == 5 ? 2600 : 1150, (canvas, reg, bold) =>
            {
                string[] titles =
                [
                    "MPPC (RFC 2118): 8KB Persistent PPP History Buffer",
                    "Packet 1: \"GET /index.html \" -> Emit Literals",
                    "Packet 2 Arrives: History Pointer Advances (No Flush!)",
                    "Match \"GET /index.html \" at Offset=24 (< 64 -> 0+6b!)",
                    "Encode Length = 16 via Variable-Bit MPPC Prefix",
                    "MPPC Control Flags (FLUSH / RESTART / COMPRESSED)"
                ];
                string[] details =
                [
                    "MPPC maintains a 8192-byte sliding history buffer across sequential PPP packets!",
                    "Packet 1 fills history[0..23] with literals encoded as 0 + 7b ASCII (or 10 + 7b for >=0x80).",
                    "Packet 2 starts at historyPtr = 24, keeping Packet 1 strings live for cross-packet matching!",
                    "Variable-bit offset coding: 0+6b (<64), 10+8b (<320), 11+13b (<8192). Offset 24 uses just 7 bits!",
                    "Length 16 encoded as 1110 + 4-bit offset (0000) -> 8 bits total for a 16-byte match!",
                    "Packet flags: Bit A (FLUSH), Bit B (RESTART_AT_FRONT on wrap), Bit C (COMPRESSED)."
                ];
                VisualizerPrimitives.DrawTitleHeader(canvas, "Microsoft Point-to-Point Compression (MPPC)", frame, 6, titles[frame], details[frame]);

                var topPanel = new SKRect(18, 86, 882, 224);
                var leftPanel = new SKRect(18, 236, 466, 448);
                var rightPanel = new SKRect(480, 236, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, topPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, topPanel, "8KB Sliding History Buffer Across PPP Packets");
                VisualizerPrimitives.DrawPipelineFlow(canvas, topPanel,
                [
                    ("Packet 1", "GET /index.html", frame == 0 || frame == 1, frame > 1),
                    ("History Ptr", frame >= 2 ? "ptr=24 (8KB)" : "ptr=0", frame == 2, frame > 2),
                    ("Offset Coding", frame >= 3 ? "0 + 011000 (24)" : "6/8/13b", frame == 3, frame > 3),
                    ("Length Coding", frame >= 4 ? "1110+0000 (16)" : "gamma-like", frame == 4, frame > 4),
                    ("PPP Flags", "A|B|C Header", frame == 5, false)
                ]);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, "MPPC Bit-Packed Token Rules");
                VisualizerPrimitives.DrawKeyValueLines(canvas, leftPanel, 282f,
                [
                    ("Literal <0x80", "0 + 7 low bits", RenderHelpers.Amber),
                    ("Literal >=0x80", "10 + 7 low bits", RenderHelpers.Amber),
                    ("Offset < 64", "1111 + 6-bit offset", RenderHelpers.Cyan),
                    ("Offset < 320", "1110 + 8-bit (offset - 64)", RenderHelpers.Cyan),
                    ("Offset < 8192", "110 + 13-bit (offset - 320)", RenderHelpers.Emerald)
                ], 27f);

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, "Packet 2 Encoded Copy Tuple");
                var blocks = new List<(string Bits, string Tag, SKColor Color)>
                {
                    ("C=1", "Compressed", RenderHelpers.Cyan)
                };
                if (frame >= 3) blocks.Add(("1111 011000", "off=24", RenderHelpers.Emerald));
                if (frame >= 4) blocks.Add(("1110 0000", "len=16", RenderHelpers.Amber));
                if (frame >= 5) blocks.Add(("0100110", "lit '&'", VisualizerPrimitives.Violet));
                VisualizerPrimitives.DrawBitBlocks(canvas, rightPanel, blocks, blocks.Count - 1);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Amber, "Literal / Length"),
                    (RenderHelpers.Cyan, "Header / Offset Range"),
                    (RenderHelpers.Emerald, "Cross-Packet History Match")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }

    // =========================================================================
    // 41. Category Guide: compression-and-encoding
    // =========================================================================
    private static void GenerateCompressionGuide(string outputPath)
    {
        // End-to-end comparative trace on "ABRACADABRA" (11 bytes = 88 bits)
        const string input = "ABRACADABRA";
        // BWT on "ABRACADABRA$"
        const string bwtIn = "ABRACADABRA$";
        var sorted = Enumerable.Range(0, bwtIn.Length).Select(i => bwtIn[i..] + bwtIn[..i]).OrderBy(s => s, StringComparer.Ordinal).ToArray();
        string bwtOut = new(sorted.Select(r => r[^1]).ToArray()); // "ARD$RCAAAABB"

        var steps = new List<(int DelayMs, Action<SKCanvas, SKTypeface, SKTypeface> Draw)>();
        for (int f = 0; f < 6; f++)
        {
            int frame = f;
            steps.Add((f == 5 ? 2800 : 1200, (canvas, reg, bold) =>
            {
                string[] titles =
                [
                    "Taxonomy: Transforms -> Dictionaries -> Entropy -> Bitcodes",
                    "Baseline Raw Input: \"ABRACADABRA\" (88 bits)",
                    "Pillar 1 (Transforms): BWT + MTF Cluster Repeats",
                    "Pillar 2 (Dictionary LZ77): Collapse \"ABRA\" -> (d=7, l=4)",
                    "Pillar 3 (Entropy Coding): Huffman vs Arithmetic/ANS",
                    "Pillar 4 (Integer Codes) & Compression Bit-Budget Race"
                ];
                string[] details =
                [
                    "Lossless compression combines reversible preprocessing transforms, dictionary matchers, and entropy coders.",
                    "Raw ASCII: 11 chars x 8 bits = 88 bits (zero compression).",
                    $"BWT(\"ABRACADABRA$\") = \"{bwtOut}\" groups 'AAAA' and 'BB' -> MTF turns runs into zeros!",
                    "LZ77 replaces trailing \"ABRA\" with backreference (dist=7, len=4): 11 tokens -> 8 tokens.",
                    "Huffman assigns integer bits (29 bits); Arithmetic/ANS breaks 1-bit floor (~24 bits vs 22.4b entropy!).",
                    "Universal integer codes (Golomb, Elias, Gray) pack offsets/lengths cleanly into the final bitstream."
                ];
                VisualizerPrimitives.DrawTitleHeader(canvas, "Compression, Coding & Codecs Guide", frame, 6, titles[frame], details[frame]);

                var pipePanel = new SKRect(18, 86, 882, 224);
                var leftPanel = new SKRect(18, 236, 480, 448);
                var rightPanel = new SKRect(494, 236, 882, 448);
                RenderHelpers.DrawRoundedPanel(canvas, pipePanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, leftPanel, 12);
                RenderHelpers.DrawRoundedPanel(canvas, rightPanel, 12);

                VisualizerPrimitives.DrawPanelTitle(canvas, pipePanel, "Four Pillars of Modern Compression");
                VisualizerPrimitives.DrawPipelineFlow(canvas, pipePanel,
                [
                    ("Raw Input", "88 bits", frame == 1, frame > 1),
                    ("1. BWT / MTF", bwtOut, frame == 2, frame > 2),
                    ("2. LZ77 / LZW", "d=7, l=4", frame == 3, frame > 3),
                    ("3. Huff / ANS", "29b / 24b", frame == 4, frame > 4),
                    ("4. Bitcodes", "Elias/Golomb", frame == 5, false)
                ]);

                VisualizerPrimitives.DrawPanelTitle(canvas, leftPanel, "Bit Cost Comparison on \"ABRACADABRA\"");
                int[] bitCosts = frame switch
                {
                    0 or 1 => [88, 88, 88, 88],
                    2 => [88, 52, 88, 88],
                    3 => [88, 52, 44, 88],
                    4 => [88, 52, 44, 29],
                    _ => [88, 52, 44, 24]
                };
                var barStates = new BarCellState[]
                {
                    BarCellState.Default,
                    frame >= 2 ? BarCellState.Active : BarCellState.Default,
                    frame >= 3 ? BarCellState.Pivot : BarCellState.Default,
                    frame >= 4 ? BarCellState.Sorted : BarCellState.Default
                };
                VisualizerPrimitives.DrawBarArray(canvas, leftPanel, bitCosts, 96, barStates,
                    ["Raw", "BWT+RLE", "LZ77", frame >= 5 ? "Arith/ANS" : "Huffman"]);

                VisualizerPrimitives.DrawPanelTitle(canvas, rightPanel, "Codec Family Selection Guide");
                VisualizerPrimitives.DrawKeyValueLines(canvas, rightPanel, 282f,
                [
                    ("Speed (Fast)", "LZ4 / LZO / LZJB / Zstd (fast levels)", RenderHelpers.Cyan),
                    ("Balanced Web", "DEFLATE / Gzip / Brotli / Zstd", RenderHelpers.Emerald),
                    ("Max Ratio", "Bzip2 (BWT) -> LZMA (7z) -> PAQ / CTW", RenderHelpers.Amber),
                    ("Integer Stream", "Golomb-Rice, Elias Gamma/Delta, Gray", VisualizerPrimitives.Violet)
                ], 30f);

                VisualizerPrimitives.DrawLegendAuto(canvas,
                [
                    (RenderHelpers.Amber, "BWT / MTF Transform"),
                    (RenderHelpers.Cyan, "Dictionary (LZ77 / LZW)"),
                    (RenderHelpers.Emerald, "Entropy Coded (Huffman / ANS)"),
                    (VisualizerPrimitives.Violet, "Universal Bitcodes")
                ]);
            }));
        }
        VisualizerPrimitives.RenderSteps(outputPath, steps);
    }
}
