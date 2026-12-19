namespace AlgoSimCore;

public sealed record OptimizationStep(
    int StepNumber,
    string Title,
    string Detail,
    double X,
    double Fx,
    double BestX,
    double BestFx,
    IReadOnlyList<(double X, double Y)> Trail);

public static class OptimizationEngine
{
    public static double Eval(double x) => 0.12 * (x - 4.0) * (x - 4.0) + 0.9 * Math.Sin(2.1 * x) + 1.1;
    public static double Grad(double x) => 0.24 * (x - 4.0) + 1.89 * Math.Cos(2.1 * x);

    public static IReadOnlyList<OptimizationStep> Run(string algoSlug, double startX, double stepSize)
    {
        var steps = new List<OptimizationStep>();
        var trail = new List<(double X, double Y)>();
        double x = Math.Clamp(startX, 0.5, 9.5);
        double fx = Eval(x);
        double bestX = x, bestFx = fx;
        trail.Add((x, fx));

        steps.Add(new OptimizationStep(0, "Initialize", $"Start at x = {x:0.00}, f(x) = {fx:0.00}.", x, fx, bestX, bestFx, [.. trail]));

        bool isAnnealing = algoSlug.Contains("anneal", StringComparison.OrdinalIgnoreCase)
            || algoSlug.Contains("genetic", StringComparison.OrdinalIgnoreCase)
            || algoSlug.Contains("swarm", StringComparison.OrdinalIgnoreCase)
            || algoSlug.Contains("colony", StringComparison.OrdinalIgnoreCase);

        var rng = new Random(42);
        for (int iter = 1; iter <= 12; iter++)
        {
            double nextX;
            if (isAnnealing)
            {
                double temp = 1.5 * Math.Pow(0.82, iter);
                double cand = Math.Clamp(x + (rng.NextDouble() * 2 - 1) * (1.2 + stepSize), 0.5, 9.5);
                double fc = Eval(cand);
                if (fc < fx || rng.NextDouble() < Math.Exp(-(fc - fx) / Math.Max(0.05, temp)))
                    nextX = cand;
                else
                    nextX = x;
            }
            else
            {
                double g = Grad(x);
                nextX = Math.Clamp(x - stepSize * g, 0.5, 9.5);
            }

            x = nextX;
            fx = Eval(x);
            if (fx < bestFx) { bestFx = fx; bestX = x; }
            trail.Add((x, fx));

            steps.Add(new OptimizationStep(
                iter,
                $"Iteration {iter}",
                $"x = {x:0.000}, f(x) = {fx:0.000} | best = ({bestX:0.00}, {bestFx:0.00}).",
                x, fx, bestX, bestFx, [.. trail]));
        }

        return steps;
    }
}

public sealed record NumericalStep(
    int StepNumber,
    string Title,
    string Detail,
    IReadOnlyList<(string Label, double Value, bool Highlight)> Bars,
    IReadOnlyList<(string Key, string Value)> Info);

public static class NumericalEngine
{
    public static IReadOnlyList<NumericalStep> Run(string algoSlug, int paramN)
    {
        int n = Math.Clamp(paramN, 4, 24);
        if (algoSlug.Contains("sieve", StringComparison.OrdinalIgnoreCase) || algoSlug.Contains("prime", StringComparison.OrdinalIgnoreCase))
            return RunSieve(n);
        if (algoSlug.Contains("euclid", StringComparison.OrdinalIgnoreCase) || algoSlug.Contains("gcd", StringComparison.OrdinalIgnoreCase))
            return RunGcd(n * 7 + 12, n * 3 + 5);
        return RunSpectrumOrIterative(algoSlug, n);
    }

    private static IReadOnlyList<NumericalStep> RunSieve(int n)
    {
        var steps = new List<NumericalStep>();
        var isPrime = Enumerable.Repeat(true, n + 1).ToArray();
        isPrime[0] = isPrime[1] = false;
        int s = 0;

        for (int p = 2; p * p <= n; p++)
        {
            if (!isPrime[p]) continue;
            for (int m = p * p; m <= n; m += p) isPrime[m] = false;
            var bars = Enumerable.Range(2, n - 1).Select(k => (k.ToString(), isPrime[k] ? (double)k : 1.0, isPrime[k])).ToList();
            int count = isPrime.Count(x => x);
            steps.Add(new NumericalStep(s++, $"Cross multiples of {p}", $"Marked multiples of {p} composite. {count} primes remaining <= {n}.", bars, [("Prime p", p.ToString()), ("Primes Found", count.ToString())]));
        }
        if (steps.Count == 0)
        {
            var bars = Enumerable.Range(2, n - 1).Select(k => (k.ToString(), isPrime[k] ? (double)k : 1.0, isPrime[k])).ToList();
            steps.Add(new NumericalStep(0, "Sieve Complete", $"Found {isPrime.Count(x => x)} primes <= {n}.", bars, [("Limit N", n.ToString())]));
        }
        return steps;
    }

    private static IReadOnlyList<NumericalStep> RunGcd(int a, int b)
    {
        var steps = new List<NumericalStep>();
        int s = 0;
        while (b != 0)
        {
            int r = a % b;
            steps.Add(new NumericalStep(s++, $"Step: {a} mod {b} = {r}", $"gcd({a}, {b}) -> gcd({b}, {r}).", [("a", a, true), ("b", b, true), ("a mod b", r, false)], [("a", a.ToString()), ("b", b.ToString()), ("remainder", r.ToString())]));
            a = b;
            b = r;
        }
        steps.Add(new NumericalStep(s, $"GCD = {a}", $"b reached 0, so GCD is {a}.", [("GCD", a, true)], [("Result", a.ToString())]));
        return steps;
    }

    private static IReadOnlyList<NumericalStep> RunSpectrumOrIterative(string slug, int n)
    {
        var steps = new List<NumericalStep>();
        for (int stage = 0; stage < 5; stage++)
        {
            var bars = Enumerable.Range(0, Math.Min(n, 10)).Select(k =>
            {
                double val = stage == 0
                    ? Math.Abs(Math.Sin(0.7 * k + 0.3)) * 10 + 1
                    : (k == 1 || k == 3 ? 8.5 + stage * 0.4 : Math.Max(0.5, 4.0 - stage * 0.7));
                return ($"k{k}", Math.Round(val, 1), k == 1 || k == 3);
            }).ToList();

            steps.Add(new NumericalStep(
                stage,
                $"Stage {stage + 1}/5",
                stage == 4 ? $"Converged / transformed across {bars.Count} bins." : $"Refining numerical approximation (iteration {stage + 1}).",
                bars,
                [("Algorithm", slug), ("Samples / N", n.ToString())]));
        }
        return steps;
    }
}
