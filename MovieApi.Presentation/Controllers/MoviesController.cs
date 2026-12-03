using MovieApi.Core.DTOs.Movies.Create;
using MovieApi.Core.DTOs.Movies.Update;
using MovieApi.Core.Entities;
using MovieApi.Service.Contracts.Movies;
using Microsoft.AspNetCore.Mvc;

namespace MovieApi.Presentation.Controllers;

public class MoviesController(IMovieService movieService) : CustomBaseController
{
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? genre = null,
        [FromQuery] int? year = null,
        [FromQuery] string? actor = null) =>
        CreateActionResult(await movieService.GetAllListAsync(genre, year, actor));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int id) =>
        CreateActionResult(await movieService.GetByIdAsync(id));

    [HttpGet("{id:int}/details")]
    public async Task<IActionResult> GetDetails([FromRoute] int id) =>
        CreateActionResult(await movieService.GetDetailsAsync(id));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] MovieCreateDto request) =>
        CreateActionResult(await movieService.CreateAsync(request));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] MovieUpdateDto request) =>
        CreateActionResult(await movieService.UpdateAsync(id, request));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id) =>
        CreateActionResult(await movieService.DeleteAsync(id));

}


