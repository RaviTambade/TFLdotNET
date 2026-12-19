
using System;

class Program
{
    // Account Operations
    static void Main(string[] args)
    {
        // Step 1: Create Account Operations using Action

        Action<double> PayIncomeTax = (amount) =>
        {
            Console.WriteLine($"Income Tax Paid: Rs. {amount}");
        };

        Action<double> PayProfessionalTax = (amount) =>
        {
            Console.WriteLine($"Professional Tax Paid: Rs. {amount}");
        };

        Action<double> PayServiceTax = (amount) =>
        {
            Console.WriteLine($"Service Tax Paid: Rs. {amount}");
        };

        // Step 2: Invoke individual operations

        Console.WriteLine("Individual Account Operations");

        PayIncomeTax(10000);
        PayProfessionalTax(2500);
        PayServiceTax(5000);

        // Step 3: Create Multicast Action Delegate

        Action<double> accountOperation;

        accountOperation = PayIncomeTax;
        accountOperation += PayProfessionalTax;
        accountOperation += PayServiceTax;

        // Step 4: Invoke all operations
        Console.WriteLine("\nMulticast Account Operations");
        accountOperation(20000);
    }
}
