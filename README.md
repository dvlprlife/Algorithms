<img src="http://www.dvlpr-life.com/images/IMG_3654.png" align="right">

# Algorithms

Simple samples and libraries for consuming free APIs.

List of Algorithms
=================
1. [BubbleSort](BubbleSort/Program.cs)

   A simple comparison sort that repeatedly walks through the array and swaps
   neighbouring elements that are out of order. Each pass "bubbles" the largest
   remaining value to the end, so every pass can stop one element earlier, and
   the sort finishes as soon as a pass makes no swaps.

   - Time: O(n^2) in the average and worst case, O(n) when the array is already
     sorted
   - Extra space: O(1), sorts in place
   - Stable: yes
   - Easy to understand, but only practical for small arrays

2. [MergeSort](MergeSort/MergeSortAlgorithm.cs)

   A divide-and-conquer sort. The array is split in half, each half is sorted
   recursively, and the two sorted halves are merged into a temporary buffer that
   is then copied back into the array.

   - Time: O(n log n) in the best, average and worst case
   - Extra space: O(n) for the merge buffer
   - Stable: yes
   - Predictable performance regardless of the input order

3. [QuickSort](QuickSort/qs.cs)

   A divide-and-conquer sort. A pivot is chosen (here the median of the first,
   middle and last elements of the range), the range is partitioned so that
   values less than or equal to the pivot come before it and larger values come
   after it (the Lomuto partition scheme), and the two partitions are then sorted
   recursively.

   - Time: O(n log n) on average, including already sorted input; O(n^2) in the
     worst case (for example an array with many equal values)
   - Extra space: O(log n) of recursion stack, because only the smaller partition
     is sorted recursively
   - Stable: no
   - Usually the fastest of the three in practice on random data

Each algorithm is a .NET console project that fills an array of random length
with random integers, then prints the array and the time before and after
sorting it. Run one with `dotnet run --project <folder>`, for example
`dotnet run --project QuickSort`.

