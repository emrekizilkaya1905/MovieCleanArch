# Movie Clean Architecture API

A .NET 10 API for movies, actors, movie roles and reviews. The application uses six projects to separate HTTP handling, service contracts, business rules and EF Core persistence.

## Architecture

| Project | Responsibility | Project references |
| --- | --- | --- |
| MovieApi.Core | Entities, DTOs, repository interfaces, IUnitOfWork, ServiceResult and paging models | None |
| MovieApi.Service.Contracts | Service interfaces and IServiceManager | Core |
| MovieApi.Services | Business rules, ServiceManager, services, validators and AutoMapper profiles | Core, Service.Contracts |
| MovieApi.Data | DbContext, configurations, repositories, UnitOfWork, migrations and seed | Core |
| MovieApi.Presentation | Controllers and CustomBaseController | Core, Service.Contracts |
| MovieApi.API | Startup, DI, configuration, OpenAPI and exception handling | Data, Services, Presentation |
| tests/MovieApi.Services.Tests | Isolated xUnit service tests with Moq | Services |

Request flow: Controller → IServiceManager → service → IUnitOfWork → repository → AppDbContext → SQL Server.

Controllers have no DbContext, repository, UnitOfWork or AutoMapper dependencies. Services use repository interfaces without an EF Core reference. Scoped repositories and UnitOfWork share one DbContext. Services save changes through SaveChangesAsync. CustomBaseController converts service errors to ProblemDetails and preserves successful 201/204 responses.

## Prerequisites

- .NET 10 SDK and a Visual Studio version supporting .NET 10.
- SQL Server or SQL Server LocalDB on Windows.
- EF Core CLI tools when using CLI migration commands.

The development connection in MovieApi.API/appsettings.Development.json uses `(localdb)\NlayerLocalDB` and database `MovieCleanArchDb`. Change ConnectionStrings:SqlServer for another server. Production requires its own connection configuration, for example the environment variable `ConnectionStrings__SqlServer`.

If the named LocalDB instance does not exist, create it once:

```powershell
sqllocaldb create NlayerLocalDB -s
```

## Build and run

Run commands from the solution directory:

```powershell
dotnet restore MovieCleanArch.slnx
dotnet build MovieCleanArch.slnx
dotnet ef database update --project MovieApi.Data --startup-project MovieApi.API -- --environment Development
dotnet run --project MovieApi.API --launch-profile https
```

If EF tools are missing, install them with `dotnet tool install --global dotnet-ef --version 10.0.15`.

In Visual Studio, open MovieCleanArch.slnx and select MovieApi.API as the startup project. Launch profiles open Swagger automatically. With `dotnet run`, open the browser manually:

- HTTPS Swagger: https://localhost:7230/swagger
- HTTP Swagger (http profile): http://localhost:5046/swagger
- OpenAPI document: /openapi/v1.json

Swagger and seed run only in Development. Apply migrations before starting the application. Startup seeds data but does not apply migrations automatically.

## Database and seed

Entities: Movie, Genre, MovieDetail, Actor, MovieActor and Review.

- A genre has many movies; each movie references an existing GenreId.
- A movie has one optional detail record and many reviews.
- MovieActor stores MovieId, ActorId and Role with a composite primary key.
- NormalizeGenres migrates legacy genre strings into Genres before dropping the string column. Its rollback restores genre names. Existing movies and relationships are retained.

Seed data includes The Godfather, The Godfather Part II, The Matrix, The Matrix Reloaded, Forrest Gump and The Green Mile. Multiple actors appear in multiple movies. Genres include Crime, Drama, Sci-Fi and Documentary.

Seed is repeatable. Missing sample records are added; existing real roles are preserved, while empty/Unknown seed roles can be filled. Repeated-start checks preserved 6 movies, 9 actors, 14 links, 8 reviews and 6 detail records, with 4 genres.

## Endpoints

| Method | Route | Purpose |
| --- | --- | --- |
| GET | /api/movies | Paged movies; optional genre, year and actor filters |
| GET | /api/movies/{id} | Movie |
| GET | /api/movies/{id}/details | Movie, details, actors/roles and reviews |
| POST | /api/movies | Create movie |
| PUT | /api/movies/{id} | Update movie |
| PATCH | /api/movies/{id} | Partially update movie and details |
| DELETE | /api/movies/{id} | Delete movie |
| GET | /api/actors | Paged actors |
| GET | /api/actors/{id} | Actor |
| POST | /api/actors | Create actor |
| PUT | /api/actors/{id} | Update actor |
| POST | /api/movies/{movieId}/actors/{actorId} | Link an existing actor with a role |
| GET | /api/movies/{movieId}/reviews | Paged reviews |
| POST | /api/movies/{movieId}/reviews | Add review |
| DELETE | /api/reviews/{id} | Delete review |

