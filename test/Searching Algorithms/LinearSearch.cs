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
    public class LinearSearch
    {
        /*
         PROBLEM:
         Find the index of a given target element in an array
         using Linear Search.

         INPUT:
         numbers = [10, 20, 30, 40, 50]
         target = 30

         OUTPUT:
         Element found at index 2.

         APPROACH:
         1. Start from the first element.
         2. Compare each element with the target.
         3. If the element matches, return its index.
         4. If no element matches, return -1.

         DRY RUN:
         Array: [10, 20, 30, 40, 50]
         Target: 30

         Index 0 -> 10 != 30
         Index 1 -> 20 != 30
         Index 2 -> 30 == 30

         RESULT: Index 2

         TIME COMPLEXITY:
         Best Case: O(1)
         Average Case: O(n)
         Worst Case: O(n)

         SPACE COMPLEXITY: O(1)

         INTERVIEW QUESTION:
         Does Linear Search require a sorted array?
         No. It works with both sorted and unsorted arrays.
        */

        public static void Solve()
        {
            int[] numbers = { 10, 20, 30, 40, 50 };

            int target = 30;

            int result = -1;

            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] == target)
                {
                    result = i;
                    break;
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
