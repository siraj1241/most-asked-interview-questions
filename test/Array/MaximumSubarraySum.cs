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

namespace DSAInterview.Arrays
{
    public class MaximumSubarraySum
    {
        /*
         PROBLEM:
         Find the maximum sum of a contiguous subarray.

         INPUT:
         [-2, 1, -3, 4, -1, 2, 1, -5, 4]

         OUTPUT:
         6

         MAXIMUM SUBARRAY:
         [4, -1, 2, 1]

         APPROACH:
         1. Initialize currentSum and maxSum with the first element.
         2. Traverse the array starting from index 1.
         3. Decide whether to:
              a. Start a new subarray from the current element.
              b. Extend the existing subarray.
         4. Update currentSum with the larger option.
         5. Update maxSum if currentSum is greater.
         6. Return maxSum.

         DRY RUN:
         Array: [-2, 1, -3, 4, -1, 2, 1, -5, 4]

         Start:
         currentSum = -2
         maxSum = -2

         Read 1:
         currentSum = 1
         maxSum = 1

         Read -3:
         currentSum = -2
         maxSum = 1

         Read 4:
         currentSum = 4
         maxSum = 4

         Read -1:
         currentSum = 3
         maxSum = 4

         Read 2:
         currentSum = 5
         maxSum = 5

         Read 1:
         currentSum = 6
         maxSum = 6

         Read -5:
         currentSum = 1
         maxSum = 6

         Read 4:
         currentSum = 5
         maxSum = 6

         RESULT: 6

         TIME COMPLEXITY: O(n)
         SPACE COMPLEXITY: O(1)

         INTERVIEW QUESTION:
         What if all numbers are negative?
         Initializing both sums with the first element
         ensures that the largest negative number is returned.
        */

        public static void Solve()
        {
            int[] numbers = { -2, 1, -3, 4, -1, 2, 1, -5, 4 };

            int currentSum = numbers[0];
            int maxSum = numbers[0];

            for (int i = 1; i < numbers.Length; i++)
            {
                currentSum = Math.Max(
                    numbers[i],
                    currentSum + numbers[i]
                );

                maxSum = Math.Max(maxSum, currentSum);
            }

            Console.WriteLine("Maximum Subarray Sum: " + maxSum);
        }
    }
}
