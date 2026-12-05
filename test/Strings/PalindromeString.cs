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

namespace DSAInterview.Strings
{
    public class PalindromeString
    {
        /*
         PROBLEM:
         Check whether a given string reads the same
         forward and backward.

         INPUT:
         "MADAM"

         OUTPUT:
         Palindrome

         APPROACH:
         1. Initialize left pointer at index 0.
         2. Initialize right pointer at the last index.
         3. Compare characters at both positions.
         4. If they are different, the string is not a palindrome.
         5. If they match, move both pointers towards the center.
         6. If all characters match, it is a palindrome.

         DRY RUN:
         M A D A M

         M == M -> Match
         A == A -> Match
         D == D -> Match

         RESULT: Palindrome

         TIME COMPLEXITY: O(n)
         SPACE COMPLEXITY: O(1)

         INTERVIEW QUESTION:
         What if the input contains uppercase and lowercase
         characters?
         Normalize the input before comparing, depending on
         whether the comparison should be case-insensitive.
        */

        public static void Solve()
        {
            string input = "MADAM";

            int left = 0;
            int right = input.Length - 1;

            bool isPalindrome = true;

            while (left < right)
            {
                if (input[left] != input[right])
                {
                    isPalindrome = false;
                    break;
                }

                left++;
                right--;
            }

            if (isPalindrome)
            {
                Console.WriteLine("Palindrome");
            }
            else
            {
                Console.WriteLine("Not a Palindrome");
            }
        }
    }
}
