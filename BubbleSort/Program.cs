using System;

//int[] thearray = new int[6] { 6, 9, 1, 4, 10, 3 };

namespace BubbleSort
{
    class Program
    {
        // Prints the current time; called before and after the sort to show how long it took.
        static void WriteTime()
        {
            Console.WriteLine(DateTime.Now.ToString("HH:mm:ss.fffff"));
        }

        // Prints the elements of the array on one line, separated by spaces.
        static void WriteArray(int[] thearray)
        {
            for (int i = 0; i < thearray.Length; i++)
            {
                Console.Write("{0} ", thearray[i]);
            }
            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            // Upper bound (exclusive) for both the array length and the element values.
            int size = 1000;

            Random rnd = new Random();
            // Pick a random array length between 0 and size - 1.
            int r = rnd.Next(size);

            // Fill the array with random values between 0 and size - 1.
            int[] thearray = new int[r];
            for (int i = 0; i < thearray.Length; i++)
            {
                thearray[i] = rnd.Next(size);
            }

            // Holds a value while two elements are swapped.
            int temp;

            // Show the unsorted array and the start time.
            WriteArray(thearray);
            WriteTime();

            // Set when a pass swaps at least one pair of elements.
            bool swapped;

            // Sort the array in place, in ascending order.
            // Each pass walks through the unsorted part of the array and swaps
            // neighbouring elements that are out of order, so the largest remaining
            // value "bubbles" up to the end. After pass i, the last i + 1 elements
            // are in their final positions.
            for (int i = 0; i < thearray.Length - 1; i++)
            {
                swapped = false;

                // The last i elements are already in place, so stop before them.
                for (int j = 0; j < thearray.Length - 1 - i; j++)
                {
                    // Swap neighbours that are out of order. Equal values are not
                    // swapped, which keeps the sort stable.
                    if (thearray[j] > thearray[j + 1])
                    {
                       temp = thearray[j];
                       thearray[j] = thearray[j + 1];
                       thearray[j + 1] = temp;
                       swapped = true;
                    }
                }

                // A pass without swaps means the array is already sorted.
                if (!swapped)
                {
                    break;
                }
            }

            // Show the end time and the sorted array.
            WriteTime();
            WriteArray(thearray);
        }
    }
}
