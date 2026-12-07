using MovieApi.Core;
using System.Net;
using Microsoft.AspNetCore.Mvc;

namespace MovieApi.Presentation.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
public abstract class CustomBaseController : ControllerBase
{
    [NonAction]
    public IActionResult CreateActionResult<T>(ServiceResult<T> result)
    {
        if (result.IsFail)
            return Problem(statusCode: (int)result.Status, title: "Request failed", detail: string.Join(" ", result.ErrorMessages ?? []));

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
        if (result.IsFail)
            return Problem(statusCode: (int)result.Status, title: "Request failed", detail: string.Join(" ", result.ErrorMessages ?? []));

        if (result.Status == HttpStatusCode.NoContent)
        {
            return NoContent();
        }

        return StatusCode((int)result.Status, result);
    }
}

