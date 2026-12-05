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
    public class MoveZerosToEnd
    {
        /*
         PROBLEM:
         Move all zeros to the end of the array without
         changing the relative order of non-zero elements.

         INPUT:
         [0, 1, 0, 3, 12]

         OUTPUT:
         [1, 3, 12, 0, 0]

         APPROACH:
         1. Create an index called position, initially 0.
         2. Traverse the array.
         3. Whenever a non-zero element is found,
            place it at numbers[position].
         4. Increase position.
         5. After traversal, fill remaining positions with zero.

         DRY RUN:
         Initial: [0, 1, 0, 3, 12]

         Read 0  -> Skip
         Read 1  -> Place at index 0
         Read 0  -> Skip
         Read 3  -> Place at index 1
         Read 12 -> Place at index 2

         Fill remaining positions with zero.

         RESULT: [1, 3, 12, 0, 0]

         TIME COMPLEXITY: O(n)
         SPACE COMPLEXITY: O(1)

         INTERVIEW QUESTION:
         Does this modify the original array?
         Yes. This solution works in-place.
        */

        public static void Solve()
        {
            int[] numbers = { 0, 1, 0, 3, 12 };

            int position = 0;

            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] != 0)
                {
                    numbers[position] = numbers[i];
                    position++;
                }
            }

            while (position < numbers.Length)
            {
                numbers[position] = 0;
                position++;
            }

            Console.WriteLine(string.Join(", ", numbers));
        }
    }
}
