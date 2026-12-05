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
using System.Collections.Generic;

namespace DSAInterview.Strings
{
    public class FirstNonRepeatingCharacter
    {
        /*
         PROBLEM:
         Find the first character that appears only once
         in the given string.

         INPUT:
         "swiss"

         OUTPUT:
         w

         APPROACH:
         1. Create a Dictionary to store character frequencies.
         2. Traverse the string and count each character.
         3. Traverse the string again from the beginning.
         4. Check the frequency of each character.
         5. Return the first character whose frequency is 1.

         DRY RUN:
         Input: "swiss"

         s = 3
         w = 1
         i = 1

         Traverse again:
         s -> Frequency 3 -> Skip
         w -> Frequency 1 -> Found

         RESULT: w

         TIME COMPLEXITY: O(n) expected
         SPACE COMPLEXITY: O(k)

         INTERVIEW QUESTION:
         Why traverse the string twice?
         First traversal counts occurrences.
         Second traversal preserves the original order
         and finds the first non-repeating character.
        */

        public static void Solve()
        {
            string input = "swiss";

            Dictionary<char, int> frequency =
                new Dictionary<char, int>();

            foreach (char character in input)
            {
                if (frequency.ContainsKey(character))
                {
                    frequency[character]++;
                }
                else
                {
                    frequency.Add(character, 1);
                }
            }

            foreach (char character in input)
            {
                if (frequency[character] == 1)
                {
                    Console.WriteLine(
                        "First Non-Repeating Character: " + character
                    );

                    return;
                }
            }

            Console.WriteLine("No non-repeating character found.");
        }
    }
}
