# Store App

Simple store application with a REST API, using ASP.NET Core, Entity Framework Core, and Docker.

## Features

- REST API for managing products and ingredients
- Entity Framework Core for database access
- Docker for containerization
- Scalar/OpenAPI for API documentation

## Prerequisites

- .NET 10 SDK
- Docker

# Getting started

Start the database in docker:

```bash
docker compose up db
```

Start API in IDE.

## Database

Install the EF Core tools globally:

```bash
dotnet tool install --global dotnet-ef
```

Add the initial migration:

```bash
dotnet ef migrations add InitialCreate
```

Update the database:

```bash
dotnet ef database update
```

## Endpoints

### Products

| Method | Endpoint       | Description                       |
|--------|----------------|-----------------------------------|
| GET    | /products      | List all products                 |
