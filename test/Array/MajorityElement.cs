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
    public class MajorityElement
    {
        /*
         PROBLEM:
         Find the element that appears more than n / 2 times
         in an array.

         INPUT:
         [2, 2, 1, 1, 2, 2, 2]

         OUTPUT:
         2

         APPROACH:
         Use the Boyer-Moore Voting Algorithm.

         1. Initialize candidate = 0 and count = 0.
         2. Traverse the array.
         3. If count is zero, select the current element
            as the candidate.
         4. If the current element equals the candidate,
            increase count.
         5. Otherwise, decrease count.
         6. Verify that the candidate actually appears
            more than n / 2 times.

         DRY RUN:
         Array: [2, 2, 1, 1, 2, 2, 2]

         2 -> Candidate 2, count 1
         2 -> count 2
         1 -> count 1
         1 -> count 0
         2 -> Candidate 2, count 1
         2 -> count 2
         2 -> count 3

         Candidate = 2

         Verify:
         2 appears 5 times.
         Array length = 7.
         5 > 7 / 2.

         RESULT: 2

         TIME COMPLEXITY: O(n)
         SPACE COMPLEXITY: O(1)

         INTERVIEW QUESTION:
         Why do we verify the candidate?
         Because a majority element is not guaranteed
         to exist in every array.
        */

        public static void Solve()
        {
            int[] numbers = { 2, 2, 1, 1, 2, 2, 2 };

            int candidate = 0;
            int count = 0;

            foreach (int number in numbers)
            {
                if (count == 0)
                {
                    candidate = number;
                }

                if (number == candidate)
                {
                    count++;
                }
                else
                {
                    count--;
                }
            }

            int frequency = 0;

            foreach (int number in numbers)
            {
                if (number == candidate)
                {
                    frequency++;
                }
            }

            if (frequency > numbers.Length / 2)
            {
                Console.WriteLine("Majority Element: " + candidate);
            }
            else
            {
                Console.WriteLine("No majority element exists.");
            }
        }
    }
}
