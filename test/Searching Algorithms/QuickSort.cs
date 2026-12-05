/*
 * ============================================================
 *  Target Experience : 2 Years
 *  Prepared by       : Shaik Siraj
 *  Designation       : Software Engineer
 *  Role              : Full Stack .NET Developer
 *  Repository        : most-asked-interview-questions
 * ============================================================
 */


using System;

namespace DSAInterview.Sorting
{
    public class QuickSort
    {
        /*
         PROBLEM:
         Sort an array using Quick Sort.

         INPUT:
         [10, 7, 8, 9, 1, 5]

         OUTPUT:
         [1, 5, 7, 8, 9, 10]

         APPROACH:
         Quick Sort also uses Divide and Conquer.

         1. Select a pivot element.
         2. Partition the array so smaller elements are
            placed before the pivot and larger elements after it.
         3. Place the pivot in its correct sorted position.
         4. Recursively sort the left and right partitions.

         DRY RUN:
         Original: [10, 7, 8, 9, 1, 5]

         Pivot = 5

         After partition:
         [1, 5, 8, 9, 10, 7]

         Sort right partition:
         [8, 9, 10, 7]

         Final:
         [1, 5, 7, 8, 9, 10]

         TIME COMPLEXITY:
         Average: O(n log n)
         Worst: O(n^2)

         SPACE COMPLEXITY:
         Average recursion stack: O(log n)
         Worst recursion stack: O(n)

         INTERVIEW QUESTION:
         What is a pivot?
         A pivot is the element used to partition the array.
        */

        private static int Partition(
            int[] numbers,
            int low,
            int high)
        {
            int pivot = numbers[high];

            int i = low - 1;

            for (int j = low; j < high; j++)
            {
                if (numbers[j] <= pivot)
                {
                    i++;

                    int temp = numbers[i];
                    numbers[i] = numbers[j];
                    numbers[j] = temp;
                }
            }

            int pivotTemp = numbers[i + 1];

            numbers[i + 1] = numbers[high];

            numbers[high] = pivotTemp;

            return i + 1;
        }

        private static void Sort(
            int[] numbers,
            int low,
            int high)
        {
            if (low < high)
            {
                int pivotIndex = Partition(numbers, low, high);

                Sort(numbers, low, pivotIndex - 1);

                Sort(numbers, pivotIndex + 1, high);
            }
        }

        public static void Solve()
        {
            int[] numbers = { 10, 7, 8, 9, 1, 5 };

            Sort(numbers, 0, numbers.Length - 1);

            Console.WriteLine(string.Join(", ", numbers));
        }
    }
}
