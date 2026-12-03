using MovieApi.Core.DTOs.Reviews.Create;
using MovieApi.Service.Contracts.Reviews;
using Microsoft.AspNetCore.Mvc;

namespace MovieApi.Presentation.Controllers;

public class ReviewsController(IReviewService reviewService) : CustomBaseController
{
    [HttpGet("/api/movies/{movieId:int}/reviews")]
    public async Task<IActionResult> GetByMovie([FromRoute] int movieId) =>
        CreateActionResult(await reviewService.GetByMovieAsync(movieId));

    [HttpPost("/api/movies/{movieId:int}/reviews")]
    public async Task<IActionResult> Create([FromRoute] int movieId, [FromBody] ReviewCreateDto request) =>
        CreateActionResult(await reviewService.CreateAsync(movieId, request));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id) =>
        CreateActionResult(await reviewService.DeleteAsync(id));
}

