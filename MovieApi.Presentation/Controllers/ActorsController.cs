using MovieApi.Core.DTOs.Actors.AddToMovie;
using MovieApi.Core.DTOs.Actors.Create;
using MovieApi.Core.DTOs.Actors.Update;
using MovieApi.Service.Contracts.Actors;
using Microsoft.AspNetCore.Mvc;

namespace MovieApi.Presentation.Controllers;

public class ActorsController(IActorService actorService) : CustomBaseController
{
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        CreateActionResult(await actorService.GetAllListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int id) =>
        CreateActionResult(await actorService.GetByIdAsync(id));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ActorCreateDto request) =>
        CreateActionResult(await actorService.CreateAsync(request));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] ActorUpdateDto request) =>
        CreateActionResult(await actorService.UpdateAsync(id, request));

    [HttpPost("/api/movies/{movieId:int}/actors/{actorId:int}")]
    public async Task<IActionResult> AddToMovie(
        [FromRoute] int movieId,
        [FromRoute] int actorId,
        [FromBody] AddActorToMovieDto request) =>
        CreateActionResult(await actorService.AddToMovieAsync(movieId, actorId, request));
}


