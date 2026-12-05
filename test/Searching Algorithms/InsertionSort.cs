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
    public class InsertionSort
    {
        /*
         PROBLEM:
         Sort an array using Insertion Sort.

         INPUT:
         [5, 3, 4, 1, 2]

         OUTPUT:
         [1, 2, 3, 4, 5]

         APPROACH:
         1. Consider the first element already sorted.
         2. Select the next element as the key.
         3. Compare the key with elements before it.
         4. Shift larger elements one position to the right.
         5. Insert the key into its correct position.
         6. Repeat until all elements are processed.

         DRY RUN:
         Initial: [5, 3, 4, 1, 2]

         Insert 3: [3, 5, 4, 1, 2]
         Insert 4: [3, 4, 5, 1, 2]
         Insert 1: [1, 3, 4, 5, 2]
         Insert 2: [1, 2, 3, 4, 5]

         RESULT: [1, 2, 3, 4, 5]

         TIME COMPLEXITY:
         Best Case: O(n)
         Average Case: O(n^2)
         Worst Case: O(n^2)

         SPACE COMPLEXITY: O(1)

         INTERVIEW QUESTION:
         When is Insertion Sort useful?
         It is useful for small or nearly sorted arrays.
        */

        public static void Solve()
        {
            int[] numbers = { 5, 3, 4, 1, 2 };

            for (int i = 1; i < numbers.Length; i++)
            {
                int key = numbers[i];

                int j = i - 1;

                while (j >= 0 && numbers[j] > key)
                {
                    numbers[j + 1] = numbers[j];

                    j--;
                }

                numbers[j + 1] = key;
            }

            Console.WriteLine(string.Join(", ", numbers));
        }
    }
}
