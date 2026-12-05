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
    public class TwoSum
    {
        /*
         PROBLEM:
         Find two elements in an array whose sum equals
         the given target value.

         Return their indexes.

         INPUT:
         numbers = [2, 7, 11, 15]
         target = 9

         OUTPUT:
         Index 0 and Index 1

         APPROACH:
         1. Traverse the array using the outer loop.
         2. Select one element.
         3. Use the inner loop to check the elements
            that come after it.
         4. Add both elements.
         5. If the sum equals target, print their indexes.
         6. Stop after finding the pair.

         DRY RUN:
         numbers = [2, 7, 11, 15]
         target = 9

         2 + 7 = 9

         Index of 2 = 0
         Index of 7 = 1

         FINAL OUTPUT:
         0, 1

         TIME COMPLEXITY: O(n^2)
         SPACE COMPLEXITY: O(1)

         INTERVIEW QUESTION:
         Can we solve it in O(n) expected time?
         Yes. Use a Dictionary to store previously
         visited values and their indexes.
        */

        public static void Solve()
        {
            int[] numbers = { 2, 7, 11, 15 };

            int target = 9;

            bool found = false;

            for (int i = 0; i < numbers.Length; i++)
            {
                for (int j = i + 1; j < numbers.Length; j++)
                {
                    if (numbers[i] + numbers[j] == target)
                    {
                        Console.WriteLine(
                            $"Indexes: {i}, {j}"
                        );

                        found = true;
                        break;
                    }
                }

                if (found)
                {
                    break;
                }
            }

            if (!found)
            {
                Console.WriteLine("No pair found.");
            }
        }
    }
}
