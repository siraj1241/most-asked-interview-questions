/*Q1. Reverse an array
Input: [10, 20, 30, 40, 50]

Output: [50, 40, 30, 20, 10]

Approach: Use two pointers. Swap the first and last elements and move inward.Q1. Reverse an array
Input: [10, 20, 30, 40, 50]

Output: [50, 40, 30, 20, 10]

Approach: Use two pointers. Swap the first and last elements and move inward.
*/

using System;

class Program
{
    static void ReverseArray(int[] arr)
    {
        int left = 0;
        int right = arr.Length - 1;

        while (left < right)
        {
            int temp = arr[left];
            arr[left] = arr[right];
            arr[right] = temp;

            left++;
            right--;
        }
    }

    static void Main()
    {
        int[] arr = { 10, 20, 30, 40, 50 };

        ReverseArray(arr);

        Console.WriteLine(string.Join(", ", arr));
    }
}
