namespace AlgoSimCore;

public static class SortingFamilyEngine
{
    public static IReadOnlyList<SortStep> Run(string algoSlug, int[] input) => algoSlug switch
    {
        "insertion-sort" => SortingEngine.RunInsertionSort(input),
        "bubble-sort" or "cocktail-shaker-sort" or "comb-sort" or "gnome-sort" or "odd-even-sort" => RunBubbleSort(input),
        "selection-sort" or "pancake-sorting" => RunSelectionSort(input),
        "merge-sort" or "timsort" => RunMergeSort(input),
        "heapsort" or "smoothsort" => RunHeapsort(input),
        _ => SortingEngine.RunQuicksort(input)
    };

    private static IReadOnlyList<SortStep> RunBubbleSort(int[] input)
    {
        var arr = (int[])input.Clone();
        var steps = new List<SortStep>();
        int cmp = 0, swp = 0, s = 0;

        void Rec(string t, string d, int sortedFrom, int? i1 = null, int? i2 = null, bool isSwap = false)
        {
            var st = new SortBarState[arr.Length];
            for (int k = 0; k < arr.Length; k++)
            {
                if (k >= sortedFrom) st[k] = SortBarState.Sorted;
                else if (isSwap && (k == i1 || k == i2)) st[k] = SortBarState.Swap;
                else if (k == i1 || k == i2) st[k] = SortBarState.Compare;
                else st[k] = SortBarState.ActiveRange;
            }
            steps.Add(new SortStep(s++, t, d, (int[])arr.Clone(), st, i1, i2, cmp, swp));
        }

        Rec("Initial Array", $"Starting Bubble Sort on {arr.Length} elements.", arr.Length);
        for (int end = arr.Length - 1; end > 0; end--)
        {
            bool swapped = false;
            for (int j = 0; j < end; j++)
            {
                cmp++;
                Rec($"Compare [{j}] & [{j + 1}]", $"Check {arr[j]} > {arr[j + 1]}.", end + 1, j, j + 1);
                if (arr[j] > arr[j + 1])
                {
                    (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]);
                    swp++;
                    swapped = true;
                    Rec($"Swap [{j}] <-> [{j + 1}]", $"Swapped {arr[j + 1]} and {arr[j]}.", end + 1, j, j + 1, true);
                }
            }
            if (!swapped) break;
        }
        Rec("Sorted!", $"Completed with {cmp} comparisons and {swp} swaps.", 0);
        return steps;
    }

    private static IReadOnlyList<SortStep> RunSelectionSort(int[] input)
    {
        var arr = (int[])input.Clone();
        var steps = new List<SortStep>();
        int cmp = 0, swp = 0, s = 0;

        void Rec(string t, string d, int sortedCount, int? minIdx = null, int? scanIdx = null, bool isSwap = false)
        {
            var st = new SortBarState[arr.Length];
            for (int k = 0; k < arr.Length; k++)
            {
                if (k < sortedCount) st[k] = SortBarState.Sorted;
                else if (isSwap && (k == minIdx || k == scanIdx)) st[k] = SortBarState.Swap;
                else if (k == minIdx) st[k] = SortBarState.Pivot;
                else if (k == scanIdx) st[k] = SortBarState.Compare;
                else st[k] = SortBarState.ActiveRange;
            }
            steps.Add(new SortStep(s++, t, d, (int[])arr.Clone(), st, minIdx, scanIdx, cmp, swp));
        }

        Rec("Initial Array", $"Starting Selection Sort on {arr.Length} elements.", 0);
        for (int i = 0; i < arr.Length - 1; i++)
        {
            int min = i;
            for (int j = i + 1; j < arr.Length; j++)
            {
                cmp++;
                if (arr[j] < arr[min]) min = j;
            }
            Rec($"Found min {arr[min]} at [{min}]", $"Minimum in [{i}..{arr.Length - 1}] is {arr[min]}.", i, min, i);
            if (min != i)
            {
                (arr[i], arr[min]) = (arr[min], arr[i]);
                swp++;
                Rec($"Place {arr[i]} at [{i}]", $"Swapped [{i}] and [{min}].", i + 1, i, min, true);
            }
        }
        Rec("Sorted!", $"Completed with {cmp} comparisons and {swp} swaps.", arr.Length);
        return steps;
    }

    private static IReadOnlyList<SortStep> RunMergeSort(int[] input)
    {
        var arr = (int[])input.Clone();
        var steps = new List<SortStep>();
        int cmp = 0, writes = 0, s = 0;

        void Rec(string t, string d, int l, int r, int? idx = null, bool allSorted = false)
        {
            var st = new SortBarState[arr.Length];
            for (int k = 0; k < arr.Length; k++)
            {
                if (allSorted) st[k] = SortBarState.Sorted;
                else if (k == idx) st[k] = SortBarState.Swap;
                else if (k >= l && k <= r) st[k] = SortBarState.ActiveRange;
                else st[k] = SortBarState.Default;
            }
            steps.Add(new SortStep(s++, t, d, (int[])arr.Clone(), st, l, r, cmp, writes));
        }

        Rec("Initial Array", $"Starting Merge Sort on {arr.Length} elements.", 0, arr.Length - 1);

        void Sort(int l, int r)
        {
            if (l >= r) return;
            int m = l + (r - l) / 2;
            Sort(l, m);
            Sort(m + 1, r);

            var tmp = new int[r - l + 1];
            int i = l, j = m + 1, k = 0;
            while (i <= m && j <= r)
            {
                cmp++;
                tmp[k++] = arr[i] <= arr[j] ? arr[i++] : arr[j++];
            }
            while (i <= m) tmp[k++] = arr[i++];
            while (j <= r) tmp[k++] = arr[j++];

            for (int p = 0; p < tmp.Length; p++)
            {
                arr[l + p] = tmp[p];
                writes++;
            }
            Rec($"Merged [{l}..{r}]", $"Merged [{l}..{m}] and [{m + 1}..{r}] in sorted order.", l, r);
        }

        Sort(0, arr.Length - 1);
        Rec("Sorted!", $"Merge Sort finished with {cmp} comparisons and {writes} writes.", 0, arr.Length - 1, allSorted: true);
        return steps;
    }

    private static IReadOnlyList<SortStep> RunHeapsort(int[] input)
    {
        var arr = (int[])input.Clone();
        var steps = new List<SortStep>();
        int cmp = 0, swp = 0, s = 0;

        void Rec(string t, string d, int heapSize, int? a = null, int? b = null, bool isSwap = false)
        {
            var st = new SortBarState[arr.Length];
            for (int k = 0; k < arr.Length; k++)
            {
                if (k >= heapSize) st[k] = SortBarState.Sorted;
                else if (isSwap && (k == a || k == b)) st[k] = SortBarState.Swap;
                else if (k == 0) st[k] = SortBarState.Pivot;
                else if (k == a || k == b) st[k] = SortBarState.Compare;
                else st[k] = SortBarState.ActiveRange;
            }
            steps.Add(new SortStep(s++, t, d, (int[])arr.Clone(), st, a, b, cmp, swp));
        }

        void Heapify(int n, int i)
        {
            int largest = i, l = 2 * i + 1, r = 2 * i + 2;
            if (l < n) { cmp++; if (arr[l] > arr[largest]) largest = l; }
            if (r < n) { cmp++; if (arr[r] > arr[largest]) largest = r; }
            if (largest != i)
            {
                (arr[i], arr[largest]) = (arr[largest], arr[i]);
                swp++;
                Heapify(n, largest);
            }
        }

        Rec("Initial Array", "Build max-heap bottom-up.", arr.Length);
        for (int i = arr.Length / 2 - 1; i >= 0; i--)
            Heapify(arr.Length, i);
        Rec("Max-Heap Built", $"Largest element {arr[0]} is at root [0].", arr.Length);

        for (int end = arr.Length - 1; end > 0; end--)
        {
            (arr[0], arr[end]) = (arr[end], arr[0]);
            swp++;
            Rec($"Extract max {arr[end]} -> [{end}]", $"Moved root to [{end}] and sift down heap[0..{end - 1}].", end, 0, end, true);
            Heapify(end, 0);
        }
        Rec("Sorted!", $"Heapsort finished with {cmp} comparisons and {swp} swaps.", 0);
        return steps;
    }
}
