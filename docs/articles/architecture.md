# Architecture

Movie API separates HTTP presentation, application behavior and database access across six projects.

| Project | Responsibility |
| --- | --- |
| MovieApi.Core | Entities, DTOs, repository contracts, IUnitOfWork, ServiceResult and paging models |
| MovieApi.Service.Contracts | Service interfaces and IServiceManager |
| MovieApi.Services | Business rules, service implementations, validators and mapping |
| MovieApi.Data | EF Core context, repositories, UnitOfWork, configuration, migration and seed |
| MovieApi.Presentation | Versioned controllers and CustomBaseController |
| MovieApi.API | Startup, dependency registration, OpenAPI and central exception handling |

## Follow a request

[![GET movie request with controller, service and repository code excerpts.](../images/movie-request-flow.png)](../images/movie-request-flow.png)

This diagram follows `GET /api/v1/movies/1`. Arrows represent runtime calls through interfaces, not project dependencies. Click the image to enlarge it.

```text
HTTP request
    → Controller
    → IServiceManager
    → Service
    → IUnitOfWork / Repository
    → AppDbContext
    → SQL Server
```

Controllers use IServiceManager rather than DbContext or repositories. Services enforce business rules and call repository contracts. Repositories execute EF Core queries. Scoped repositories and UnitOfWork share one context; SaveChangesAsync is the persistence boundary.

Services return ServiceResult. CustomBaseController produces HTTP responses and converts failures to ProblemDetails. GlobalExceptionHandler logs unexpected exceptions and returns a generic 500 response with traceId.

## Data relationships

- A Genre can have many Movies; a Movie references one existing genre.
- A Movie has optional MovieDetails and multiple Reviews.
- Actors and Movies have a many-to-many relationship through MovieActor.
- MovieActor stores the role and uses MovieId + ActorId as its composite primary key.

## Business rules

- At most 10 reviews per movie; at most 5 when current UTC year minus Year is greater than 20.
- No duplicate movie–actor links.
- Nonnegative budget.
- Documentary movies allow at most 10 actors and a budget of 1,000,000.
- Titles are trimmed and checked for duplicates without case sensitivity.
- Genre/year updates validate the existing cast, budget and reviews.
- PATCH validates a DTO copy before updating tracked entities and saving once.

These service checks cover normal request flows. Additional concurrency controls would be needed to guarantee count/title limits under simultaneous writes.

## Versions and tests

V1 and v2 share persistence and business logic. V2 adds a response DTO with a nested genre; it does not duplicate the database.

The three isolated service tests cover missing genre, review limit and duplicate actor linking. See [Quick Start](getting-started.md) for the test command and [.NET Reference](../reference.md) for generated C# documentation.