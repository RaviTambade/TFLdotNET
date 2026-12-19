using Microsoft.EntityFrameworkCore;
using ORMApp.Entities;

namespace ORMApp.Data;

public sealed class EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : DbContext(options)
{
    public DbSet<Employee> Employees => Set<Employee>();
}