### Create or update a movie

Use application/json. Select a GenreId that exists in your database; IDs should not be assumed across databases.

```json
{
  "title": "Example Movie",
  "year": 2024,
  "genreId": 1,
  "duration": 110,
  "budget": 750000
}
```

Budget is optional. PUT preserves the existing detail budget when omitted. Responses include both genreId and the genre name. Creation returns 201 with a Location header; successful updates, actor linking and deletion return an empty 204. Review creation returns 201 without Location because there is no individual-review GET endpoint.

Link actor request: `{ "role": "Lead character" }`.

Review request: `{ "reviewerName": "Alex", "comment": "Enjoyed the story.", "rating": 5 }`.

### Paging

Example: `/api/movies?genre=Crime&year=1972&actor=Pacino&page=1&pageSize=10`.

All list endpoints accept page (default 1) and pageSize (default 10). Sizes above 100 are clamped to 100. Zero/negative values return 400. SQL counts filtered rows before ordered Skip/Take. Empty results have totalPages=0; out-of-range pages contain no items.

ServiceResult.data contains:

```json
{
  "items": [],
  "totalItems": 0,
  "currentPage": 1,
  "totalPages": 0,
  "pageSize": 10
}
```

### JSON Patch

Send PATCH /api/movies/{id} with Content-Type: application/json-patch+json:

```json
[
  { "op": "replace", "path": "/title", "value": "Updated Title" },
  { "op": "replace", "path": "/details/budget", "value": 500000 }
]
```

Editable paths: /title, /year, /genreId, /duration, /details/synopsis, /details/language and /details/budget. IDs and relationship collections are not editable. The six standard operations are supported, with 1–32 operations per request; the final DTO must pass validation. A missing detail record is created only when a detail field is modified, with empty text and zero budget defaults for unspecified detail fields.

Patch operates on a DTO copy. Validation and business rules run before tracked entities are changed, followed by one SaveChangesAsync transaction. Invalid patches do not persist partial changes.

## Business rules

- At most 10 reviews per movie; at most 5 when UTC current year minus Year is greater than 20. Exactly 20 years still allows 10.
- An actor cannot be linked to the same movie twice.
- Budget cannot be negative.
- Documentary movies allow at most 10 actors and a budget of 1,000,000.
- Changing genre/year checks the existing cast, budget and reviews.
- Titles are trimmed and checked for duplicates without case sensitivity; updates exclude the current movie.
- PATCH enforces the same service rules after DTO validation.

The service checks cover normal request flows. Count/title checks are not a database-level concurrency guarantee for simultaneous requests. A production deployment should address concurrent writes explicitly.

## Errors

ServiceResult failures become ProblemDetails. Automatic MVC validation produces ValidationProblemDetails with an errors object. Statuses include 400 for invalid input/rules, 404 for missing resources, 406 for an unsupported Accept format and 415 for an unsupported request Content-Type.

GlobalExceptionHandler logs unexpected exceptions server-side and returns a generic 500 ProblemDetails with traceId, without SQL details or stack traces. Use Accept: application/json for normal requests.

## Tests and verification

```powershell
dotnet test MovieCleanArch.slnx
```

The service test project contains 3 cases: creating a movie with a missing genre is rejected, adding a review beyond the limit is rejected, and linking the same actor twice is rejected. Repository and UnitOfWork mocks keep the tests independent of SQL Server and HTTP. Rejected operations verify that no save occurs; the duplicate-actor test also checks that the original link is unchanged.

Local API checks separately covered CRUD, actor linking, paging, PATCH, ProblemDetails, 201/204, 406/415 and a controlled unexpected-error response. Two seed startups preserved counts and a temporarily customized role; the original role was restored afterward. Temporary API test data was removed. These manual integration checks are separate from the automated unit test suite.

## Reflection

Compared with the original NLayer application, HTTP presentation and service contracts now have dedicated projects, repositories are accessed through UnitOfWork, and controllers use ServiceManager. This makes service rules testable without running a database or web server. The same service contracts can support another presentation layer, while a different persistence implementation can implement the repository contracts. The tradeoff is more projects and interfaces, which should remain focused on actual application needs.