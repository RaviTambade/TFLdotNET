using System.ComponentModel.DataAnnotations;

namespace ORMApp.DTOs;

/// <summary>Employee details to create.</summary>
public sealed record CreateEmployeeRequest
{
    [Required, MaxLength(20)]
    public required string EmpName { get; init; }

    [Required, EmailAddress, MaxLength(30)]
    public required string Email { get; init; }

    [Required, MaxLength(20)]
    public required string City { get; init; }
}
