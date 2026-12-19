
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Step 1: Create a Stack
        Stack<string> names = new Stack<string>();

        // Step 2: Push elements into Stack
        names.Push("Karan");
        names.Push("Rahul");
        names.Push("Amit");

        // Step 3: Display Stack elements
        Console.WriteLine("Stack Elements:");

        foreach (string name in names)
        {
            Console.WriteLine(name);
        }

        // Step 4: Peek - Read top element
        Console.WriteLine("\nTop Element: " + names.Peek());

        // Step 5: Pop - Remove top element
        string removedName = names.Pop();

        Console.WriteLine("Removed Element: " + removedName);

        // Step 6: Display updated Stack
        Console.WriteLine("\nUpdated Stack:");

        foreach (string name in names)
        {
            Console.WriteLine(name);
        }

        // Step 7: Display total elements
        Console.WriteLine("\nTotal Elements: " + names.Count);
    }
}
