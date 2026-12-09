---
title: Movie API
_disableToc: true
_disableBreadcrumb: true
_disableAffix: true
---

# Movie API

**A .NET 10 REST API for movies, actors, cast roles, and reviews.**

Browse movies by genre, year, or actor. Open a movie to see its details, cast, and reviews in one response.

<p>
  <a class="btn btn-warning" href="#quick-start">Quick Start</a>
  <a class="btn btn-outline-secondary" href="#rest-api">Explore REST API</a>
</p>

## Try a request

With the API running locally, this request finds crime movies released in 1972 with an actor matching `Pacino`.

```http
GET https://localhost:7230/api/movies?genre=Crime&year=1972&actor=Pacino&page=1&pageSize=10
Accept: application/json
```

The response includes the matching movies, total item count, and pagination information.

## Quick Start

Use the .NET 10 SDK and SQL Server. The default development connection uses SQL Server LocalDB on Windows with the instance `NlayerLocalDB`. For another SQL Server instance, set `ConnectionStrings__SqlServer`.

Run these commands from the solution directory with the EF Core CLI installed.

```sh
dotnet restore MovieCleanArch.slnx
dotnet ef database update --project MovieApi.Data --startup-project MovieApi.API -- --environment Development
dotnet run --project MovieApi.API --launch-profile https
```

Open [local Swagger](https://localhost:7230/swagger) to try the endpoints against the Development database. The application adds sample movies, actors, roles, and reviews at startup.

## REST API

| Use case | Endpoint |
| --- | --- |
| Browse and filter movies | `GET /api/movies` |
| View movie details, cast, and reviews | `GET /api/movies/{id}/details` |
| Create a movie | `POST /api/movies` |
| Update selected movie or detail fields | `PATCH /api/movies/{id}` |
| Browse actors | `GET /api/actors` |
| Link an actor to a movie with a role | `POST /api/movies/{movieId}/actors/{actorId}` |
| List or add reviews | `GET /api/movies/{movieId}/reviews` · `POST /api/movies/{movieId}/reviews` |

## Architecture

Controllers call the service layer through `IServiceManager`. Services enforce rules such as review limits and duplicate cast links, then persist changes through `IUnitOfWork`. EF Core repositories handle SQL Server access. The service tests use mocks for repository and unit-of-work dependencies.

Use the reference tab in the top navigation to browse the generated C# namespaces and types.
