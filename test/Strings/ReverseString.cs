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
    public class ReverseString
    {
        /*
         PROBLEM:
         Reverse a given string without using built-in
         methods like Array.Reverse().

         INPUT:
         "HELLO"

         OUTPUT:
         "OLLEH"

         APPROACH:
         1. Convert the string into a character array.
         2. Initialize left pointer at index 0.
         3. Initialize right pointer at the last index.
         4. Swap characters at both positions.
         5. Move left forward and right backward.
         6. Repeat until both pointers meet.

         DRY RUN:
         H E L L O
         Swap H and O:
         O E L L H
         Swap E and L:
         O L L E H

         TIME COMPLEXITY: O(n)
         SPACE COMPLEXITY: O(n) for the character array.

         INTERVIEW QUESTION:
         Why convert the string into a character array?
         Because C# strings are immutable. We cannot directly
         change individual characters inside a string.
        */

        public static void Solve()
        {
            string input = "HELLO";

            char[] characters = input.ToCharArray();

            int left = 0;
            int right = characters.Length - 1;

            while (left < right)
            {
                char temp = characters[left];

                characters[left] = characters[right];

                characters[right] = temp;

                left++;
                right--;
            }

            string result = new string(characters);

            Console.WriteLine("Reversed String: " + result);
        }
    }
}
