namespace AlgoSimCore;

public enum SortBarState
{
    Default,
    ActiveRange,
    Compare,
    Swap,
    Pivot,
    Sorted
}

public sealed record SortStep(
    int StepNumber,
    string Title,
    string Detail,
    int[] Values,
    SortBarState[] States,
    int? PointerI,
    int? PointerJ,
    int Comparisons,
    int Swaps);

public static class SortingEngine
{
    public static int[] DefaultArray { get; } = [38, 14, 52, 9, 44, 27, 61, 19, 33];

    public static IReadOnlyList<SortStep> RunQuicksort(int[] input)
    {
        var arr = (int[])input.Clone();
        var steps = new List<SortStep>();
        var sortedSet = new HashSet<int>();
        int comparisons = 0;
        int swaps = 0;
        int stepNum = 0;

        void Record(
            string title,
            string detail,
            int rangeL = -1,
            int rangeR = -1,
            int? pivotIdx = null,
            int? ptrI = null,
            int? ptrJ = null,
            bool isSwap = false)
        {
            var states = new SortBarState[arr.Length];
            for (int k = 0; k < arr.Length; k++)
            {
                if (sortedSet.Contains(k))
                    states[k] = SortBarState.Sorted;
                else if (isSwap && (k == ptrI || k == ptrJ))
                    states[k] = SortBarState.Swap;
                else if (k == pivotIdx)
                    states[k] = SortBarState.Pivot;
                else if (k == ptrI || k == ptrJ)
                    states[k] = SortBarState.Compare;
                else if (k >= rangeL && k <= rangeR)
                    states[k] = SortBarState.ActiveRange;
                else
                    states[k] = SortBarState.Default;
            }

            steps.Add(new SortStep(
                stepNum++,
                title,
                detail,
                (int[])arr.Clone(),
                states,
                ptrI,
                ptrJ,
                comparisons,
                swaps));
        }

        Record("Initial Array", $"Starting Quicksort (Hoare partition) on {arr.Length} elements.", 0, arr.Length - 1);

        void Sort(int left, int right)
        {
            if (left >= right)
            {
                if (left == right && left >= 0 && left < arr.Length)
                    sortedSet.Add(left);
                return;
            }

            int mid = left + (right - left) / 2;
            int pivot = arr[mid];
            Record($"Choose Pivot = {pivot}", $"Subarray [{left}..{right}]: pivot = A[{mid}] = {pivot}.", left, right, pivotIdx: mid);

            int i = left - 1;
            int j = right + 1;
            while (true)
            {
                do
                {
                    i++;
                    comparisons++;
                } while (arr[i] < pivot);

                do
                {
                    j--;
                    comparisons++;
                } while (arr[j] > pivot);

                if (i >= j)
                {
                    Record($"Partition Split at j = {j}", $"Pointers crossed (i={i}, j={j}). Recurse on [{left}..{j}] and [{j + 1}..{right}].", left, right, ptrI: i, ptrJ: j);
                    break;
                }

                Record($"Swap Candidate ({arr[i]}, {arr[j]})", $"A[{i}]={arr[i]} >= {pivot} and A[{j}]={arr[j]} <= {pivot}.", left, right, ptrI: i, ptrJ: j);
                (arr[i], arr[j]) = (arr[j], arr[i]);
                swaps++;
                Record($"Swapped A[{i}] <-> A[{j}]", $"Array now has {arr[i]} at [{i}] and {arr[j]} at [{j}].", left, right, ptrI: i, ptrJ: j, isSwap: true);
            }

            Sort(left, j);
            Sort(j + 1, right);
        }

        Sort(0, arr.Length - 1);
        for (int k = 0; k < arr.Length; k++)
            sortedSet.Add(k);

        Record("Sorted!", $"Quicksort finished with {comparisons} comparisons and {swaps} swaps.");
        return steps;
    }

    public static IReadOnlyList<SortStep> RunInsertionSort(int[] input)
    {
        var arr = (int[])input.Clone();
        var steps = new List<SortStep>();
        int comparisons = 0;
        int swaps = 0;
        int stepNum = 0;

        void Record(string title, string detail, int sortedUpTo, int? keyIdx = null, int? cmpIdx = null, bool isSwap = false)
        {
            var states = new SortBarState[arr.Length];
            for (int k = 0; k < arr.Length; k++)
            {
                if (isSwap && (k == keyIdx || k == cmpIdx))
                    states[k] = SortBarState.Swap;
                else if (k == keyIdx)
                    states[k] = SortBarState.Pivot;
                else if (k == cmpIdx)
                    states[k] = SortBarState.Compare;
                else if (k <= sortedUpTo)
                    states[k] = SortBarState.Sorted;
                else
                    states[k] = SortBarState.Default;
            }
            steps.Add(new SortStep(stepNum++, title, detail, (int[])arr.Clone(), states, keyIdx, cmpIdx, comparisons, swaps));
        }

        Record("Initial Array", $"A[0]={arr[0]} is trivially sorted.", 0);

        for (int i = 1; i < arr.Length; i++)
        {
            int key = arr[i];
            int j = i - 1;
            Record($"Pick key A[{i}] = {key}", $"Insert {key} into sorted prefix [0..{i - 1}].", i - 1, keyIdx: i);

            while (j >= 0)
            {
                comparisons++;
                if (arr[j] > key)
                {
                    (arr[j + 1], arr[j]) = (arr[j], arr[j + 1]);
                    swaps++;
                    Record($"Shift {arr[j + 1]} right", $"A[{j}]={arr[j + 1]} > {key}, shift into [{j + 1}].", i, keyIdx: j, cmpIdx: j + 1, isSwap: true);
                    j--;
                }
                else
                {
                    Record($"Place {key} at [{j + 1}]", $"A[{j}]={arr[j]} <= {key}. Prefix [0..{i}] is sorted.", i, keyIdx: j + 1);
                    break;
                }
            }
            if (j < 0)
                Record($"Place {key} at [0]", $"Reached start of array. Prefix [0..{i}] is sorted.", i, keyIdx: 0);
        }

        Record("Sorted!", $"Insertion Sort finished with {comparisons} comparisons and {swaps} shifts.", arr.Length - 1);
        return steps;
    }
}
