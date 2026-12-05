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
    public class FindDuplicates
    {
        /*
         PROBLEM:
         Find all duplicate elements in an integer array
         without using LINQ or built-in duplicate methods.

         INPUT:
         [10, 20, 30, 20, 40, 10, 50]

         OUTPUT:
         10
         20

         APPROACH:
         1. Traverse the array using the outer loop.
         2. Check each element against the remaining elements.
         3. If a matching element is found, it is a duplicate.
         4. Before printing, check whether that value was
            already reported earlier.
         5. Print each duplicate only once.

         DRY RUN:
         Array: [10, 20, 30, 20, 40, 10, 50]

         10 -> Found again at index 5 -> Duplicate
         20 -> Found again at index 3 -> Duplicate
         30 -> No duplicate
         40 -> No duplicate
         50 -> No duplicate

         FINAL OUTPUT:
         10
         20

         TIME COMPLEXITY: O(n^3) in this straightforward version
         SPACE COMPLEXITY: O(1) auxiliary space

         INTERVIEW QUESTION:
         Can we improve the time complexity?
         Yes. A HashSet-based solution can achieve O(n)
         expected time using O(n) additional space.
        */

        public static void Solve()
        {
            int[] numbers = { 10, 20, 30, 20, 40, 10, 50 };

            Console.WriteLine("Duplicate elements:");

            for (int i = 0; i < numbers.Length; i++)
            {
                bool foundAgain = false;

                for (int j = i + 1; j < numbers.Length; j++)
                {
                    if (numbers[i] == numbers[j])
                    {
                        foundAgain = true;
                        break;
                    }
                }

                if (foundAgain)
                {
                    bool alreadyPrinted = false;

                    for (int k = 0; k < i; k++)
                    {
                        if (numbers[k] == numbers[i])
                        {
                            alreadyPrinted = true;
                            break;
                        }
                    }

                    if (!alreadyPrinted)
                    {
                        Console.WriteLine(numbers[i]);
                    }
                }
            }
        }
    }
}
