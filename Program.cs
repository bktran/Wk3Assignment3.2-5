using System;

namespace Wk3Assignment3._2_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr1 = { 1, 5, 3 };
            int[] arr2 = { 9, 8, 3 };
            int[] arr3 = { 1, 2, 3 };

            Search(arr1, 5);
            Search(arr2, 3);
            Search(arr3, 4);

        }

        public static void Search(int[] arr, int numToFind)
        {
            for (int i = 0; i < arr.Length; i++) {
                if (arr[i] == numToFind)
                {
                    Console.WriteLine($"First index of {numToFind} in {string.Join(",", arr)} is {i}");
                    return;
                }
            }
            Console.WriteLine($"First index of {numToFind} in {string.Join(",", arr)} is {-1}");

        }
    }
}
