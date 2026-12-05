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
    public class CharacterFrequency
    {
        /*
         PROBLEM:
         Count how many times each character appears
         in a given string.

         INPUT:
         "programming"

         OUTPUT:
         p = 1
         r = 2
         o = 1
         g = 2
         a = 1
         m = 2
         i = 1
         n = 1

         APPROACH:
         1. Create a Dictionary to store characters and counts.
         2. Traverse every character in the string.
         3. If the character exists, increase its count.
         4. Otherwise, insert it with count 1.
         5. Print each character and its frequency.

         DRY RUN:
         Input: "hello"

         h -> First occurrence -> 1
         e -> First occurrence -> 1
         l -> First occurrence -> 1
         l -> Existing -> 2
         o -> First occurrence -> 1

         RESULT:
         h = 1, e = 1, l = 2, o = 1

         TIME COMPLEXITY: O(n) expected
         SPACE COMPLEXITY: O(k)
         k = number of distinct characters.

         INTERVIEW QUESTION:
         Why use Dictionary?
         Dictionary stores key-value pairs and provides
         expected O(1) lookup and insertion.
        */

        public static void Solve()
        {
            string input = "programming";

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

            foreach (KeyValuePair<char, int> item in frequency)
            {
                Console.WriteLine(
                    item.Key + " = " + item.Value
                );
            }
        }
    }
}
