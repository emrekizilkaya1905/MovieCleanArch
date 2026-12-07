using Asp.Versioning;
using MovieApi.Core.Common;
using MovieApi.Core.DTOs.Reviews.Create;
using MovieApi.Service.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace MovieApi.Presentation.Controllers;

[ApiVersion(1.0)]
public class ReviewsController(IServiceManager serviceManager) : CustomBaseController
{
    [HttpGet("/api/v{version:apiVersion}/movies/{movieId:int}/reviews")]
    public async Task<IActionResult> GetByMovie([FromRoute] int movieId, [FromQuery] PagingQuery query) =>
        CreateActionResult(await serviceManager.ReviewService.GetByMovieAsync(movieId, query));

    [HttpPost("/api/v{version:apiVersion}/movies/{movieId:int}/reviews")]
    public async Task<IActionResult> Create([FromRoute] int movieId, [FromBody] ReviewCreateDto request) =>
        CreateActionResult(await serviceManager.ReviewService.CreateAsync(movieId, request));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id) =>
        CreateActionResult(await serviceManager.ReviewService.DeleteAsync(id));
}

