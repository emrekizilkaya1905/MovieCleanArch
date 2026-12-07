using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using MovieApi.Service.Contracts;
namespace MovieApi.Presentation.Controllers.V2;

[ApiVersion(2.0)]
public class MoviesController(IServiceManager serviceManager) : CustomBaseController
{
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int id) =>
        CreateActionResult(await serviceManager.MovieService.GetByIdV2Async(id));
}