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
    public class AnagramString
    {
        /*
         PROBLEM:
         Check whether two strings contain the same
         characters with the same frequency.

         INPUT:
         string1 = "listen"
         string2 = "silent"

         OUTPUT:
         Anagram

         APPROACH:
         1. Check whether both strings have equal lengths.
         2. Create an integer array to store character frequencies.
         3. Traverse the first string and increase frequencies.
         4. Traverse the second string and decrease frequencies.
         5. If any frequency is not zero, they are not anagrams.
         6. Otherwise, they are anagrams.

         DRY RUN:
         First string: listen
         Second string: silent

         Both strings contain:
         l = 1
         i = 1
         s = 1
         t = 1
         e = 1
         n = 1

         All frequencies become zero after comparison.

         RESULT: Anagram

         TIME COMPLEXITY: O(n)
         SPACE COMPLEXITY: O(1) for the fixed 256-entry array.

         INTERVIEW QUESTION:
         Why use a frequency array?
         It allows us to compare character counts without sorting.

         NOTE:
         This implementation handles ASCII characters only.
         For general Unicode text, use Dictionary<char, int>.
        */

        public static void Solve()
        {
            string first = "listen";
            string second = "silent";

            if (first.Length != second.Length)
            {
                Console.WriteLine("Not Anagram");
                return;
            }

            int[] frequency = new int[256];

            for (int i = 0; i < first.Length; i++)
            {
                if (first[i] >= 256 || second[i] >= 256)
                {
                    Console.WriteLine("ASCII characters only.");
                    return;
                }

                frequency[first[i]]++;
                frequency[second[i]]--;
            }

            bool isAnagram = true;

            for (int i = 0; i < frequency.Length; i++)
            {
                if (frequency[i] != 0)
                {
                    isAnagram = false;
                    break;
                }
            }

            Console.WriteLine(
                isAnagram ? "Anagram" : "Not Anagram"
            );
        }
    }
}
