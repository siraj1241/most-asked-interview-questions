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
    public class MergeSortedArrays
    {
        /*
         PROBLEM:
         Merge two sorted arrays into one sorted array.

         INPUT:
         first  = [1, 3, 5]
         second = [2, 4, 6]

         OUTPUT:
         [1, 2, 3, 4, 5, 6]

         APPROACH:
         1. Create a result array of combined length.
         2. Initialize three indexes: i, j, and k.
         3. Compare the current elements of both arrays.
         4. Insert the smaller element into the result.
         5. Move the corresponding pointer.
         6. Copy any remaining elements.

         DRY RUN:
         First:  [1, 3, 5]
         Second: [2, 4, 6]

         Compare 1 and 2 -> Add 1
         Compare 3 and 2 -> Add 2
         Compare 3 and 4 -> Add 3
         Compare 5 and 4 -> Add 4
         Compare 5 and 6 -> Add 5
         Copy remaining 6.

         RESULT: [1, 2, 3, 4, 5, 6]

         TIME COMPLEXITY: O(n + m)
         SPACE COMPLEXITY: O(n + m)

         INTERVIEW QUESTION:
         Why don't we sort after merging?
         Because both input arrays are already sorted.
         Comparing their current elements is sufficient.
        */

        public static void Solve()
        {
            int[] first = { 1, 3, 5 };
            int[] second = { 2, 4, 6 };

            int[] result = new int[first.Length + second.Length];

            int i = 0;
            int j = 0;
            int k = 0;

            while (i < first.Length && j < second.Length)
            {
                if (first[i] < second[j])
                {
                    result[k] = first[i];
                    i++;
                }
                else
                {
                    result[k] = second[j];
                    j++;
                }

                k++;
            }

            while (i < first.Length)
            {
                result[k] = first[i];
                i++;
                k++;
            }

            while (j < second.Length)
            {
                result[k] = second[j];
                j++;
                k++;
            }

            Console.WriteLine(string.Join(", ", result));
        }
    }
}
