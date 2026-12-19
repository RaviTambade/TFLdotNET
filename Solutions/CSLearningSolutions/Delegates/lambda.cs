
using System;

// Step 1: Declare Delegate
public delegate void AccountOperation(double amount);

class Program
{
    static void Main(string[] args)
    {
        // Step 2: Create Multicast Delegate
        AccountOperation operation;

        // Step 3: Assign Lambda Expression
        operation = (amount) =>
        {
            Console.WriteLine($"Income Tax Paid: Rs. {amount}");
        };

        // Step 4: Add second Lambda Expression
        operation += (amount) =>
        {
            Console.WriteLine($"Professional Tax Paid: Rs. {amount}");
        };

        // Step 5: Add third Lambda Expression
        operation += (amount) =>
        {
            Console.WriteLine($"Service Tax Paid: Rs. {amount}");
        };

        // Step 6: Invoke Multicast Delegate
        Console.WriteLine("Account Operations");
        Console.WriteLine("----------------------------");

        operation(10000);

        Console.WriteLine("----------------------------");
        Console.WriteLine("All operations completed.");
    }
}
