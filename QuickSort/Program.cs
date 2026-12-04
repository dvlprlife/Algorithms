using System;

namespace QuickSort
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

            // Show the unsorted array and the start time.
            WriteArray(thearray);
            WriteTime();


            // Sort the array in place.
            QuickSort.QuickSorter.QuickSort(thearray);

            // Show the end time and the sorted array.
            WriteTime();
            WriteArray(thearray);
        }
    }
}
