
using System;

public struct Employee
{
    // Data Members
    public int EmployeeId;
    public string EmployeeName;
    public double Salary;

    // Parameterized Constructor
    public Employee(int id, string name, double salary)
    {
        EmployeeId = id;
        EmployeeName = name;
        Salary = salary;
    }

    // Member Function
    public void Display()
    {
        Console.WriteLine("--------------------");
        Console.WriteLine($"Employee ID   : {EmployeeId}");
        Console.WriteLine($"Employee Name : {EmployeeName}");
        Console.WriteLine($"Salary        : {Salary}");
    }
}


class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Structure Demonstration");

        // Create structure object
        Employee emp1 = new Employee(101,"Rahul",50000);

        emp1.Display();

        // Copy structure object
        Employee emp2 = emp1;

        // Modify copied object
        emp2.EmployeeName = "Priya";
        emp2.Salary = 60000;

        Console.WriteLine("\nOriginal Employee");
        emp1.Display();

        Console.WriteLine("\nCopied Employee");
        emp2.Display();

        Console.ReadLine();
    }
}

