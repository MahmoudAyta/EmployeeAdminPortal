# Employee Admin Portal

A simple Employee Management REST API built with **ASP.NET Core Web API** and **Entity Framework Core**. This project provides basic CRUD operations for managing employee records and uses **Swagger UI** for API documentation and testing.

## Features

* Create, Read, Update, and Delete (CRUD) employees
* RESTful API design
* Entity Framework Core
* SQL Server database
* Swagger UI for testing API endpoints
* Clean project structure

## Technologies Used

* ASP.NET Core Web API
* C#
* Entity Framework Core
* SQL Server
* Swagger / OpenAPI

## Getting Started

### Prerequisites

* .NET SDK
* SQL Server
* Visual Studio 2022 (or any IDE that supports .NET)

### Installation

1. Clone the repository.

```bash
git clone https://github.com/ma7moud3zim/EmployeeAdminPortal.git
```

2. Navigate to the project directory.

```bash
cd EmployeeAdminPortal
```

3. Update the database connection string in `appsettings.json`.

4. Apply Entity Framework migrations.

```bash
dotnet ef database update
```

5. Run the project.

```bash
dotnet run
```

## API Documentation

After running the application, open Swagger in your browser.

```
https://localhost:<port>/swagger
```

### Swagger UI

> Replace the placeholder below with a screenshot of your Swagger page.

<img width="1490" height="1001" alt="image" src="https://github.com/user-attachments/assets/17c38971-03da-4d42-8d37-8aaf391d5f9a" />

## Project Structure

```
EmployeeAdminPortal/
│
├── Controllers/
├── Data/
├── Models/
├── Migrations/
├── Properties/
├── appsettings.json
├── Program.cs
└── README.md
```

## Example Employee Model

```json
{
  "id": "guid",
  "name": "John Doe",
  "email": "john@example.com",
  "phone": "01234567890",
  "salary": 5000
}
```
