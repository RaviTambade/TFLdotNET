using ORMApp.DTOs;
using ORMApp.Entities;
using ORMApp.Repositories;

namespace ORMApp.Services;

public sealed class EmployeeService(IEmployeeRepository repository) : IEmployeeService
{
    public async Task<IReadOnlyList<EmployeeResponse>> GetAllAsync(CancellationToken cancellationToken) =>
        (await repository.GetAllAsync(cancellationToken)).Select(ToResponse).ToArray();

    public async Task<EmployeeResponse?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var employee = await repository.GetByIdAsync(id, cancellationToken);
        return employee is null ? null : ToResponse(employee);
    }

    public async Task<EmployeeResponse> CreateAsync(
        CreateEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        var employee = new Employee
        {
            EmpName = request.EmpName,
            Email = request.Email,
            City = request.City
        };

        return ToResponse(await repository.AddAsync(employee, cancellationToken));
    }

    public async Task<EmployeeResponse?> UpdateAsync(
        int id,
        UpdateEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        var employee = await repository.GetByIdAsync(id, cancellationToken);
        if (employee is null)
        {
            return null;
        }

        employee.EmpName = request.EmpName;
        employee.Email = request.Email;
        employee.City = request.City;
        await repository.SaveAsync(cancellationToken);

        return ToResponse(employee);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var employee = await repository.GetByIdAsync(id, cancellationToken);
        if (employee is null)
        {
            return false;
        }

        await repository.DeleteAsync(employee, cancellationToken);
        return true;
    }

    private static EmployeeResponse ToResponse(Employee employee) =>
        new(employee.EmpId, employee.EmpName, employee.Email, employee.City);
}
