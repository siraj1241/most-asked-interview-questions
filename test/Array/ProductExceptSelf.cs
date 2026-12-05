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
    public class ProductExceptSelf
    {
        /*
         PROBLEM:
         Return an array where each position contains
         the product of all other elements, excluding itself.

         Do not use division.

         INPUT:
         [1, 2, 3, 4]

         OUTPUT:
         [24, 12, 8, 6]

         APPROACH:
         1. Create a result array.
         2. Traverse from left to right.
         3. Store the product of all previous elements.
         4. Traverse from right to left.
         5. Multiply each result element by the product
            of all elements to its right.
         6. Return the result.

         DRY RUN:
         Input: [1, 2, 3, 4]

         Left products:
         [1, 1, 2, 6]

         Right products:
         [24, 12, 4, 1]

         Final multiplication:
         [24, 12, 8, 6]

         RESULT: [24, 12, 8, 6]

         TIME COMPLEXITY: O(n)
         SPACE COMPLEXITY: O(1) auxiliary space,
         excluding the required result array.

         INTERVIEW QUESTION:
         Why not use division?
         The problem specifically prohibits division.
         The prefix and suffix approach also handles zeros.
        */

        public static void Solve()
        {
            int[] numbers = { 1, 2, 3, 4 };

            int n = numbers.Length;

            int[] result = new int[n];

            int leftProduct = 1;

            for (int i = 0; i < n; i++)
            {
                result[i] = leftProduct;

                leftProduct *= numbers[i];
            }

            int rightProduct = 1;

            for (int i = n - 1; i >= 0; i--)
            {
                result[i] *= rightProduct;

                rightProduct *= numbers[i];
            }

            Console.WriteLine(string.Join(", ", result));
        }
    }
}
