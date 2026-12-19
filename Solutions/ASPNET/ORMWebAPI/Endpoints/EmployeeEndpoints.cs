using Microsoft.AspNetCore.Http.HttpResults;
using ORMApp.DTOs;
using ORMApp.Services;

namespace ORMApp.Endpoints;

public static class EmployeeEndpoints
{
    public static WebApplication MapEmployeeEndpoints(this WebApplication app)
    {
        app.MapGet("/api/employees", async Task<Ok<IReadOnlyList<EmployeeResponse>>> (
            IEmployeeService service,
            CancellationToken cancellationToken) =>
                TypedResults.Ok(await service.GetAllAsync(cancellationToken)))
            .WithName("GetEmployees")
            .WithSummary("List employees")
            .WithDescription("Returns all employees.")
            .Produces<IReadOnlyList<EmployeeResponse>>(StatusCodes.Status200OK);

        app.MapGet("/api/employees/{id:int}", async Task<Results<Ok<EmployeeResponse>, NotFound>> (
            int id,
            IEmployeeService service,
            CancellationToken cancellationToken) =>
        {
            var employee = await service.GetByIdAsync(id, cancellationToken);
            return employee is null ? TypedResults.NotFound() : TypedResults.Ok(employee);
        })
            .WithName("GetEmployeeById")
            .WithSummary("Get an employee")
            .WithDescription("Returns an employee by ID.")
            .Produces<EmployeeResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

        app.MapPost("/api/employees", async Task<Created<EmployeeResponse>> (
            CreateEmployeeRequest request,
            IEmployeeService service,
            CancellationToken cancellationToken) =>
        {
            var employee = await service.CreateAsync(request, cancellationToken);
            return TypedResults.Created($"/api/employees/{employee.EmpId}", employee);
        })
            .WithName("CreateEmployee")
            .WithSummary("Create an employee")
            .WithDescription("Creates an employee and returns its resource location.")
            .Produces<EmployeeResponse>(StatusCodes.Status201Created);

        app.MapPut("/api/employees/{id:int}", async Task<Results<Ok<EmployeeResponse>, NotFound>> (
            int id,
            UpdateEmployeeRequest request,
            IEmployeeService service,
            CancellationToken cancellationToken) =>
        {
            var employee = await service.UpdateAsync(id, request, cancellationToken);
            return employee is null ? TypedResults.NotFound() : TypedResults.Ok(employee);
        })
            .WithName("UpdateEmployee")
            .WithSummary("Update an employee")
            .WithDescription("Replaces the details of an employee.")
            .Produces<EmployeeResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

        app.MapDelete("/api/employees/{id:int}", async Task<Results<NoContent, NotFound>> (
            int id,
            IEmployeeService service,
            CancellationToken cancellationToken) =>
        {
            var deleted = await service.DeleteAsync(id, cancellationToken);
            return deleted ? TypedResults.NoContent() : TypedResults.NotFound();
        })
            .WithName("DeleteEmployee")
            .WithSummary("Delete an employee")
            .WithDescription("Deletes an employee by ID.")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

        return app;
    }
}
