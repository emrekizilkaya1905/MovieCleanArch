using MovieApi.Core;
using System.Net;
using Microsoft.AspNetCore.Mvc;

namespace MovieApi.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class CustomBaseController : ControllerBase
{
    [NonAction]
    public IActionResult CreateActionResult<T>(ServiceResult<T> result)
    {
        if (result.Status == HttpStatusCode.NoContent)
        {
            return NoContent();
        }

        if (result.Status == HttpStatusCode.Created && !string.IsNullOrWhiteSpace(result.UrlAsCreated))
        {
            return Created(result.UrlAsCreated, result);
        }

        return StatusCode((int)result.Status, result);
    }

    [NonAction]
    public IActionResult CreateActionResult(ServiceResult result)
    {
        if (result.Status == HttpStatusCode.NoContent)
        {
            return NoContent();
        }

        return StatusCode((int)result.Status, result);
    }
}

