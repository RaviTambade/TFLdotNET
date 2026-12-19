using Microsoft.EntityFrameworkCore;
using TransflowerEmployeeApp.Entities;

namespace TransflowerEmployeeApp.Data;

public class EmployeeDbContext : DbContext
{
    public DbSet<Employee> Employees { get; set; }

    protected override void OnConfiguring(
        DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            string connectionString = "Server=localhost;Port=3306;Database=banking;User ID=root;Password=password;";
            optionsBuilder.UseMySQL(connectionString);
        }
    }
}