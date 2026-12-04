namespace QuickSort {
    /* Quicksort: a divide-and-conquer sort that picks a pivot,
       partitions the array around it and then sorts the two
       partitions recursively.
       Runs in O(n log n) time on average and O(n^2) in the worst
       case (for example an array with many equal values). The
       pivot is the median of the first, middle and last elements,
       so sorted and reverse-sorted arrays are not a worst case.
       Sorts in place and is not stable. */
    class QuickSorter
    {
        // A utility function to swap two elements
        private static void swap(int[] arr, int a, int b)
        {
            int temp = arr[a];
            arr[a] = arr[b];
            arr[b] = temp;
        }

        /* This function picks the median of the first, middle and
           last elements as pivot, places the pivot element at its
           correct position in sorted array, and places all smaller
           (smaller than or equal to pivot) to left of pivot and all
           greater elements to right of pivot. Returns the final
           index of the pivot. This is the Lomuto partition scheme. */
        private static int partition(int[] arr, int low, int high)
        {
            int mid = low + ((high - low) / 2);

            // Median of three: put the smallest of the three at low,
            // then the smaller of the remaining two (the median) at high
            if (arr[mid] < arr[low])
                swap(arr, low, mid);
            if (arr[high] < arr[low])
                swap(arr, low, high);
            if (arr[mid] < arr[high])
                swap(arr, mid, high);

            int pivot = arr[high];    // pivot
            int i = (low - 1);  // Index of the last element known to be <= pivot

            for (int j = low; j <= high - 1; j++)
            {
                // If current element is smaller than or
                // equal to pivot
                if (arr[j] <= pivot)
                {
                    i++;    // grow the <= pivot region and swap the current element into it
                    swap(arr, i, j);
                }
            }
            // Move the pivot to its final position, just after the <= pivot region
            swap(arr, i + 1, high);
            return (i + 1);
        }

        // Sorts the whole array in ascending order
        public static void QuickSort(int[] a)
        {
            QuickSort(a, 0, a.Length - 1);
        }

        /* The main function that implements QuickSort
        input[] --> Array to be sorted,
        low  --> Starting index (inclusive),
        high  --> Ending index (inclusive) */
        public static void QuickSort(int[] input, int low, int high)
        {
            int pi;

            // A range of zero or one element is already sorted
            while (low < high)
            {
                /* pi is partitioning index, input[pi] is now
                at right place */
                pi = partition(input, low, high);

                // Separately sort elements before partition and
                // after partition. Recurse only into the smaller
                // side and loop on the larger one, which keeps the
                // recursion depth at O(log n) even in the worst case
                if (pi - low < high - pi)
                {
                    QuickSort(input, low, pi - 1);
                    low = pi + 1;
                }
                else
                {
                    QuickSort(input, pi + 1, high);
                    high = pi - 1;
                }
            }
        }
    }
}