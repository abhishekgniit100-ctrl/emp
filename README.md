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
- **Live weather**: city search or geolocation with 5-day forecast (Open-Meteo via .NET API)

## Connection string (LocalDB)

```
Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=EmployeeDB;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=True;Encrypt=True;TrustServerCertificate=True;Application Name=EmployeeApi;Command Timeout=30
```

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
- Weather: `http://localhost:4200/weather`

## Weather API

The .NET API proxies live data from [Open-Meteo](https://open-meteo.com/) (no API key required).

| Endpoint | Description |
|----------|-------------|
| `GET /api/weather?city=London` | Current conditions + 5-day forecast for a city |
| `GET /api/weather?latitude=51.5&longitude=-0.12` | Forecast by coordinates |

## Workflow

1. Start API and Angular
2. Open http://localhost:4200/login
3. Sign in with **admin** / **admin**
4. Add / edit / delete employees
5. Logout when finished
