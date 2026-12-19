
using System;

public abstract class Employee
{
    // Data Members
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; }

    // Constructor
    public Employee(int id, string name)
    {
        EmployeeId = id;
        EmployeeName = name;
    }

    // Abstract Method
    public abstract double CalculateSalary();

    // Normal Method
    public void Display()
    {
        Console.WriteLine("----------------------");
        Console.WriteLine($"Employee ID   : {EmployeeId}");
        Console.WriteLine($"Employee Name : {EmployeeName}");
        Console.WriteLine($"Salary        : {CalculateSalary()}");
    }
}


public class PermanentEmployee : Employee
{
    public double BasicSalary { get; set; }
    public double HRA { get; set; }
    public double DA { get; set; }

    public PermanentEmployee(int id, string name, double basic,double hra,double da) : base(id, name)
    {
        BasicSalary = basic;
        HRA = hra;
        DA = da;
    }

    public override double CalculateSalary()
    {
        return BasicSalary + HRA + DA;
    }
}


public class ContractEmployee : Employee
{
    public int WorkingHours { get; set; }
    public double HourlyRate { get; set; }

    public ContractEmployee(int id,string name,int hours, double rate) : base(id, name)
    {
        WorkingHours = hours;
        HourlyRate = rate;
    }

    public override double CalculateSalary()
    {
        return WorkingHours * HourlyRate;
    }
}


class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Abstract Class Demonstration");

        // Cannot instantiate abstract class
        // Employee emp = new Employee(101, "Rahul");

        // Create Permanent Employee
        Employee emp1 = new PermanentEmployee(101,"Rahul", 40000, 10000,5000);

        // Create Contract Employee
        Employee emp2 = new ContractEmployee(102,"Priya",160,500);

        Console.WriteLine("\nPermanent Employee");
        emp1.Display();

        Console.WriteLine("\nContract Employee");
        emp2.Display();

        Console.ReadLine();
    }
}

