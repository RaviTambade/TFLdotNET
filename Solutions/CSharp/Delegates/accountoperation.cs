
using System;

// Step 1: Declare Delegate
public delegate void AccountOperation(double amount);

// Step 2: Create Account Class
public class Account
{
    public void PayIncomeTax(double amount)
    {
        Console.WriteLine($"Income Tax Paid: Rs. {amount}" );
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
        // Create Account object
        Account account = new Account();

        // Step 4: Create Delegate Objects
        AccountOperation operation;

        // Step 5: Assign method to delegate
        operation = account.PayIncomeTax;

        // Step 6: Invoke delegate
        operation(10000);

        // Assign another method
        operation = account.PayProfessionalTax;
        operation(2500);

        // Assign another method
        operation = account.PayServiceTax;
        operation(5000);
    }
}