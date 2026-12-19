using System;
using System.IO;
using System.Collections.Generic;
public class Employee
{
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; }
    public string Department { get; set; }
    public double Salary { get; set; }

    public Employee(int id, string name,string department, double salary)
    {
        EmployeeId = id;
        EmployeeName = name;
        Department = department;
        Salary = salary;
    }

    public void Display()
    {
        Console.WriteLine("---------------------------");
        Console.WriteLine($"ID         : {EmployeeId}");
        Console.WriteLine($"Name       : {EmployeeName}");
        Console.WriteLine($"Department : {Department}");
        Console.WriteLine($"Salary     : {Salary}");
    }

    public string ToFileFormat()
    {
        return $"{EmployeeId},{EmployeeName},{Department},{Salary}";
    }
}


class Program
{
    static void Main(string[] args)
    {
        string filePath = "employees.txt";

        // Step 1: Create Employee Objects
        Employee emp1 = new Employee(101, "Rahul", "IT", 50000);
        Employee emp2 = new Employee(102, "Priya", "HR", 45000);
        Employee emp3 = new Employee(103, "Amit", "Sales", 40000);

        // Step 2: Write Employee Data into File
        using (StreamWriter writer =new StreamWriter(filePath))
        {
            writer.WriteLine(emp1.ToFileFormat());
            writer.WriteLine(emp2.ToFileFormat());
            writer.WriteLine(emp3.ToFileFormat());
        }

        Console.WriteLine("Employee data written successfully.");

        // Step 3: Read Employee Data from File
        Console.WriteLine("\nReading Employee Records:");
        List<Employee> employees = new List<Employee>();
        using (StreamReader reader = new StreamReader(filePath))
        {
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                string[] data = line.Split(',');
                Employee emp = new Employee(int.Parse(data[0]),data[1],data[2],double.Parse(data[3]));
                employees.Add(emp);
            }
        }

        // Step 4: Display Employee Records
        foreach (Employee emp in employees)
        {
            emp.Display();
        }
        Console.ReadLine();
    }
}