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
    public class BubbleSort
    {
        /*
         PROBLEM:
         Sort an integer array in ascending order
         using Bubble Sort without Array.Sort().

         INPUT:
         [5, 3, 8, 4, 2]

         OUTPUT:
         [2, 3, 4, 5, 8]

         APPROACH:
         1. Compare adjacent elements.
         2. If the left element is greater, swap them.
         3. Repeat for every element.
         4. After each pass, the largest unsorted element
            reaches its correct position at the end.
         5. Stop early if no swaps occur.

         DRY RUN:
         Initial: [5, 3, 8, 4, 2]

         Pass 1: [3, 5, 4, 2, 8]
         Pass 2: [3, 4, 2, 5, 8]
         Pass 3: [3, 2, 4, 5, 8]
         Pass 4: [2, 3, 4, 5, 8]

         RESULT: [2, 3, 4, 5, 8]

         TIME COMPLEXITY:
         Best Case: O(n) with early-exit optimization
         Average Case: O(n^2)
         Worst Case: O(n^2)

         SPACE COMPLEXITY: O(1)

         INTERVIEW QUESTION:
         Why is it called Bubble Sort?
         Because larger elements move towards the end
         through repeated adjacent swaps.
        */

        public static void Solve()
        {
            int[] numbers = { 5, 3, 8, 4, 2 };

            for (int i = 0; i < numbers.Length - 1; i++)
            {
                bool swapped = false;

                for (int j = 0; j < numbers.Length - 1 - i; j++)
                {
                    if (numbers[j] > numbers[j + 1])
                    {
                        int temp = numbers[j];

                        numbers[j] = numbers[j + 1];

                        numbers[j + 1] = temp;

                        swapped = true;
                    }
                }

                if (!swapped)
                {
                    break;
                }
            }

            Console.WriteLine(string.Join(", ", numbers));
        }
    }
}
