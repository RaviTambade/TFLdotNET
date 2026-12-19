using System.ComponentModel.DataAnnotations;

namespace ORMApp.DTOs;

/// <summary>Replacement employee details.</summary>
public sealed record UpdateEmployeeRequest
{
    [Required, MaxLength(20)]
    public required string EmpName { get; init; }

    [Required, EmailAddress, MaxLength(30)]
    public required string Email { get; init; }

    [Required, MaxLength(20)]
    public required string City { get; init; }
}
