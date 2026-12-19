
using System;

// Step 1: Declare Delegate
public delegate void AccountOperation(double amount);

// Step 2: Main Program
class Program
{
    static void Main(string[] args)
    {
        // Step 3: Create Multicast Delegate
        AccountOperation operation;

        // Step 4: Assign Anonymous Delegate
        operation = delegate(double amount)
        {
            Console.WriteLine($"Income Tax Paid: Rs. {amount}" );
        };

        // Step 5: Add another Anonymous Delegate
        operation += delegate(double amount)
        {
            Console.WriteLine( $"Professional Tax Paid: Rs. {amount}");
        };

        // Step 6: Add third Anonymous Delegate
        operation += delegate(double amount)
        {
            Console.WriteLine($"Service Tax Paid: Rs. {amount}");
        };

        // Step 7: Invoke Multicast Delegate
        Console.WriteLine("Account Operations");
        Console.WriteLine("--------------------------");

        operation(10000);

        Console.WriteLine("--------------------------");
        Console.WriteLine("All operations completed.");
    }
}
