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
    public class FirstOccurrence
    {
        /*
         PROBLEM:
         Find the first occurrence of a target element
         in a sorted array that may contain duplicates.

         INPUT:
         numbers = [10, 20, 20, 20, 30, 40]
         target = 20

         OUTPUT:
         Index 1

         APPROACH:
         1. Apply Binary Search.
         2. If the middle element is smaller than target,
            search the right half.
         3. If the middle element is greater than target,
            search the left half.
         4. If the middle element equals target:
            - Store its index as the answer.
            - Continue searching the left half.
         5. Return the stored index.

         DRY RUN:
         Array: [10, 20, 20, 20, 30, 40]
         Target: 20

         middle = 2 -> value = 20
         Answer = 2
         Continue left.

         middle = 0 -> value = 10
         Search right.

         middle = 1 -> value = 20
         Answer = 1
         Continue left.

         RESULT: Index 1

         TIME COMPLEXITY: O(log n)
         SPACE COMPLEXITY: O(1)

         INTERVIEW QUESTION:
         Why continue searching after finding the target?
         Because an earlier occurrence may exist.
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

                    right = middle - 1;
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

            Console.WriteLine("First Occurrence Index: " + result);
        }
    }
}
