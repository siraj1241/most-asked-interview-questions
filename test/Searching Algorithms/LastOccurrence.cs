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

namespace DSAInterview.Searching
{
    public class LastOccurrence
    {
        /*
         PROBLEM:
         Find the last occurrence of a target element
         in a sorted array containing duplicates.

         INPUT:
         numbers = [10, 20, 20, 20, 30, 40]
         target = 20

         OUTPUT:
         Index 3

         APPROACH:
         1. Apply Binary Search.
         2. If the middle element equals target:
            - Store the index.
            - Continue searching the right half.
         3. If the target is greater, search right.
         4. Otherwise, search left.
         5. Return the last stored index.

         DRY RUN:
         Array: [10, 20, 20, 20, 30, 40]
         Target: 20

         middle = 2 -> value = 20
         Answer = 2
         Search right.

         middle = 4 -> value = 30
         Search left.

         middle = 3 -> value = 20
         Answer = 3

         RESULT: Index 3

         TIME COMPLEXITY: O(log n)
         SPACE COMPLEXITY: O(1)

         INTERVIEW QUESTION:
         How is this different from First Occurrence?
         First Occurrence searches left after a match.
         Last Occurrence searches right after a match.
        */

        public static void Solve()
        {
            int[] numbers = { 10, 20, 20, 20, 30, 40 };

            int target = 20;

            int left = 0;
            int right = numbers.Length - 1;

            int result = -1;

            while (left <= right)
            {
                int middle = left + (right - left) / 2;

                if (numbers[middle] == target)
                {
                    result = middle;

                    left = middle + 1;
                }
                else if (numbers[middle] < target)
                {
                    left = middle + 1;
                }
                else
                {
                    right = middle - 1;
                }
            }

            Console.WriteLine("Last Occurrence Index: " + result);
        }
    }
}
