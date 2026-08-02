# Employee Management CRUD (Angular + .NET Core)

Full employee management workflow with Angular frontend and ASP.NET Core Web API backend.

## Features

- **CRUD**: Add, edit, save, delete employees
- **Paging**: Server-side paging with page size and filters
- **Form controls**:
  - Text boxes (first name, last name, email, address)
  - Phone number (`tel`)
  - Salary (`number`)
  - Profile photo **file upload** with preview
  - Department **dropdown**
  - Active **checkbox**
  - Date of joining (`date`)
- **Search** by name, email, or phone
- Filter by department and active status

## Connection string (LocalDB)

Uses your SSMS / Azure Data Studio LocalDB instance:

```
Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=EmployeeDB;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=True;Encrypt=True;TrustServerCertificate=True;Application Name=EmployeeApi;Command Timeout=30
```

Configured in:

- `backend/EmployeeApi/appsettings.json`
- `backend/EmployeeApi/appsettings.Development.json`

On first API start, EF Core creates the `EmployeeDB` database and seeds departments.

## Project structure

```
backend/EmployeeApi/     ASP.NET Core 8 Web API + EF Core + SQL Server LocalDB
frontend/employee-app/   Angular 19 SPA
```

## Prerequisites (Windows)

1. [.NET 8 SDK](https://dotnet.microsoft.com/download)
2. [Node.js 20+](https://nodejs.org/)
3. SQL Server LocalDB (`(localdb)\MSSQLLocalDB`) — same instance shown in your connection dialog
4. Confirm LocalDB is running (SSMS / Azure Data Studio can connect)

## Run the API

```bash
cd backend/EmployeeApi
dotnet restore
dotnet run --launch-profile http
```

- API: `http://localhost:5135`
- Swagger: `http://localhost:5135/swagger`

## Run the Angular app

```bash
cd frontend/employee-app
npm install
npm start
```

- UI: `http://localhost:4200`

## API endpoints

| Method | URL | Description |
|--------|-----|-------------|
| GET | `/api/employees?pageNumber=1&pageSize=10&search=&departmentId=&isActive=` | Paged list |
| GET | `/api/employees/{id}` | Get one |
| POST | `/api/employees` | Create (`multipart/form-data`) |
| PUT | `/api/employees/{id}` | Update (`multipart/form-data`) |
| DELETE | `/api/employees/{id}` | Delete |
| GET | `/api/departments` | Department dropdown data |

## Workflow

1. Open the employee list (paged)
2. Click **Add Employee**
3. Fill text boxes, phone, salary, department dropdown, active checkbox, and upload a profile photo
4. Click **Save Employee**
5. From the list, **Edit** to update or **Delete** to remove
6. Use search / department / status filters and pager controls

## Notes

- Profile photos are stored under `backend/EmployeeApi/wwwroot/uploads`
- CORS allows `http://localhost:4200`
- LocalDB and Windows Authentication work on Windows; this matches the connection string from your SSMS screenshot
