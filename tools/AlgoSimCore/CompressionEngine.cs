namespace AlgoSimCore;

public sealed record CompressionStep(
    int StepNumber,
    string Title,
    string Detail,
    string InputText,
    int Cursor,
    IReadOnlyList<(string Key, string Value)> TableRows,
    IReadOnlyList<string> OutputTokens);

public static class CompressionEngine
{
    public static IReadOnlyList<CompressionStep> Run(string algoSlug, string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            text = "ABRACADABRA";

        return algoSlug switch
        {
            "run-length-encoding" => RunRle(text),
            "burrows-wheeler-transform" or "bzip2" => RunBwt(text),
            "lz77-and-lz78" or "lzw" or "deflate" or "gzip" or "zstandard" or "brotli" => RunLz77(text),
            _ => RunHuffman(text)
        };
    }

    private static IReadOnlyList<CompressionStep> RunRle(string text)
    {
        var steps = new List<CompressionStep>();
        var tokens = new List<string>();
        int s = 0, i = 0;

        steps.Add(new CompressionStep(s++, "Initialize RLE", $"Scan \"{text}\" ({text.Length} chars) for consecutive runs.", text, 0, [], []));
        while (i < text.Length)
        {
            char ch = text[i];
            int count = 1;
            while (i + count < text.Length && text[i + count] == ch)
                count++;
            tokens.Add($"{count}{ch}");
            steps.Add(new CompressionStep(
                s++,
                $"Run '{ch}' x {count}",
                $"Pos {i}..{i + count - 1}: emit token \"{count}{ch}\".",
                text, i,
                [("Input Length", $"{text.Length} chars"), ("Tokens So Far", $"{tokens.Count}")],
                [.. tokens]));
            i += count;
        }
        steps.Add(new CompressionStep(s++, "RLE Complete", $"Encoded as \"{string.Concat(tokens)}\".", text, text.Length, [("Compressed", string.Concat(tokens))], [.. tokens]));
        return steps;
    }

    private static IReadOnlyList<CompressionStep> RunLz77(string text)
    {
        var steps = new List<CompressionStep>();
        var tokens = new List<string>();
        int s = 0, i = 0;

        steps.Add(new CompressionStep(s++, "Initialize Sliding Window", $"Encode \"{text}\" by matching longest prefix in history.", text, 0, [], []));
        while (i < text.Length)
        {
            int bestLen = 0, bestDist = 0;
            for (int d = 1; d <= Math.Min(i, 12); d++)
            {
                int len = 0;
                while (i + len < text.Length && len < 8 && text[i - d + (len % d)] == text[i + len])
                    len++;
                if (len > bestLen) { bestLen = len; bestDist = d; }
            }

            if (bestLen >= 2)
            {
                string match = text.Substring(i, bestLen);
                tokens.Add($"({bestDist},{bestLen})");
                steps.Add(new CompressionStep(s++, $"Match \"{match}\"", $"Found at distance {bestDist}, length {bestLen} -> emit ({bestDist},{bestLen}).", text, i, [("Window", text[Math.Max(0, i - 12)..i]), ("Match", match)], [.. tokens]));
                i += bestLen;
            }
            else
            {
                tokens.Add($"'{text[i]}'");
                steps.Add(new CompressionStep(s++, $"Literal '{text[i]}'", $"No match >= 2 at pos {i} -> emit literal '{text[i]}'.", text, i, [("Window", text[Math.Max(0, i - 12)..i])], [.. tokens]));
                i++;
            }
        }
        steps.Add(new CompressionStep(s++, "LZ77 Complete", $"Emitted {tokens.Count} tokens for {text.Length} chars.", text, text.Length, [("Tokens", tokens.Count.ToString())], [.. tokens]));
        return steps;
    }

    private static IReadOnlyList<CompressionStep> RunBwt(string text)
    {
        var steps = new List<CompressionStep>();
        string sText = text.Length > 10 ? text[..10] : text;
        var rotations = Enumerable.Range(0, sText.Length)
            .Select(i => sText[i..] + sText[..i])
            .ToList();

        steps.Add(new CompressionStep(0, "Generate Rotations", $"Created {rotations.Count} cyclic rotations of \"{sText}\".", sText, 0, rotations.Take(6).Select((r, idx) => ($"R{idx}", r)).ToList(), []));
        var sorted = rotations.OrderBy(r => r, StringComparer.Ordinal).ToList();
        int origIdx = sorted.IndexOf(sText);
        string lastCol = new string(sorted.Select(r => r[^1]).ToArray());
        steps.Add(new CompressionStep(1, "Lexicographic Sort", $"Sorted rotations; original row is index {origIdx}.", sText, sText.Length / 2, sorted.Take(6).Select((r, idx) => ($"S{idx}", r)).ToList(), []));
        steps.Add(new CompressionStep(2, "Extract Last Column", $"BWT(\"{sText}\") = \"{lastCol}\" (index {origIdx}).", sText, sText.Length, [("BWT Output", lastCol), ("Primary Index", origIdx.ToString())], [lastCol]));
        return steps;
    }

    private static IReadOnlyList<CompressionStep> RunHuffman(string text)
    {
        var steps = new List<CompressionStep>();
        var freqs = text.GroupBy(c => c).OrderBy(g => g.Count()).ThenBy(g => g.Key)
            .Select(g => (Sym: g.Key.ToString(), Freq: g.Count(), Code: "")).ToList();

        steps.Add(new CompressionStep(0, "Count Frequencies", $"Counted {freqs.Count} unique symbols in \"{text}\".", text, 0, freqs.Take(7).Select(f => ($"'{f.Sym}'", $"freq={f.Freq}")).ToList(), []));

        // Assign prefix codes by frequency rank for clear interactive display
        var ranked = freqs.OrderByDescending(f => f.Freq).ThenBy(f => f.Sym).ToList();
        var codes = new Dictionary<string, string>();
        for (int i = 0; i < ranked.Count; i++)
        {
            string code = i == ranked.Count - 1 && i > 0 ? new string('1', i) : new string('1', i) + "0";
            codes[ranked[i].Sym] = code;
        }

        var rows = ranked.Take(7).Select(r => ($"'{r.Sym}' ({r.Freq})", codes[r.Sym])).ToList();
        int rawBits = text.Length * 8;
        int encBits = text.Sum(c => codes[c.ToString()].Length);
        var bitTokens = text.Take(10).Select(c => codes[c.ToString()]).ToList();

        steps.Add(new CompressionStep(1, "Assign Prefix Codes", "Higher-frequency symbols receive shorter bitstrings.", text, text.Length / 2, rows, bitTokens));
        steps.Add(new CompressionStep(2, "Huffman Complete", $"Raw ASCII: {rawBits} bits -> Huffman: {encBits} bits ({100 - encBits * 100 / Math.Max(1, rawBits)}% saved).", text, text.Length, rows, bitTokens));
        return steps;
    }
}
