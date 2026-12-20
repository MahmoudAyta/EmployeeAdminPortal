# Employee Admin Portal

An Employee Management REST API built with **ASP.NET Core Web API** and **Entity Framework Core**. It provides CRUD operations for employee records. Each change is published as an event to **RabbitMQ**, and the API can read data from the **PharmaPOS** service. Authentication is handled by **Keycloak**, and **Swagger UI** is used for documentation and testing.

Part of the [PharmaPOS System](https://github.com/MahmoudAyta/PharmaPOS-System), together with [PharmaPOS](https://github.com/MahmoudAyta/Pharma_POS).

## Features

* Create, Read, Update, and Delete (CRUD) employees
* RESTful API design
* Entity Framework Core
* SQL Server database
* Swagger UI for testing API endpoints
* Clean project structure
* Publishes `EmployeeCreated`, `EmployeeUpdated` and `EmployeeDeleted` events with MassTransit and RabbitMQ
* Service-to-service calls to PharmaPOS admin endpoints, using a Keycloak client credentials token
* Proxy endpoints for PharmaPOS users and sales
* Swagger UI login through Keycloak (OAuth2 password flow)

## Architecture

```
EmployeeAdminPortal --(events via RabbitMQ)--> PharmaPOS
EmployeeAdminPortal --(REST + JWT)----------> PharmaPOS /api/admin/*
Keycloak issues tokens for both services
```

## Technologies Used

* ASP.NET Core Web API
* C#
* Entity Framework Core
* SQL Server
* Swagger / OpenAPI
* MassTransit + RabbitMQ
* Keycloak (OAuth2 / JWT)

## Endpoints

| Method | Route | Description |
|---|---|---|
| GET / POST | `/api/Employees` | List / create employee (publishes `EmployeeCreated`) |
| GET / PUT / DELETE | `/api/Employees/{id}` | Get / update / delete employee (publishes `EmployeeUpdated` / `EmployeeDeleted`) |
| GET | `/api/PharmaPOS/users` | PharmaPOS users (proxy) |
| GET | `/api/PharmaPOS/sales` | PharmaPOS sales (proxy) |

## Getting Started

### Prerequisites

* .NET SDK
* SQL Server
* Visual Studio 2022 (or any IDE that supports .NET)
* RabbitMQ
* Keycloak (realm `pharmapos`)
* PharmaPOS running on `https://localhost:7088`

### Installation

1. Clone the repository.

```bash
git clone https://github.com/ma7moud3zim/EmployeeAdminPortal.git
```

2. Navigate to the project directory.

```bash
cd EmployeeAdminPortal
```

3. Update `appsettings.json`.

```json
{
  "ConnectionStrings": { "DefaultConnection": "<your SQL Server connection>" },
  "Keycloak": {
    "BaseUrl": "http://localhost:8080",
    "Realm": "pharmapos",
    "ClientId": "employee-portal-api",
    "ClientSecret": "<secret>"
  },
  "PharmaPOS": { "BaseUrl": "https://localhost:7088" }
}
```

Do not commit real secrets. Use user-secrets or environment variables.

4. Start RabbitMQ.

```bash
docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:3-management
```

5. Apply Entity Framework migrations.

```bash
dotnet ef database update
```

6. Run the project.

```bash
dotnet run
```

## API Documentation

After running the application, open Swagger in your browser.

```
https://localhost:<port>/swagger
```

Click **Authorize** and log in with a Keycloak user to call protected endpoints.

### Swagger UI

<img width="1490" height="1001" alt="image" src="https://github.com/user-attachments/assets/17c38971-03da-4d42-8d37-8aaf391d5f9a" />

## Project Structure

```
EmployeeAdminPortal/
│
├── Controllers/        # Employees + PharmaPOS proxy controllers
├── Data/
├── Models/
├── Events/             # Event contracts
├── Services/           # Keycloak token + PharmaPOS client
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

## Roadmap

Outbox pattern, SignalR notifications, docker-compose, CI.
