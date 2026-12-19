
using System;

public static class Calculator
{
    // Static Data Member
    public static string ApplicationName = "Transflower Calculator";

    // Static Methods
    public static int Add(int a, int b)
    {
        return a + b;
    }

    public static int Subtract(int a, int b)
    {
        return a - b;
    }

    public static int Multiply(int a, int b)
    {
        return a * b;
    }

    public static double Divide(double a, double b)
    {
        if (b == 0)
        {
            throw new DivideByZeroException("Cannot divide by zero." );
        }
        return a / b;
    }
}


class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine(Calculator.ApplicationName);

        int x = 100;
        int y = 20;

        Console.WriteLine("\nCalculator Operations");

        Console.WriteLine("Addition    : " + Calculator.Add(x, y));

        Console.WriteLine("Subtraction : " + Calculator.Subtract(x, y));

        Console.WriteLine("Multiplication : " + Calculator.Multiply(x, y));

        Console.WriteLine("Division    : " + Calculator.Divide(x, y));

        // Cannot create object of static class
        // Calculator obj = new Calculator();
        Console.ReadLine();
    }
}

