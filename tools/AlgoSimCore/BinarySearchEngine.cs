namespace AlgoSimCore;

public sealed record BinarySearchStep(
    int StepNumber,
    string Title,
    string Detail,
    int Left,
    int Right,
    int? Mid,
    bool Found,
    bool Exhausted);

public static class BinarySearchEngine
{
    public static int[] DefaultArray { get; } = [3, 8, 12, 17, 23, 29, 34, 41, 47, 55, 63];

    public static IReadOnlyList<BinarySearchStep> Run(int[] sorted, int target)
    {
        var steps = new List<BinarySearchStep>();
        int stepNum = 0;
        int left = 0;
        int right = sorted.Length - 1;

        steps.Add(new BinarySearchStep(
            stepNum++,
            "Initialize Search Interval",
            $"Target = {target}. Set left = 0, right = {right} ({sorted.Length} elements).",
            left, right, null, false, false));

        while (left <= right)
        {
            int mid = left + ((right - left) >> 1);
            int val = sorted[mid];

            steps.Add(new BinarySearchStep(
                stepNum++,
                $"Compute mid = {mid}",
                $"mid = {left} + (({right} - {left}) >> 1) = {mid}. Inspect A[{mid}] = {val}.",
                left, right, mid, false, false));

            if (val == target)
            {
                steps.Add(new BinarySearchStep(
                    stepNum++,
                    $"Found {target} at index {mid}!",
                    $"A[{mid}] == {target}. Return index {mid}.",
                    left, right, mid, true, false));
                return steps;
            }

            if (val < target)
            {
                int newLeft = mid + 1;
                steps.Add(new BinarySearchStep(
                    stepNum++,
                    $"A[{mid}] = {val} < {target}",
                    $"Discard left half [0..{mid}], set left = {newLeft}.",
                    newLeft, right, mid, false, false));
                left = newLeft;
            }
            else
            {
                int newRight = mid - 1;
                steps.Add(new BinarySearchStep(
                    stepNum++,
                    $"A[{mid}] = {val} > {target}",
                    $"Discard right half [{mid}..{sorted.Length - 1}], set right = {newRight}.",
                    left, newRight, mid, false, false));
                right = newRight;
            }
        }

        steps.Add(new BinarySearchStep(
            stepNum++,
            $"{target} Not Found",
            $"left ({left}) > right ({right}). Target {target} is not in the array (return -1).",
            left, right, null, false, true));

        return steps;
    }
}
