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
    public class RotateArray
    {
        /*
         PROBLEM:
         Rotate an array to the right by K positions.

         INPUT:
         numbers = [1, 2, 3, 4, 5]
         k = 2

         OUTPUT:
         [4, 5, 1, 2, 3]

         APPROACH:
         Use the reversal algorithm.

         1. Normalize k using k % array length.
         2. Reverse the entire array.
         3. Reverse the first k elements.
         4. Reverse the remaining elements.

         DRY RUN:
         Original: [1, 2, 3, 4, 5]

         Reverse entire array:
                   [5, 4, 3, 2, 1]

         Reverse first 2:
                   [4, 5, 3, 2, 1]

         Reverse remaining:
                   [4, 5, 1, 2, 3]

         RESULT: [4, 5, 1, 2, 3]

         TIME COMPLEXITY: O(n)
         SPACE COMPLEXITY: O(1)

         INTERVIEW QUESTION:
         Why use k % array length?
         Because rotating by the array length produces
         the original array. Modulo avoids unnecessary rotations.
        */

        private static void Reverse(int[] numbers, int left, int right)
        {
            while (left < right)
            {
                int temp = numbers[left];
                numbers[left] = numbers[right];
                numbers[right] = temp;

                left++;
                right--;
            }
        }

        public static void Solve()
        {
            int[] numbers = { 1, 2, 3, 4, 5 };

            int k = 2;

            if (numbers.Length == 0)
            {
                Console.WriteLine("Array is empty.");
                return;
            }

            k = k % numbers.Length;

            Reverse(numbers, 0, numbers.Length - 1);

            Reverse(numbers, 0, k - 1);

            Reverse(numbers, k, numbers.Length - 1);

            Console.WriteLine(string.Join(", ", numbers));
        }
    }
}
