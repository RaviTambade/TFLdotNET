
using System;

// Step 1: Declare Multicast Delegate
public delegate void AccountOperation(double amount);

// Step 2: Create Account Class
public class Account
{
    public void PayIncomeTax(double amount)
    {
        Console.WriteLine($"Income Tax Paid: Rs. {amount}");
    }

    public void PayProfessionalTax(double amount)
    {
        Console.WriteLine($"Professional Tax Paid: Rs. {amount}");
    }

    public void PayServiceTax(double amount)
    {
        Console.WriteLine($"Service Tax Paid: Rs. {amount}");
    }
}

// Step 3: Main Program
class Program
{
    static void Main(string[] args)
    {
        Account account = new Account();

        // Step 4: Create Multicast Delegate
        AccountOperation operation;

        // Step 5: Register multiple methods
        operation = account.PayIncomeTax;

        operation += account.PayProfessionalTax;

        operation += account.PayServiceTax;

        // Step 6: Invoke all registered methods
        Console.WriteLine("Executing Account Operations");
        Console.WriteLine("--------------------------------");

        operation(10000);

        Console.WriteLine("--------------------------------");
        Console.WriteLine("All operations completed.");
    }
}