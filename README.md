# Employee Directory API

REST API for managing an employee directory.
Assignment 3B — Deckzi Software Developer Pre-Recruitment Program.

---

## Tech Stack

| Technology | Purpose |
|---|---|
| C# .NET 10 | Language |
| ASP.NET Core | Web framework |
| Entity Framework Core 9 | ORM — no manual SQL |
| MySQL via XAMPP | Database |
| Swagger UI | Built-in API testing |
| ASP.NET Rate Limiting | Built-in middleware |

---

## Project Structure
dotnet-employee-api/
├── Controllers/
│   └── EmployeesController.cs
├── Models/
│   ├── Employee.cs
│   ├── EmployeeCreateDto.cs
│   ├── EmployeeUpdateDto.cs
│   └── ApiResponse.cs
├── Services/
│   └── EmployeeService.cs
├── Data/
│   └── AppDbContext.cs
├── Program.cs
├── appsettings.example.json
├── .gitignore
└── README.md

---

## Setup

### 1. Clone the repo

git clone https://github.com/velkarthik84-cloud/dotnet-employee-api.git
cd dotnet-employee-api


### 2. Create appsettings.json

cp appsettings.example.json appsettings.json


### 3. Install EF tool

dotnet tool install --global dotnet-ef


### 4. Start MySQL
Open XAMPP → Click Start next to MySQL

### 5. Run migrations

dotnet ef migrations add InitialCreate
dotnet ef database update


### 6. Run the API

dotnet run


### 7. Open Swagger
http://localhost:5121/swagger



## Endpoints

| Method | Endpoint | Description | Status |
|---|---|---|---|
| POST | /api/employees | Create employee | 201 400 422 429 |
| GET | /api/employees | Get all employees | 200 |
| GET | /api/employees?department=X | Filter by department | 200 |
| GET | /api/employees/{id} | Get one employee | 200 404 |
| PUT | /api/employees/{id} | Update employee | 200 404 422 |
| DELETE | /api/employees/{id} | Delete employee | 200 404 |

---

## Request Example

POST /api/employees:

```json
{
  "firstName": "John",
  "lastName": "Smith",
  "email": "john.smith@company.com",
  "department": "Engineering",
  "jobTitle": "Software Developer",
  "salary": 75000
}
```

Response 201:
```json
{
  "success": true,
  "message": "Employee created successfully",
  "data": {
    "id": 1,
    "firstName": "John",
    "lastName": "Smith",
    "email": "john.smith@company.com",
    "department": "Engineering",
    "jobTitle": "Software Developer",
    "salary": 75000,
    "isActive": true,
    "createdAt": "2024-11-20T10:30:00"
  }
}
```

---

## Validation Rules

| Field | Rule |
|---|---|
| firstName | Required, 1-50 chars |
| lastName | Required, 1-50 chars |
| email | Required, valid format, unique |
| department | Required, max 50 chars |
| jobTitle | Required, max 100 chars |
| salary | Optional, 0-1000000 |

---

## Status Codes

| Code | When |
|---|---|
| 200 | Successful GET PUT DELETE |
| 201 | Employee created |
| 400 | Email already exists |
| 404 | Employee not found |
| 422 | Validation failed |
| 429 | Rate limit exceeded |

---

## Rate Limiting

POST /api/employees — 20 requests per minute per IP.

---

## Skills Demonstrated

- ASP.NET Core controllers models services structure
- Attribute based routing
- Data annotations for validation
- EF Core with MySQL via Pomelo
- DbContext entity models and migrations
- Full CRUD through EF Core
- IActionResult with correct HTTP status codes
- Dependency injection
- CORS middleware
- Built-in rate limiting
- Swagger UI testing

---

## Common Fixes

| Issue | Fix |
|---|---|
| dotnet ef not found | `dotnet tool install --global dotnet-ef` |
| MySQL connection failed | Start XAMPP MySQL, check appsettings.json |
| Build failed | `dotnet restore` then `dotnet build` |
| Port in use | `dotnet run --urls http://localhost:5001` |