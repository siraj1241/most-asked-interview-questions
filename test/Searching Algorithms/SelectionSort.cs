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
    public class SelectionSort
    {
        /*
         PROBLEM:
         Sort an integer array using Selection Sort.

         INPUT:
         [64, 25, 12, 22, 11]

         OUTPUT:
         [11, 12, 22, 25, 64]

         APPROACH:
         1. Assume the first unsorted element is the minimum.
         2. Search the remaining array for a smaller element.
         3. Store the index of the smallest element.
         4. Swap it with the first unsorted element.
         5. Repeat for the remaining unsorted section.

         DRY RUN:
         Initial: [64, 25, 12, 22, 11]

         Pass 1: [11, 25, 12, 22, 64]
         Pass 2: [11, 12, 25, 22, 64]
         Pass 3: [11, 12, 22, 25, 64]
         Pass 4: [11, 12, 22, 25, 64]

         RESULT: [11, 12, 22, 25, 64]

         TIME COMPLEXITY: O(n^2)
         SPACE COMPLEXITY: O(1)

         INTERVIEW QUESTION:
         How is Selection Sort different from Bubble Sort?
         Selection Sort selects the minimum element and
         performs one swap per pass.
         Bubble Sort repeatedly swaps adjacent elements.
        */

        public static void Solve()
        {
            int[] numbers = { 64, 25, 12, 22, 11 };

            for (int i = 0; i < numbers.Length - 1; i++)
            {
                int minIndex = i;

                for (int j = i + 1; j < numbers.Length; j++)
                {
                    if (numbers[j] < numbers[minIndex])
                    {
                        minIndex = j;
                    }
                }

                int temp = numbers[i];

                numbers[i] = numbers[minIndex];

                numbers[minIndex] = temp;
            }

            Console.WriteLine(string.Join(", ", numbers));
        }
    }
}
