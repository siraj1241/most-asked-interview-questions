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
    public class SearchRotatedArray
    {
        /*
         PROBLEM:
         Search for a target in a rotated sorted array
         containing distinct elements.

         INPUT:
         numbers = [40, 50, 60, 70, 10, 20, 30]
         target = 20

         OUTPUT:
         Index 5

         APPROACH:
         1. Initialize left and right pointers.
         2. Calculate the middle index.
         3. If the middle element equals target, return it.
         4. Identify which half is sorted.
         5. Check whether target belongs to that sorted half.
         6. Continue searching in the appropriate half.
         7. Return -1 if not found.

         DRY RUN:
         Array: [40, 50, 60, 70, 10, 20, 30]
         Target: 20

         left = 0, right = 6
         middle = 3 -> 70

         Left half is sorted.
         Target 20 is not in the left half.
         Search right.

         left = 4, right = 6
         middle = 5 -> 20

         RESULT: Index 5

         TIME COMPLEXITY: O(log n)
         SPACE COMPLEXITY: O(1)

         INTERVIEW QUESTION:
         Can this algorithm handle duplicate values?
         This implementation assumes all elements are distinct.
         Duplicates can require additional checks and may
         reduce worst-case time complexity to O(n).
        */

        public static void Solve()
        {
            int[] numbers = { 40, 50, 60, 70, 10, 20, 30 };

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
                    break;
                }

                // Check whether the left half is sorted.
                if (numbers[left] <= numbers[middle])
                {
                    if (target >= numbers[left] &&
                        target < numbers[middle])
                    {
                        right = middle - 1;
                    }
                    else
                    {
                        left = middle + 1;
                    }
                }
                // Otherwise, the right half is sorted.
                else
                {
                    if (target > numbers[middle] &&
                        target <= numbers[right])
                    {
                        left = middle + 1;
                    }
                    else
                    {
                        right = middle - 1;
                    }
                }
            }

            Console.WriteLine("Target Index: " + result);
        }
    }
}
