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
    public class RemoveDuplicates
    {
        /*
         PROBLEM:
         Remove duplicate elements from an array while
         preserving the original order.

         INPUT:
         [10, 20, 10, 30, 20, 40]

         OUTPUT:
         [10, 20, 30, 40]

         APPROACH:
         1. Create a new array with the same capacity.
         2. Maintain a variable uniqueCount.
         3. Traverse the original array.
         4. Check whether the current element already exists
            in the new array.
         5. If it does not exist, insert it.
         6. Print only the elements that were inserted.

         DRY RUN:
         Original: [10, 20, 10, 30, 20, 40]

         Read 10 -> Insert
         Read 20 -> Insert
         Read 10 -> Already exists
         Read 30 -> Insert
         Read 20 -> Already exists
         Read 40 -> Insert

         Result: [10, 20, 30, 40]

         TIME COMPLEXITY: O(n^2)
         SPACE COMPLEXITY: O(n)

         INTERVIEW QUESTION:
         Why create a new array?
         To store only unique elements without changing
         the original array.
        */

        public static void Solve()
        {
            int[] numbers = { 10, 20, 10, 30, 20, 40 };

            int[] uniqueNumbers = new int[numbers.Length];

            int uniqueCount = 0;

            foreach (int number in numbers)
            {
                bool exists = false;

                for (int i = 0; i < uniqueCount; i++)
                {
                    if (uniqueNumbers[i] == number)
                    {
                        exists = true;
                        break;
                    }
                }

                if (!exists)
                {
                    uniqueNumbers[uniqueCount] = number;
                    uniqueCount++;
                }
            }

            Console.WriteLine("Array after removing duplicates:");

            for (int i = 0; i < uniqueCount; i++)
            {
                Console.Write(uniqueNumbers[i] + " ");
            }
        }
    }
}
