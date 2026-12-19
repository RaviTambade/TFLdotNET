
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Step 1: Create a Queue
        Queue<string> queue = new Queue<string>();

        // Step 2: Add elements to Queue
        queue.Enqueue("Rajiv");
        queue.Enqueue("Karan");
        queue.Enqueue("Rahul");
        queue.Enqueue("Amit");

        // Step 3: Display Queue elements
        Console.WriteLine("Customer Queue:");

        foreach (string name in queue)
        {
            Console.WriteLine(name);
        }

        // Step 4: Peek - View first customer
        Console.WriteLine("\nFirst Customer: " + queue.Peek());

        // Step 5: Dequeue - Remove first customer
        string servedCustomer = queue.Dequeue();

        Console.WriteLine("Served Customer: " + servedCustomer);

        // Step 6: Display updated Queue
        Console.WriteLine("\nUpdated Queue:");

        foreach (string name in queue)
        {
            Console.WriteLine(name);
        }

        // Step 7: Display total customers
        Console.WriteLine("\nTotal Customers: " + queue.Count);
    }
}
