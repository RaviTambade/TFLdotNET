using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TransflowerEmployeeApp.Entities;

[Table("Employee")]
public class Employee
{
    [Key]
    [Column("empid")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int EmpId { get; set; }

    [Column("empname", TypeName = "varchar(20)")]
    public string? EmpName { get; set; }

    [Column("email", TypeName = "varchar(30)")]
    public string? Email { get; set; }

    [Column("city", TypeName = "varchar(20)")]
    public string? City { get; set; }
}