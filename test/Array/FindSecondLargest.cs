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
    public class FindSecondLargest
    {
        /*
         PROBLEM:
         Find the second-largest distinct element in an array
         without sorting the array.

         INPUT:
         [10, 50, 20, 80, 30]

         OUTPUT:
         50

         APPROACH:
         1. Create two variables: largest and secondLargest.
         2. Initialize both with int.MinValue.
         3. Traverse the array.
         4. If the current number is greater than largest:
              - Move largest into secondLargest.
              - Update largest with the current number.
         5. Otherwise, if the current number is smaller than
            largest but greater than secondLargest:
              - Update secondLargest.
         6. If no second distinct element exists, report it.

         DRY RUN:
         Array: [10, 50, 20, 80, 30]

         10 -> largest = 10
         50 -> largest = 50, secondLargest = 10
         20 -> secondLargest = 20
         80 -> largest = 80, secondLargest = 50
         30 -> no change

         FINAL OUTPUT: 50

         TIME COMPLEXITY: O(n)
         SPACE COMPLEXITY: O(1)

         INTERVIEW QUESTION:
         What if the array contains duplicate values?
         We ignore values equal to largest because we need
         the second-largest DISTINCT element.
        */

        public static void Solve()
        {
            int[] numbers = { 10, 50, 20, 80, 30 };

            int largest = int.MinValue;
            int secondLargest = int.MinValue;

            foreach (int number in numbers)
            {
                if (number > largest)
                {
                    secondLargest = largest;
                    largest = number;
                }
                else if (number < largest && number > secondLargest)
                {
                    secondLargest = number;
                }
            }

            if (secondLargest == int.MinValue)
            {
                Console.WriteLine("Second largest element does not exist.");
            }
            else
            {
                Console.WriteLine("Second Largest: " + secondLargest);
            }
        }
    }
}
