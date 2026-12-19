
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Creating a List of integers
        List<int> scores = new List<int> { 10, 20, 30 };

        // Adding a new element
        scores.Add(40);

        // Displaying list elements
        Console.WriteLine("Student Scores:");

        foreach (int score in scores)
        {
            Console.WriteLine(score);
        }

        // Displaying total elements
        Console.WriteLine("Total Scores: " + scores.Count);
    }
}
