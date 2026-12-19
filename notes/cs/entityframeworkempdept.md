# **Employee and Department (One-to-Many) using EF Core + MySQL**

**Mentor's objective:** Demonstrate how Entity Framework Core manages relationships between two database tables using `DbContext`, `DbSet`, and navigation properties.

Let's build a simple .NET Console Application.

## **1. Understand the requirement**

Consider a company with multiple departments.

- A department can have many employees.
- An employee belongs to one department.
- Every employee has a DepartmentId (Foreign Key).

Example:

**Department Table**

| DeptId | DeptName |
| ------ | -------- |
| 1      | IT       |
| 2      | HR       |
| 3      | Finance  |

**Employee Table**

| EmpId | EmpName | Email            | DeptId |
| ----- | ------- | ---------------- | ------ |
| 1     | Amit    | amit\@gmail.com  | 1      |
| 2     | Sneha   | sneha\@gmail.com | 1      |
| 3     | Rahul   | rahul\@gmail.com | 2      |
| 4     | Priya   | priya\@gmail.com | 3      |

## **2. Understand the relationship**

**One-to-Many Relationship**

**Department**

# **DeptId (PK)**

DeptName

One Department has many Employees

**Employee**

# **EmpId (PK)**

EmpName | Email | DeptId (FK)

Department.DeptId → Employee.DeptId

## **3. Create the Console Application**

```
dotnet new console -n CompanyManagement
cd CompanyManagement
```

Install Entity Framework Core packages:

```
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Pomelo.EntityFrameworkCore.MySql
```

## **4. Create the project structure**

```
CompanyManagement/
│
├── Models/
│   ├── Department.cs
│   └── Employee.cs
│
├── Data/
│   └── CompanyDbContext.cs
│
├── Program.cs
└── CompanyManagement.csproj
```

## **5. Create Department entity**

File: `Models/Department.cs`

```
namespace CompanyManagement.Models;

public class Department
{
    public int DeptId { get; set; }

    public string DeptName { get; set; } = "";

    // Navigation Property
    public ICollection<Employee> Employees { get; set; }
        = new List<Employee>();
}
```

**Explain to students:**

`ICollection<Employee>` represents multiple employees belonging to one department.

This is the collection navigation property.

## **6. Create Employee entity**

File: `Models/Employee.cs`

```
namespace CompanyManagement.Models;

public class Employee
{
    public int EmpId { get; set; }

    public string EmpName { get; set; } = "";

    public string Email { get; set; } = "";

    // Foreign Key
    public int DeptId { get; set; }

    // Navigation Property
    public Department? Department { get; set; }
}
```

**Explain to students:**

- `DeptId` is the foreign key.
- `Department` is the reference navigation property.
- Each employee belongs to one department.

## **7. Create DbContext class**

File: `Data/CompanyDbContext.cs`

```
using Microsoft.EntityFrameworkCore;
using CompanyManagement.Models;

namespace CompanyManagement.Data;

public class CompanyDbContext : DbContext
{
    public DbSet<Department> Departments { get; set; }

    public DbSet<Employee> Employees { get; set; }

    protected override void OnConfiguring(
        DbContextOptionsBuilder optionsBuilder)
    {
        string connectionString =
            "Server=localhost;Database=CompanyDB;User=root;Password=yourpassword;";

        optionsBuilder.UseMySql(
            connectionString,
            ServerVersion.AutoDetect(connectionString)
        );
    }
}
```

**Important classroom points:**

| Code             | Meaning                      |
| ---------------- | ---------------------------- |
| DbContext        | Database session manager     |
| DbSet Department | Department table mapping     |
| DbSet Employee   | Employee table mapping       |
| OnConfiguring    | Database configuration       |
| UseMySql         | MySQL provider configuration |

EF Core can discover the one-to-many relationship through the foreign key and navigation properties by convention.

## **8. Create Program.cs**

Let's perform three operations:

1. Create database and tables.
2. Insert departments and employees.
3. Retrieve department-wise employees.

File: `Program.cs`

