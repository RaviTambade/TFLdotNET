# ORMApp Employee API

An ASP.NET Core minimal API using EF Core, MySQL, and a layered structure:

- `Endpoints`: HTTP routes and status codes
- `Services`: employee operations and DTO mapping
- `Repositories`: EF Core data access
- `Data` / `Entities`: database context and employee model

Set `ConnectionStrings:DefaultConnection` in [appsettings.json](./appsettings.json)
to your MySQL connection string. Replace the sample username and password;
do not commit real credentials. `ORMAPP_CONNECTION_STRING` can override the
file setting, for example in PowerShell:

```powershell
$env:ORMAPP_CONNECTION_STRING = "Server=localhost;Database=ormapp;User ID=root;Password=your-password;"
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet run --urls http://localhost:5000
```

In Development, the OpenAPI document is available at `/openapi/v1.json`.
Employee CRUD requests are in [Employees.http](./Employees.http).
