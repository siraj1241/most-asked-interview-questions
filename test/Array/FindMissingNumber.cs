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
    public class FindMissingNumber
    {
        /*
         PROBLEM:
         An array contains distinct numbers from 1 to n,
         but one number is missing. Find the missing number.

         INPUT:
         [1, 2, 4, 5]
         n = 5

         OUTPUT:
         3

         APPROACH:
         1. Calculate the expected sum of numbers from 1 to n.
         2. Formula: n * (n + 1) / 2.
         3. Calculate the actual sum of array elements.
         4. Subtract actual sum from expected sum.
         5. The difference is the missing number.

         DRY RUN:
         n = 5

         Expected sum = 5 * 6 / 2 = 15
         Actual sum = 1 + 2 + 4 + 5 = 12

         Missing number = 15 - 12 = 3

         TIME COMPLEXITY: O(n)
         SPACE COMPLEXITY: O(1)

         INTERVIEW QUESTION:
         What are the assumptions?
         The array must contain distinct numbers from 1 to n,
         with exactly one number missing.
        */

        public static void Solve()
        {
            int[] numbers = { 1, 2, 4, 5 };

            int n = 5;

            long expectedSum = (long)n * (n + 1) / 2;

            long actualSum = 0;

            foreach (int number in numbers)
            {
                actualSum += number;
            }

            long missingNumber = expectedSum - actualSum;

            Console.WriteLine("Missing Number: " + missingNumber);
        }
    }
}
