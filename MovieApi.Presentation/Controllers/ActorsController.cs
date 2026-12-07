using Asp.Versioning;
using MovieApi.Core.Common;
using MovieApi.Core.DTOs.Actors.AddToMovie;
using MovieApi.Core.DTOs.Actors.Create;
using MovieApi.Core.DTOs.Actors.Update;
using MovieApi.Service.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace MovieApi.Presentation.Controllers;

[ApiVersion(1.0)]
public class ActorsController(IServiceManager serviceManager) : CustomBaseController
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PagingQuery query) =>
        CreateActionResult(await serviceManager.ActorService.GetAllListAsync(query));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int id) =>
        CreateActionResult(await serviceManager.ActorService.GetByIdAsync(id));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ActorCreateDto request) =>
        CreateActionResult(await serviceManager.ActorService.CreateAsync(request));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] ActorUpdateDto request) =>
        CreateActionResult(await serviceManager.ActorService.UpdateAsync(id, request));

    [HttpPost("/api/v{version:apiVersion}/movies/{movieId:int}/actors/{actorId:int}")]
    public async Task<IActionResult> AddToMovie(
        [FromRoute] int movieId,
        [FromRoute] int actorId,
        [FromBody] AddActorToMovieDto request) =>
        CreateActionResult(await serviceManager.ActorService.AddToMovieAsync(movieId, actorId, request));
}


