using System;


public class EventReceiver
{
    
    public void BlockAccount(string message)
    {
        IsBlocked = true;
        Console.WriteLine("ALERT: " + message);
        Console.WriteLine("Account has been blocked!");
    }

    // Event handler
    public void Notify(string message)
    {
        Console.WriteLine("NOTIFICATION: " + message);
    }


}
public class Account
{
    public double Balance { get; private set; }

    public bool IsBlocked { get; private set; }

    private const double MinimumBalance = 1000;
    private const double MaximumBalance = 100000;

    // Events
    public event Action<string>? UnderBalance;
    public event Action<string>? OverBalance;

    public Account(double initialBalance)
    {
        Balance = initialBalance;
    }

    public void Deposit(double amount)
    {
        if (IsBlocked)
        {
            Console.WriteLine("Account is blocked. Deposit not allowed.");
            return;
        }

        if (amount <= 0)
        {
            Console.WriteLine("Invalid deposit amount.");
            return;
        }

        Balance += amount;

        Console.WriteLine($"Deposited: Rs. {amount}");
        Console.WriteLine($"Current Balance: Rs. {Balance}");

        // Check maximum balance
        if (Balance > MaximumBalance)
        {
            OverBalance?.Invoke($"Balance exceeded maximum limit: Rs. {Balance}");
        }
    }

    public void Withdraw(double amount)
    {
        if (IsBlocked)
        {
            Console.WriteLine("Account is blocked. Withdrawal not allowed.");
            return;
        }

        if (amount <= 0)
        {
            Console.WriteLine("Invalid withdrawal amount.");
            return;
        }

        if (amount > Balance)
        {
            Console.WriteLine("Insufficient balance.");
            return;
        }

        Balance -= amount;

        Console.WriteLine($"Withdrawn: Rs. {amount}");
        Console.WriteLine($"Current Balance: Rs. {Balance}");

        // Check minimum balance
        if (Balance < MinimumBalance)
        {
            UnderBalance?.Invoke($"Balance is below minimum limit: Rs. {Balance}");
        }
    }

    // Event handler
}

public class Program
{
    public static void Main()
    {
        EventReceiver receiver=new EventReceiver();
        Account account = new Account(5000);

        // Subscribe event handlers
        account.UnderBalance += receiver.Notify;
        account.UnderBalance += receiver.BlockAccount;

        account.OverBalance += receiver.Notify;

        Console.WriteLine("Initial Balance: Rs. " + account.Balance);

        Console.WriteLine("\n--- Transaction 1: Withdraw ---");
        account.Withdraw(4500);

        Console.WriteLine("\n--- Transaction 2: Deposit ---");
        account.Deposit(200000);

        Console.WriteLine("\nFinal Balance: Rs. " + account.Balance);
    }
}