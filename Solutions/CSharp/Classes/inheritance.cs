
using System;

public class Date
{
    public int Day { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }

    public Date(int day, int month, int year)
    {
        Day = day;
        Month = month;
        Year = year;
    }

    public void DisplayDate()
    {
        Console.WriteLine($"{Day:D2}/{Month:D2}/{Year}");
    }
}



public class Employee
{
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; }

    // HAS-A relationship
    public Date JoiningDate { get; set; }

    public Employee(int id, string name, Date date)
    {
        EmployeeId = id;
        EmployeeName = name;
        JoiningDate = date;
    }

    public virtual void Display()
    {
        Console.WriteLine("Employee Details");
        Console.WriteLine($"ID   : {EmployeeId}");
        Console.WriteLine($"Name : {EmployeeName}");

        Console.Write("Joining Date : ");
        JoiningDate.DisplayDate();
    }
}



public class Manager : Employee
{
    public string Department { get; set; }
    public double Bonus { get; set; }

    public Manager(int id,string name, Date date,string department,double bonus ) : base(id, name, date)
    {
        Department = department;
        Bonus = bonus;
    }

    public override void Display()
    {
        Console.WriteLine("Manager Details");

        // Calling parent class method
        base.Display();

        Console.WriteLine($"Department : {Department}");
        Console.WriteLine($"Bonus      : {Bonus}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("OOP: IS-A and HAS-A Relationships");
        Console.WriteLine("--------------------------------");

        // Create Date object
        Date joiningDate = new Date(15, 6, 2020);

        // Create Employee object
        Employee emp = new Employee(101,"Rahul",joiningDate);
        Console.WriteLine("\n--- Employee Object ---");
        emp.Display();

        // Create Manager object
        Date managerDate = new Date(10, 1, 2018);
        Manager mgr = new Manager(102,"Priya",managerDate,"IT",50000);
        Console.WriteLine("\n--- Manager Object ---");
        mgr.Display();

        // Polymorphism
        Console.WriteLine("\n--- Runtime Polymorphism ---");
        Employee employeeReference = mgr;
        employeeReference.Display();
        Console.ReadLine();
    }
}

