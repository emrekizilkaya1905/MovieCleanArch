# REST API

Base URL when running the HTTPS profile locally: `https://localhost:7230`.
Send `Accept: application/json`. IDs in examples refer to sample data; select IDs present in your database.

## Versions

V1 exposes the full API. V2 currently exposes only `GET /api/v2/movies/{id}` with a different genre response. Unversioned routes such as `/api/movies` are not available.

| Method | V1 route | Purpose |
| --- | --- | --- |
| GET | /api/v1/movies | Paged movies and filters |
| GET | /api/v1/movies/{id} | Single movie |
| GET | /api/v1/movies/{id}/details | Details, cast roles and reviews |
| POST | /api/v1/movies | Create movie |
| PUT | /api/v1/movies/{id} | Update movie |
| PATCH | /api/v1/movies/{id} | Partially update movie and details |
| DELETE | /api/v1/movies/{id} | Delete movie |
| GET | /api/v1/actors | Paged actors |
| GET | /api/v1/actors/{id} | Single actor |
| POST | /api/v1/actors | Create actor |
| PUT | /api/v1/actors/{id} | Update actor |
| POST | /api/v1/movies/{movieId}/actors/{actorId} | Link an existing actor with a role |
| GET | /api/v1/movies/{movieId}/reviews | Paged reviews |
| POST | /api/v1/movies/{movieId}/reviews | Create review |
| DELETE | /api/v1/reviews/{id} | Delete review |

## Filtering and paging

```http
GET /api/v1/movies?genre=Crime&year=1972&actor=Pacino&page=1&pageSize=10
```

`page` defaults to 1; `pageSize` defaults to 10 and is capped at 100. Zero or negative values return 400. All list responses contain `data.items`, `totalItems`, `currentPage`, `totalPages` and `pageSize`. Filters apply before counting and paging.

## Create or update a movie

POST `/api/v1/movies` or PUT `/api/v1/movies/{id}`, with `Content-Type: application/json`:

```json
{
  "title": "Example Movie",
  "year": 2024,
  "genreId": 1,
  "duration": 110,
  "budget": 750000
}
```

Genre must already exist. Duration is in minutes. Budget is optional; omitting it in PUT preserves the existing budget. POST returns 201 with a Location address. PUT returns an empty 204.

## Link an actor

POST `/api/v1/movies/1/actors/1`:

```json
{ "role": "Michael Corleone" }
```

Both movie and actor must exist. Duplicate links return 400; successful linking returns 204.

## Add a review

POST `/api/v1/movies/1/reviews`:

```json
{ "reviewerName": "Alex", "comment": "A memorable film.", "rating": 5 }
```

Rating must be 1–5. Success returns 201 without Location; there is no individual-review GET endpoint.

## JSON Patch

PATCH `/api/v1/movies/1`, with `Content-Type: application/json-patch+json`:

```json
[
  { "op": "replace", "path": "/title", "value": "Updated Title" },
  { "op": "replace", "path": "/details/budget", "value": 500000 }
]
```

Editable paths: `/title`, `/year`, `/genreId`, `/duration`, `/details/synopsis`, `/details/language`, `/details/budget`. The final values must satisfy validation and business rules. Failed operations do not persist partial changes. A missing detail record is created only when a detail field is modified.

## Compare v1 and v2

GET `/api/v1/movies/1` includes these fields within `data`:

```json
{ "genreId": 1, "genre": "Crime" }
```

GET `/api/v2/movies/1` instead includes:

```json
{ "genre": { "id": 1, "name": "Crime" } }
```

The other movie fields and ServiceResult envelope remain. Both versions use the same database. V2 does not provide movie lists, writes or actor/review routes.

## Errors

| Status | Meaning |
| --- | --- |
| 400 | Invalid input, patch or business rule |
| 404 | Resource or supported route/version not found |
| 406 | Unsupported Accept format |
| 415 | Unsupported request Content-Type |
| 500 | Unexpected error; use traceId to correlate server logs |

Errors use ProblemDetails; automatic request validation uses ValidationProblemDetails with an `errors` object. Successful updates and deletes return 204 without a body.