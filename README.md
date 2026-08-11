# Employee Management CRUD (Angular + .NET Core)

Full employee management workflow with Angular frontend and ASP.NET Core Web API backend.

## Admin login (JWT)

- **Username:** `admin`
- **Password:** `admin`
- Only **Admin** can **add**, **edit**, or **delete** employees
- Login page: http://localhost:4200/login
- API: `POST /api/auth/login` returns a JWT used for protected actions

## Features

- **CRUD**: Add, edit, save, delete employees (admin only for write operations)
- **Paging**: Server-side paging with page size and filters
- **Form controls**: text boxes, phone, salary, profile photo upload, department dropdown, active checkbox, date
- **Search** by name, email, or phone

## Database

**Windows (SQL Server LocalDB)** — default in `appsettings.json`:

```
Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=EmployeeDB;...
```

**Linux / macOS / cross-platform** — default in `appsettings.Development.json` (SQLite):

```
Data Source=employee.db
```

The API picks SQL Server or SQLite automatically from the connection string.

## Run the API

```bash
cd backend/EmployeeApi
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
- Login: `http://localhost:4200/login` with **admin** / **admin**

## Workflow

1. Start API and Angular
2. Open http://localhost:4200/login
3. Sign in with **admin** / **admin**
4. Add / edit / delete employees
5. Logout when finished
