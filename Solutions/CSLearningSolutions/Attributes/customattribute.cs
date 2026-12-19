
using System;
using System.Reflection;

[AttributeUsage(AttributeTargets.Class)]
public class EmployeeAttribute : Attribute
{
    public string Department { get; set; }
    public string Designation { get; set; }

    public EmployeeAttribute(string department, string designation)
    {
        Department = department;
        Designation = designation;
    }
}


[Employee("IT", "Software Developer")]
public class Employee
{
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; }

    public Employee(int id, string name)
    {
        EmployeeId = id;
        EmployeeName = name;
    }

    public void Display()
    {
        Console.WriteLine($"ID   : {EmployeeId}");
        Console.WriteLine($"Name : {EmployeeName}");
    }
}


class Program
{
    static void Main(string[] args)
    {
        // Create Employee object
        Employee emp = new Employee(101, "Rahul");

        emp.Display();

        Console.WriteLine("\nReading Custom Attribute");

        // Get Employee Type Information
        Type type = typeof(Employee);

        // Retrieve Custom Attribute
        EmployeeAttribute attribute =type.GetCustomAttribute<EmployeeAttribute>();

        if (attribute != null)
        {
            Console.WriteLine($"Department  : {attribute.Department}");
            Console.WriteLine($"Designation : {attribute.Designation}");
        }

        Console.ReadLine();
    }
}