---
title: Movie API
_layout: landing
_disableToc: true
_disableBreadcrumb: true
_disableAffix: true
---

<div class="movie-hero">
<p class="movie-eyebrow">.NET 10 · CLEAN ARCHITECTURE · API V1 + V2</p>
<h1>Every movie has a story.<br>Explore it through an API.</h1>
<p class="movie-lead">Browse movies, explore cast roles, and read reviews. A .NET 10 REST API with filtering, pagination and versioned responses.</p>
<div class="movie-actions">
<a class="btn movie-primary" href="articles/getting-started.md">Quick Start <span aria-hidden="true">→</span></a>
<a class="btn btn-outline-secondary" href="articles/rest-api.md">Explore REST API</a>
</div>
</div>

## Your first request

Find crime movies from 1972 featuring an actor whose name contains `Pacino`.
**Run the API locally first.** This documentation site does not host the API or its database.

```http
GET https://localhost:7230/api/v1/movies?genre=Crime&year=1972&actor=Pacino&page=1&pageSize=10
Accept: application/json
```

Returns a paged list of matching movies. Example using the development seed:

```json
{
  "data": {
    "items": [
      {
        "id": 1,
        "title": "The Godfather",
        "year": 1972,
        "genreId": 1,
        "genre": "Crime",
        "duration": 175
      }
    ],
    "totalItems": 1,
    "currentPage": 1,
    "totalPages": 1,
    "pageSize": 10
  },
  "errorMessages": null
}
```

## How a request travels through the architecture

The example below follows `GET /api/v1/movies/1` through the actual controller, service and repository. Code excerpts are shortened for readability; arrows show runtime calls, not project references.

[![A movie request flows from MoviesController through MovieService and repository contracts to MovieRepository, then returns a DTO as 200 OK or a 404 ProblemDetails response.](images/movie-request-flow.png)](images/movie-request-flow.png)

[Explore the architecture](articles/architecture.md). Open the image to view the code at full size.

<div class="movie-cards">
<a class="movie-card" href="articles/rest-api.md"><span class="movie-card-label">01 / USE IT</span><h3>REST API</h3><p>Endpoints, request bodies, paging and the difference between v1 and v2.</p><span>Explore endpoints →</span></a>
<a class="movie-card" href="articles/architecture.md"><span class="movie-card-label">02 / UNDERSTAND IT</span><h3>Architecture</h3><p>Six projects, a clear request flow and business rules in the service layer.</p><span>Follow a request →</span></a>
<a class="movie-card" href="reference.md"><span class="movie-card-label">03 / BUILD WITH IT</span><h3>.NET Reference</h3><p>Generated documentation for C# types, service contracts and repositories.</p><span>Browse the code reference →</span></a>
</div>

<p class="movie-source"><a href="https://github.com/emrekizilkaya1905/MovieCleanArch">View source on GitHub ↗</a></p>