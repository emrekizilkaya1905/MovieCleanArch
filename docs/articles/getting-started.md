# Quick Start

Run Movie API locally, then explore its endpoints in Swagger.

## 1. Prerequisites

- .NET 10 SDK.
- SQL Server; the development configuration uses LocalDB on Windows.
- EF Core CLI tools for migrations.

Clone the repository and use the branch containing API versioning:

```powershell
git clone https://github.com/emrekizilkaya1905/MovieCleanArch.git
cd MovieCleanArch
git switch feature/api-versioning
```

## 2. Configure the database

The development connection in `MovieApi.API/appsettings.Development.json` uses `(localdb)\NlayerLocalDB` and database `MovieCleanArchDb`.

If the instance does not exist, create it once:

```powershell
sqllocaldb create NlayerLocalDB -s
```

For another SQL Server, configure `ConnectionStrings:SqlServer` or the environment variable `ConnectionStrings__SqlServer`.

## 3. Apply migrations

Run from the solution directory. If EF CLI is missing, install it first:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.15
dotnet restore MovieCleanArch.slnx
dotnet ef database update --project MovieApi.Data --startup-project MovieApi.API -- --environment Development
```

Startup does not apply migrations automatically. Development startup adds repeatable seed data, including The Godfather and The Matrix.

## 4. Start the API

```powershell
dotnet run --project MovieApi.API --launch-profile https
```

Open [local Swagger](https://localhost:7230/swagger). Select **Movie API v1** or **Movie API v2** from the definition selector. This link works only while the API runs on your computer.

If your development HTTPS certificate is not trusted, run `dotnet dev-certs https --trust`.

## 5. Try a movie request

```http
GET https://localhost:7230/api/v1/movies/1
Accept: application/json
```

Use [REST API](rest-api.md) for request examples and [Architecture](architecture.md) for the application structure.

## Run the tests

```powershell
dotnet test MovieCleanArch.slnx
```

The three service unit tests use mocks and do not require SQL Server.