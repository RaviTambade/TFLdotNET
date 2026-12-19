using Microsoft.EntityFrameworkCore;
using TransflowerEmployeeApp.Data;
using TransflowerEmployeeApp.Entities;

class Program
{
    static async Task Main(string[] args)
    {
        using var context = new EmployeeDbContext();

        Console.WriteLine("Transflower Employee Management");
        Console.WriteLine("--------------------------------");

        bool exit = false;

        while (!exit)
        {
            Console.WriteLine("\n1. Add Employee");
            Console.WriteLine("2. Display Employees");
            Console.WriteLine("3. Update Employee");
            Console.WriteLine("4. Delete Employee");
            Console.WriteLine("5. Exit");

            Console.Write("\nEnter choice: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    await AddEmployee(context);
                    break;

                case "2":
                    await DisplayEmployees(context);
                    break;

                case "3":
                    await UpdateEmployee(context);
                    break;

                case "4":
                    await DeleteEmployee(context);
                    break;

                case "5":
                    exit = true;
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
        }
    }

    // INSERT
    static async Task AddEmployee(EmployeeDbContext context)
    {
        Console.Write("Enter Name: ");
        string? name = Console.ReadLine();

        Console.Write("Enter Email: ");
        string? email = Console.ReadLine();

        Console.Write("Enter City: ");
        string? city = Console.ReadLine();

        Employee employee = new Employee
        {
            EmpName = name,
            Email = email,
            City = city
        };

        context.Employees.Add(employee);

        await context.SaveChangesAsync();

        Console.WriteLine(
            $"Employee Added Successfully. ID: {employee.EmpId}");
    }

    // SELECT
    static async Task DisplayEmployees(EmployeeDbContext context)
    {
        var employees = await context.Employees
                                     .AsNoTracking()
                                     .ToListAsync();

        Console.WriteLine("\nEmployee Records");
        Console.WriteLine("--------------------------------");

        foreach (var emp in employees)
        {
            Console.WriteLine(
                $"{emp.EmpId} | {emp.EmpName} | {emp.Email} | {emp.City}");
        }
    }

    // UPDATE
    static async Task UpdateEmployee(EmployeeDbContext context)
    {
        Console.Write("Enter Employee ID: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid Employee ID.");
            return;
        }

        var employee = await context.Employees.FindAsync(id);

        if (employee == null)
        {
            Console.WriteLine("Employee Not Found!");
            return;
        }

        Console.Write("Enter New Name: ");
        employee.EmpName = Console.ReadLine();

        Console.Write("Enter New Email: ");
        employee.Email = Console.ReadLine();

        Console.Write("Enter New City: ");
        employee.City = Console.ReadLine();

        await context.SaveChangesAsync();

        Console.WriteLine("Employee Updated Successfully!");
    }

    // DELETE
    static async Task DeleteEmployee(EmployeeDbContext context)
    {
        Console.Write("Enter Employee ID: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid Employee ID.");
            return;
        }

        var employee = await context.Employees.FindAsync(id);

        if (employee == null)
        {
            Console.WriteLine("Employee Not Found!");
            return;
        }

        context.Employees.Remove(employee);

        await context.SaveChangesAsync();

        Console.WriteLine("Employee Deleted Successfully!");
    }
}