using System;

public class Date
{
    // Data Members
    private int day;
    private int month;
    private int year;

    // Constructor
    public Date(int d, int m, int y)
    {
        day = d;
        month = m;
        year = y;
    }

    // Properties
    public int Day
    {
        get { return day; }
        set { day = value; }
    }

    public int Month
    {
        get { return month; }
        set { month = value; }
    }

    public int Year
    {
        get { return year; }
        set { year = value; }
    }

    // Member Function
    public void DisplayDate()
    {
        Console.WriteLine($"{day:D2}/{month:D2}/{year}");
    }
}

public class Employee
{
    // Employee Data Members
    private int employeeId;
    private string employeeName;

    // Containment: Employee HAS-A Date
    private Date joiningDate;

    // Constructor
    public Employee(
        int id,
        string name,
        Date date)
    {
        employeeId = id;
        employeeName = name;
        joiningDate = date;
    }

    // Member Function
    public void DisplayEmployee()
    {
        Console.WriteLine("-----------------------");
        Console.WriteLine("Employee Information");
        Console.WriteLine("-----------------------");

        Console.WriteLine($"Employee ID   : {employeeId}");
        Console.WriteLine($"Employee Name : {employeeName}");

        Console.Write("Joining Date  : ");
        joiningDate.DisplayDate();
    }
}


class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Containment Demonstration");

        // Create Date object
        Date d1 = new Date(15, 6, 2020);

        // Pass Date object to Employee constructor
        Employee e1 = new Employee(101,"Rahul",d1);

        // Display Employee details
        e1.DisplayEmployee();

        // Another Employee
        Date d2 = new Date(10, 12, 2022);
        Employee e2 = new Employee(102,"Priya", d2);
        e2.DisplayEmployee();
        Console.ReadLine();
    }
}

