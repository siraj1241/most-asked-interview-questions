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
    /*Problem
         PROBLEM:
         Reverse the given integer array without using
         built-in methods like Array.Reverse().

         INPUT:
         [10, 20, 30, 40, 50]

         OUTPUT:
         [50, 40, 30, 20, 10]

         APPROACH:
         1. Initialize left pointer at index 0.
         2. Initialize right pointer at the last index.
         3. Swap elements at left and right positions.
         4. Increment left and decrement right.
         5. Repeat until left is no longer less than right.

         DRY RUN:
         Initial: 10, 20, 30, 40, 50
         Swap 10 and 50:
                 50, 20, 30, 40, 10
         Swap 20 and 40:
                 50, 40, 30, 20, 10

         TIME COMPLEXITY: O(n)
         SPACE COMPLEXITY: O(1)

         INTERVIEW QUESTION:
         Why use two pointers?
         Because swapping elements from both ends
         reverses the array in-place.
        */
    public class ReverseArray
    {
       
        public static void Solve()
        {
            int[] numbers = { 10, 20, 30, 40, 50 };

            int left = 0;
            int right = numbers.Length - 1;

            while (left < right)
            {
                int temp = numbers[left];

                numbers[left] = numbers[right];

                numbers[right] = temp;

                left++;
                right--;
            }

            Console.WriteLine(string.Join(", ", numbers));
        }
    }
}
