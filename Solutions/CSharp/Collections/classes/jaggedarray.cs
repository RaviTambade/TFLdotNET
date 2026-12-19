
using System;

class Program
{
    static void Main()
    {
        // Jagged array declaration and initialization
        int[][] arr = new int[3][]
        {
            new int[] { 11, 21, 56 },
            new int[] { 2, 5, 6, 7 },
            new int[] { 2, 5 }
        };

        // Display array elements
        for (int i = 0; i < arr.Length; i++)
        {
            Console.WriteLine($"Row {i + 1}:");

            for (int j = 0; j < arr[i].Length; j++)
            {
                Console.Write(arr[i][j] + "\t");
            }

            Console.WriteLine();
        }
    }
}
