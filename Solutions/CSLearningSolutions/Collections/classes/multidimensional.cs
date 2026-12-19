
using System;

class Program
{
    static void Main(string[] args)
    {
        // Declare and initialize a 2D array
        int[,] mtrx = new int[2, 3]
        {
            { 10, 20, 30 },
            { 40, 50, 60 }
        };

        // Display matrix elements
        Console.WriteLine("Matrix Elements:");

        for (int i = 0; i < mtrx.GetLength(0); i++)
        {
            for (int j = 0; j < mtrx.GetLength(1); j++)
            {
                Console.Write(mtrx[i, j] + "\t");
            }

            Console.WriteLine();
        }

        // Display dimensions
        Console.WriteLine("\nRows: " + mtrx.GetLength(0));
        Console.WriteLine("Columns: " + mtrx.GetLength(1));

        // Calculate sum of all elements
        int sum = 0;

        for (int i = 0; i < mtrx.GetLength(0); i++)
        {
            for (int j = 0; j < mtrx.GetLength(1); j++)
            {
                sum += mtrx[i, j];
            }
        }

        Console.WriteLine("Sum: " + sum);
    }
}
