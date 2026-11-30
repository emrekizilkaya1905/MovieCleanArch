# Movie Clean Architecture API

A .NET 10 Web API for managing movies, actors, roles and reviews. This project reorganizes an existing NLayer Movie API into Domain, Application, Persistence and API projects while preserving its service methods and endpoint behavior.

## Features

- Movie creation, retrieval, updates and deletion.
- Movie filtering by genre, year and actor name.
- Detailed movie responses containing descriptions, actors with roles and reviews.
- Actor creation and updates.
- Linking an existing actor to a movie with a role.
- Review creation, listing and deletion, with ratings from 1 to 5.
- FluentValidation request validation, AutoMapper mapping and Swagger UI.
- Repeatable English development seed data.

## Project structure

```text
MovieCleanArch.slnx
├── App.Domain/
│   ├── Common/BaseEntity.cs
│   └── Entities/
├── App.Application/
│   ├── Contracts/Persistence/
│   ├── Movies/
│   ├── Actors/
│   ├── Reviews/
│   ├── Extensions/ServiceExtension.cs
│   └── ServiceResult.cs
├── App.Persistence/
│   ├── Actors/
│   ├── Movies/
│   ├── MovieActors/
│   ├── MovieDetails/
│   ├── Reviews/
│   ├── Extensions/RepositoryExtensions.cs
│   ├── Migrations/
│   ├── AppDbContext.cs
│   ├── GenericRepository.cs
│   └── UnitOfWork.cs
└── MovieCleanArch.API/
    ├── Controllers/
    ├── Extensions/SeedDataExtensions.cs
    ├── Properties/launchSettings.json
    └── Program.cs
```

| Layer | Responsibilities |
| --- | --- |
| Domain | Movie, MovieDetail, Actor, Review, MovieActor and the shared entity base class |
| Application | Services, DTOs, validators, mapping profiles, repository contracts and ServiceResult |
| Persistence | EF Core context, SQL Server configuration, repository implementations, UnitOfWork and migrations |
| API | Controllers, HTTP responses, application composition, Swagger and development seed startup |

Application references Domain. Persistence references Application and implements its repository contracts. API references Application and Persistence to compose the application.

This is an incremental migration of the original application, not a full redesign: Application still uses EF Core query extensions and ServiceResult still carries HTTP status information. There is no separate query layer or MediatR dependency.

## Request flow

```text
HTTP request
    → MVC / FluentValidation
    → Controller
    → Application service
    → Repository / EF Core
    → SQL Server

ServiceResult → CustomBaseController → HTTP response
```

Services persist changes through IUnitWork.SaveChangesAsync. Read-only operations do not require SaveChangesAsync. CustomBaseController supports data-bearing and data-free results, including 204 responses without a body and 201 responses with or without a Location header.

## Data model

- A Movie has an optional MovieDetail record: one-to-one.
- A Movie has many Reviews: one-to-many.
- Movies and Actors have a many-to-many relationship through MovieActor.
- MovieActor stores MovieId, ActorId and Role, with a composite primary key of MovieId and ActorId.

Role belongs to a movie–actor connection, not to the actor itself. Movie.Actors provides direct access to actors; Movie.MovieActors provides access to the same relationship with its role data.

Deleting a movie cascades to its details, reviews and actor links. Actor records and their links to other movies remain.

## Getting started

### Requirements

- .NET 10 SDK.
- SQL Server or SQL Server Express LocalDB on Windows.
- Visual Studio with .NET support, or the .NET CLI.
- EF Core CLI tooling or Visual Studio Package Manager Console for migrations.

### 1. Configure SQL Server

Edit MovieCleanArch.API/appsettings.Development.json. The current development settings are:

```json
{
  "ConnectionStrings": {
    "SqlServer": "Server=(localdb)\\NlayerLocalDB;Database=MovieCleanArchDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Use a SQL Server instance that exists on your machine. NlayerLocalDB is a custom instance name; the application does not create that instance. MovieCleanArchDb is separate from the original NLayer application's MovieDb.

### 2. Restore and build

Run from the solution directory:

```powershell
dotnet restore MovieCleanArch.slnx
dotnet build MovieCleanArch.slnx
```

### 3. Apply the existing migration

If dotnet-ef is not installed:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.15
```