```
using CompanyManagement.Data;
using CompanyManagement.Models;
using Microsoft.EntityFrameworkCore;

using var context = new CompanyDbContext();

// Create database and tables if they do not exist
context.Database.EnsureCreated();

// INSERT DEPARTMENT WITH EMPLOYEES

var itDepartment = new Department
{
    DeptName = "IT",

    Employees = new List<Employee>
    {
        new Employee
        {
            EmpName = "Amit",
            Email = "amit@gmail.com"
        },
        new Employee
        {
            EmpName = "Sneha",
            Email = "sneha@gmail.com"
        }
    }
};

var hrDepartment = new Department
{
    DeptName = "HR",

    Employees = new List<Employee>
    {
        new Employee
        {
            EmpName = "Rahul",
            Email = "rahul@gmail.com"
        },
        new Employee
        {
            EmpName = "Priya",
            Email = "priya@gmail.com"
        }
    }
};

// Add departments
context.Departments.Add(itDepartment);
context.Departments.Add(hrDepartment);

// Save everything
context.SaveChanges();

Console.WriteLine("Departments and Employees inserted!");

// READ DEPARTMENT WITH EMPLOYEES

var departments = context.Departments
    .Include(d => d.Employees)
    .ToList();

foreach (var dept in departments)
{
    Console.WriteLine("\nDepartment: " + dept.DeptName);

    foreach (var emp in dept.Employees)
    {
        Console.WriteLine(
            $"{emp.EmpId} - {emp.EmpName} - {emp.Email}"
        );
    }
}
```

## **9. Understand the database tables created**

When EF Core executes:

```
context.Database.EnsureCreated();
```

It creates the database and tables if they do not already exist.

Conceptually, the generated MySQL tables look like this:

**Department**

```
CREATE TABLE Departments
(
    DeptId INT PRIMARY KEY AUTO_INCREMENT,
    DeptName VARCHAR(255)
);
```

**Employee**

```
CREATE TABLE Employees
(
    EmpId INT PRIMARY KEY AUTO_INCREMENT,
    EmpName VARCHAR(255),
    Email VARCHAR(255),
    DeptId INT NOT NULL,

    FOREIGN KEY (DeptId)
        REFERENCES Departments(DeptId)
);
```

The exact generated column types and lengths can vary based on EF Core conventions and configuration.

## **10. Expected console output**

```
Departments and Employees inserted!

Department: IT
1 - Amit - amit@gmail.com
2 - Sneha - sneha@gmail.com

Department: HR
3 - Rahul - rahul@gmail.com
4 - Priya - priya@gmail.com
```



Expected result

&#x20;Two departments and four employees.



**Important:** The sample inserts records every time you run it. For repeated execution, wrap the insertion code in an `if (!context.Departments.Any())` check to avoid duplicate data.

## **11. Understand Include() – Very Important**

Look at this query:

```
var departments = context.Departments
    .Include(d => d.Employees)
    .ToList();
```

What is `Include()` doing?

Normally, querying Departments retrieves department entities. `Include()` tells EF Core to eagerly load their related Employees as well.

Conceptually:

```
Department
    |
    +---- Employees
    |         |
    |         +---- Amit
    |         +---- Sneha
    |
    +---- Employees
              |
              +---- Rahul
              +---- Priya
```

This is called **Eager Loading**.

## **12. Summary for students**

| Concept             | Example                   | Responsibility              |
| ------------------- | ------------------------- | --------------------------- |
| Entity              | Employee.cs               | Represents employee         |
| Entity              | Department.cs             | Represents department       |
| Primary Key         | EmpId, DeptId             | Unique identification       |
| Foreign Key         | Employee.DeptId           | Establishes relationship    |
| Navigation Property | Department.Employees      | One-to-many navigation      |
| Navigation Property | Employee.Department       | Many-to-one navigation      |
| DbSet               | Employees                 | Employee entity collection  |
| DbContext           | CompanyDbContext          | Manages database operations |
| Include()           | Include(d => d.Employees) | Loads related records       |
| SaveChanges()       | context.SaveChanges()     | Persists changes            |

## **13. Mentor's classroom challenge**

Ask students to extend this application with three exercises:

1. Insert a new department called Sales with three employees.
2. Display all employees belonging to the IT department.
3. Find an employee by EmpId and display their Department name.

**The key learning:**

Students should understand that they are not manually joining tables using SQL. They are defining relationships between C# classes, and Entity Framework Core translates their queries into appropriate SQL operations.
