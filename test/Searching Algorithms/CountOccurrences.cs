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

namespace DSAInterview.Searching
{
    public class CountOccurrences
    {
        /*
         PROBLEM:
         Count how many times a target element appears
         in a sorted array.

         INPUT:
         numbers = [10, 20, 20, 20, 30, 40]
         target = 20

         OUTPUT:
         3

         APPROACH:
         1. Find the first occurrence using Binary Search.
         2. Find the last occurrence using Binary Search.
         3. If the target does not exist, return 0.
         4. Otherwise, calculate:
            lastIndex - firstIndex + 1.

         DRY RUN:
         First occurrence = 1
         Last occurrence = 3

         Count = 3 - 1 + 1
         Count = 3

         TIME COMPLEXITY: O(log n)
         SPACE COMPLEXITY: O(1)

         INTERVIEW QUESTION:
         Why add 1 to the difference?
         Because both the first and last indexes are included.
        */

        private static int FindFirst(int[] numbers, int target)
        {
            int left = 0;
            int right = numbers.Length - 1;
            int result = -1;

            while (left <= right)
            {
                int middle = left + (right - left) / 2;

                if (numbers[middle] == target)
                {
                    result = middle;
                    right = middle - 1;
                }
                else if (numbers[middle] < target)
                {
                    left = middle + 1;
                }
                else
                {
                    right = middle - 1;
                }
            }

            return result;
        }

        private static int FindLast(int[] numbers, int target)
        {
            int left = 0;
            int right = numbers.Length - 1;
            int result = -1;

            while (left <= right)
            {
                int middle = left + (right - left) / 2;

                if (numbers[middle] == target)
                {
                    result = middle;
                    left = middle + 1;
                }
                else if (numbers[middle] < target)
                {
                    left = middle + 1;
                }
                else
                {
                    right = middle - 1;
                }
            }

            return result;
        }

        public static void Solve()
        {
            int[] numbers = { 10, 20, 20, 20, 30, 40 };

            int target = 20;

            int first = FindFirst(numbers, target);

            int last = FindLast(numbers, target);

            if (first == -1)
            {
                Console.WriteLine("Count: 0");
                return;
            }

            int count = last - first + 1;

            Console.WriteLine("Occurrences: " + count);
        }
    }
}
