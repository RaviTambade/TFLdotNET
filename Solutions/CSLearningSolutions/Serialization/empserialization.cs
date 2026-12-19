
using System;
using System.Text.Json;

public class Employee
{
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; }
    public string Department { get; set; }
    public double Salary { get; set; }

    public Employee()
    {
    }

    public Employee(int id,string name,string department,double salary)
    {
        EmployeeId = id;
        EmployeeName = name;
        Department = department;
        Salary = salary;
    }
}


class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Employee JSON Serialization");

        // Step 1: Create Employee Object
        Employee emp = new Employee(101,"Rahul","IT", 50000);

        // Step 2: Serialization
        string jsonData = JsonSerializer.Serialize(emp);

        Console.WriteLine("\nSerialized JSON:");
        Console.WriteLine(jsonData);

        // Step 3: Deserialization
        Employee employee =
            JsonSerializer.Deserialize<Employee>(jsonData);

        Console.WriteLine("\nDeserialized Employee:");

        Console.WriteLine($"ID         : {employee.EmployeeId}");
        Console.WriteLine($"Name       : {employee.EmployeeName}");
        Console.WriteLine($"Department : {employee.Department}");
        Console.WriteLine($"Salary     : {employee.Salary}");

        Console.ReadLine();
    }
}