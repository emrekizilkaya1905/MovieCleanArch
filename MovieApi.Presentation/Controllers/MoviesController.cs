using Asp.Versioning;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using MovieApi.Core.DTOs.Movies.Patch;
using MovieApi.Core.DTOs.Movies;
using MovieApi.Core.Common;
using MovieApi.Core.DTOs.Movies.Create;
using MovieApi.Core.DTOs.Movies.Update;
using MovieApi.Core.Entities;
using MovieApi.Service.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace MovieApi.Presentation.Controllers;

[ApiVersion(1.0)]
public class MoviesController(IServiceManager serviceManager) : CustomBaseController
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] MovieQuery query) =>
        CreateActionResult(await serviceManager.MovieService.GetAllListAsync(query));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int id) =>
        CreateActionResult(await serviceManager.MovieService.GetByIdAsync(id));

    [HttpGet("{id:int}/details")]
    public async Task<IActionResult> GetDetails([FromRoute] int id) =>
        CreateActionResult(await serviceManager.MovieService.GetDetailsAsync(id));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] MovieCreateDto request) =>
        CreateActionResult(await serviceManager.MovieService.CreateAsync(request));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] MovieUpdateDto request) =>
        CreateActionResult(await serviceManager.MovieService.UpdateAsync(id, request));

    [HttpPatch("{id:int}")]
    [Consumes("application/json-patch+json")]
    public async Task<IActionResult> Patch([FromRoute] int id, [FromBody] JsonPatchDocument<MoviePatchDto> patch) =>
        CreateActionResult(await serviceManager.MovieService.PatchAsync(id, patch));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id) =>
        CreateActionResult(await serviceManager.MovieService.DeleteAsync(id));

}


