# Employee Admin Portal

An Employee Management REST API built with **ASP.NET Core Web API** and **Entity Framework Core**. It provides CRUD operations for employee records. Each change is published as an event to **RabbitMQ**, and the API can read data from the **PharmaPOS** service. Authentication is handled by **Keycloak**, and **Swagger UI** is used for documentation and testing.

Part of the [PharmaPOS System](https://github.com/MahmoudAyta/PharmaPOS-System), together with [Pharma_POS](https://github.com/MahmoudAyta/Pharma_POS). To run the whole system with one command, start from that repo.

## Features

* Create, Read, Update, and Delete (CRUD) employees
* RESTful API design
* Entity Framework Core with SQL Server
* Publishes `EmployeeCreated`, `EmployeeUpdated` and `EmployeeDeleted` events (MassTransit + RabbitMQ)
* Service-to-service calls to PharmaPOS admin endpoints, using a Keycloak client credentials token
* Proxy endpoints for PharmaPOS users and sales
* Swagger UI login through Keycloak (OAuth2 password flow)
* Clear `503` responses when PharmaPOS or Keycloak is unavailable
* If RabbitMQ is down, the request returns `202` with a warning instead of hanging
* Database created automatically on startup in development
* Dockerfile included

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
* MassTransit (8.x) + RabbitMQ
* Keycloak (OAuth2 / JWT)
* Swagger / OpenAPI
* Docker

## Endpoints

| Method | Route | Description |
|---|---|---|
| GET / POST | `/api/Employees` | List / create employee (publishes `EmployeeCreated`) |
| GET / PUT / DELETE | `/api/Employees/{id}` | Get / update / delete employee (publishes `EmployeeUpdated` / `EmployeeDeleted`) |
| GET | `/api/PharmaPOS/users` | PharmaPOS users (proxy) |
| GET | `/api/PharmaPOS/sales` | PharmaPOS sales (proxy) |

## Run With Docker (recommended)

Use the [system repo](https://github.com/MahmoudAyta/PharmaPOS-System). It starts SQL Server, RabbitMQ, Keycloak and both APIs together:

```bash
git clone https://github.com/MahmoudAyta/PharmaPOS-System.git
git clone https://github.com/MahmoudAyta/EmployeeAdminPortal.git
git clone https://github.com/MahmoudAyta/Pharma_POS.git
cd PharmaPOS-System
docker compose up --build
```

Swagger is then at `http://localhost:5237/swagger`.

## Run Locally

### Prerequisites

* .NET SDK
* SQL Server
* RabbitMQ
* Keycloak with the `pharmapos` realm (the realm file is in the system repo: `keycloak/pharmapos-realm.json`)
* PharmaPOS running on `https://localhost:7088`

### Installation

1. Clone the repository and open the project folder.

```bash
git clone https://github.com/MahmoudAyta/EmployeeAdminPortal.git
cd EmployeeAdminPortal/EmployeeAdminPortal/EmployeeAdminPortal
```

2. Check `appsettings.json`.

```json
{
  "ConnectionStrings": { "DefaultConnection": "<your SQL Server connection>" },
  "Keycloak": {
    "BaseUrl": "http://localhost:8080",
    "Realm": "pharmapos",
    "ClientId": "employee-portal-api",
    "ClientSecret": "SET-IN-USER-SECRETS"
  },
  "PharmaPOS": { "BaseUrl": "https://localhost:7088" }
}
```

3. Store the client secret outside the repo.

```bash
dotnet user-secrets set "Keycloak:ClientSecret" "<your client secret>"
```

4. Run the project. The database is created on startup in development.

```bash
dotnet run --launch-profile https
```

### Optional settings

* `RabbitMQ:Host`: RabbitMQ host name (default `localhost`)
* `Keycloak:PublicUrl`: Keycloak address used by the browser for Swagger login, when it differs from `Keycloak:BaseUrl` (for example inside Docker)

## API Documentation

After running the application, open Swagger in your browser.

```
https://localhost:7264/swagger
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
├── Services/           # Keycloak token, PharmaPOS client, error handler
├── Migrations/
├── Properties/
├── Dockerfile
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

Outbox pattern, authorization on the employee endpoints, unique email validation, unit tests, CI.
