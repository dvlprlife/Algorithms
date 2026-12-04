using System;

namespace MS
{
    // Merge sort: a divide-and-conquer sort that splits the array in half, sorts each
    // half recursively and then merges the two sorted halves.
    // Runs in O(n log n) time in every case and needs O(n) extra space for merging.
    class MergeSortAlgorithm
{
    // Sorts input[low..high] (both bounds inclusive) in ascending order.
    public static void MergeSort(int[] input, int low, int high)
    {
        // A range of zero or one element is already sorted.
        if (low < high)
        {
            // Midpoint of the range. Written this way to avoid the integer overflow
            // that (low + high) / 2 could cause on very large arrays.
            int middle = low + ((high - low) / 2);
            // Sort the left half, then the right half, then merge them.
            MergeSort(input, low, middle);
            MergeSort(input, middle + 1, high);
            Merge(input, low, middle, high);
        }
    }

    // Sorts the whole array in ascending order.
    public static void MergeSort(int[] input)
    {
        MergeSort(input, 0, input.Length - 1);
    }

    // Merges the two adjacent sorted ranges input[low..middle] and
    // input[middle + 1..high] into a single sorted range input[low..high].
    private static void Merge(int[] input, int low, int middle, int high)
    {
        // Next unmerged element of the left range.
        int left = low;
        // Next unmerged element of the right range.
        int right = middle + 1;
        // Temporary buffer that receives the merged result.
        int[] tmp = new int[(high - low) + 1];
        int tmpIndex = 0;

        // While both ranges have elements left, copy the smaller of the two front
        // elements to the buffer. On a tie the element from the left range is taken
        // first, so equal elements keep their original order (a stable merge).
        while ((left <= middle) && (right <= high))
        {
            if (input[left] <= input[right])
            {
                tmp[tmpIndex] = input[left];
                left = left + 1;
            }
            else
            {
                tmp[tmpIndex] = input[right];
                right = right + 1;
            }
            tmpIndex = tmpIndex + 1;
        }

        // Copy whatever remains of the left range.
        if (left <= middle)
        {
            while (left <= middle)
            {
                tmp[tmpIndex] = input[left];
                left = left + 1;
                tmpIndex = tmpIndex + 1;
            }
        }

        // Copy whatever remains of the right range.
        if (right <= high)
        {
            while (right <= high)
            {
                tmp[tmpIndex] = input[right];
                right = right + 1;
                tmpIndex = tmpIndex + 1;
            }
        }

        // Copy the merged result back into the original array.
        for (int i = 0; i < tmp.Length; i++)
        {
            input[low + i] = tmp[i];
        }
    }
}
}