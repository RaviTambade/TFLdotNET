namespace ORMApp.DTOs;

/// <summary>Employee details returned by the API.</summary>
public sealed record EmployeeResponse(int EmpId, string? EmpName, string? Email, string? City);
