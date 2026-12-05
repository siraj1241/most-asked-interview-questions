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
    public class BinarySearch
    {
        /*
         PROBLEM:
         Find the index of a target element using Binary Search.

         INPUT:
         numbers = [10, 20, 30, 40, 50, 60, 70]
         target = 50

         OUTPUT:
         Element found at index 4.

         APPROACH:
         1. Binary Search requires a sorted array.
         2. Initialize left = 0.
         3. Initialize right = last array index.
         4. Calculate middle index.
         5. If middle element equals target, return its index.
         6. If target is smaller, search the left half.
         7. If target is greater, search the right half.
         8. Repeat until left becomes greater than right.

         DRY RUN:
         Array: [10, 20, 30, 40, 50, 60, 70]
         Target: 50

         left = 0, right = 6
         middle = 3 -> value = 40

         50 > 40
         Search right half.

         left = 4, right = 6
         middle = 5 -> value = 60

         50 < 60
         Search left half.

         left = 4, right = 4
         middle = 4 -> value = 50

         RESULT: Index 4

         TIME COMPLEXITY:
         Best Case: O(1)
         Average Case: O(log n)
         Worst Case: O(log n)

         SPACE COMPLEXITY: O(1)

         INTERVIEW QUESTION:
         Why is Binary Search faster than Linear Search?
         Binary Search eliminates half of the remaining
         search space after each comparison.

         IMPORTANT:
         The array must be sorted before applying Binary Search.
        */

        public static void Solve()
        {
            int[] numbers = { 10, 20, 30, 40, 50, 60, 70 };

            int target = 50;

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
                else if (target < numbers[middle])
                {
                    right = middle - 1;
                }
                else
                {
                    left = middle + 1;
                }
            }

            if (result != -1)
            {
                Console.WriteLine("Element found at index: " + result);
            }
            else
            {
                Console.WriteLine("Element not found.");
            }
        }
    }
}