Apply the migration:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet ef database update --project App.Persistence --startup-project MovieCleanArch.API --context AppDbContext
```

Visual Studio Package Manager Console alternative:

```powershell
Update-Database -Project App.Persistence -StartupProject MovieCleanArch.API -Context AppDbContext -Args '--environment Development'
```

The project includes the initialCleanMovie migration. A fresh checkout should apply it rather than create another initial migration. Apply migrations before starting the API: development startup runs SeedData and expects the schema to exist.

### 4. Run

```powershell
dotnet run --project MovieCleanArch.API --launch-profile https
```

If necessary, trust the HTTPS development certificate:

```powershell
dotnet dev-certs https --trust
```

| Resource | Address |
| --- | --- |
| HTTPS Swagger UI | https://localhost:7230/swagger |
| HTTP Swagger UI | http://localhost:5046/swagger |
| OpenAPI document | https://localhost:7230/openapi/v1.json |

For HTTP, run with `--launch-profile http`. Visual Studio launch profiles open Swagger automatically; when using a terminal, open the URL manually. Set MovieCleanArch.API as the startup project in Visual Studio.

Swagger, OpenAPI and seed startup are enabled only in Development.

## Endpoints

### Movies

| Method | Route | Description |
| --- | --- | --- |
| GET | /api/movies | List movies with optional genre, year and actor filters |
| GET | /api/movies/{id} | Get one movie |
| GET | /api/movies/{id}/details | Get details, reviews and actors with roles |
| POST | /api/movies | Create a movie |
| PUT | /api/movies/{id} | Update a movie |
| DELETE | /api/movies/{id} | Delete a movie |

```http
GET /api/movies?genre=Drama&year=1994
GET /api/movies?actor=Tom%20Hanks
```

Genre and year use equality matching. Actor filtering uses a name substring. Multiple supplied filters are combined.

Example movie creation body:

```json
{
  "title": "Example Movie",
  "year": 2024,
  "genre": "Drama",
  "duration": 110
}
```

### Actors

| Method | Route | Description |
| --- | --- | --- |
| GET | /api/actors | List actors |
| GET | /api/actors/{id} | Get one actor |
| POST | /api/actors | Create an actor |
| PUT | /api/actors/{id} | Update an actor |
| POST | /api/movies/{movieId}/actors/{actorId} | Link an existing actor to a movie with a role |

The link action belongs to ActorsController despite its movie-prefixed route.

```http
POST /api/movies/{movieId}/actors/{actorId}
Content-Type: application/json

{
  "role": "Detective"
}
```

Replace the route placeholders with IDs returned by the API. Create an actor first if it does not exist. A successful link returns 204; missing records return 404; duplicate links return 400.

### Reviews

| Method | Route | Description |
| --- | --- | --- |
| GET | /api/movies/{movieId}/reviews | List a movie's reviews |
| POST | /api/movies/{movieId}/reviews | Create a review |
| DELETE | /api/reviews/{id} | Delete a review |

```json
{
  "reviewerName": "Alex",
  "comment": "An engaging story with memorable characters.",
  "rating": 4
}
```

An existing movie without reviews returns an empty list. An unknown movie returns 404.

## Validation and responses

- Movie title: required, maximum 200 characters.
- Genre: required, maximum 100 characters.
- Year: 1–9999. Duration: greater than zero, in minutes.
- Actor name: required, maximum 200 characters. Birth year: positive and not in the future.
- Reviewer name: required, maximum 200 characters. Comment: required, maximum 2000 characters.
- Rating: 1–5, also protected by a database check constraint.
- Role: required, maximum 100 characters; trimmed before saving.

Successful reads return 200, creations return 201, and updates/deletes/actor links return 204. Movie and actor creation include a Location header. Review creation returns 201 without a Location header.

Service responses use ServiceResult. Automatic request validation returns ValidationProblemDetails with HTTP 400.

## Development seed data

SeedDataExtensions uses a scoped AppDbContext and a transaction. On a fresh migrated database it adds:

- 6 movies: The Godfather, The Godfather Part II, The Matrix, The Matrix Reloaded, Forrest Gump and The Green Mile.
- 6 movie detail records and 9 actors.
- 14 movie–actor connections with English character names.
- 8 reviews. The Green Mile has no seeded reviews.

Movies are matched by title/year, actors by name/birth year, and reviews by movie/reviewer name. Existing links are reused. Only blank or Unknown roles are filled; existing real roles are preserved. Repeated sequential runs are designed not to duplicate seed records. Budget figures are sample data.

## Current verification

The solution has compiled with zero errors and warnings. Swagger/OpenAPI and invalid-request handling were checked during migration. At that point, database-backed requests failed because MovieCleanArchDb was unavailable. A migration is now present, but a complete database-backed HTTP regression run has not been recorded for this version.

After applying migrations, verify CRUD operations, role-aware actor linking, movie-detail responses and repeated seed startup through Swagger or Postman.
