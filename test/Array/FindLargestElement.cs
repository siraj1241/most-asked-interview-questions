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
    public class FindLargestElement
    {
        /*
         PROBLEM:
         Find the largest element from the given integer array
         without using LINQ Max().

         INPUT:
         [10, 50, 20, 80, 30]

         OUTPUT:
         80

         APPROACH:
         1. Assume the first element is the largest.
         2. Store it in a variable called max.
         3. Traverse the array from the second element.
         4. Compare each element with max.
         5. If the current element is greater, update max.
         6. Return max after checking all elements.

         DRY RUN:
         Array: [10, 50, 20, 80, 30]

         Initially max = 10
         Compare 50 > 10, max = 50
         Compare 20 > 50, max = 50
         Compare 80 > 50, max = 80
         Compare 30 > 80, max = 80

         FINAL OUTPUT: 80

         TIME COMPLEXITY: O(n)
         SPACE COMPLEXITY: O(1)

         INTERVIEW QUESTION:
         Why initialize max with the first array element?
         Because the largest value may be negative.
         Initializing with zero would give an incorrect
         result for arrays containing only negative values.
        */

        public static void Solve()
        {
            int[] numbers = { 10, 50, 20, 80, 30 };

            if (numbers.Length == 0)
            {
                Console.WriteLine("Array is empty.");
                return;
            }

            int max = numbers[0];

            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] > max)
                {
                    max = numbers[i];
                }
            }

            Console.WriteLine("Largest Element: " + max);
        }
    }
}
