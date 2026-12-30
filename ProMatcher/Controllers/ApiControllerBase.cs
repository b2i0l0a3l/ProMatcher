using Microsoft.AspNetCore.Mvc;
using ProMatcher.Core.Common;

namespace ProMatcher.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected IActionResult HandleResult(Result result)
    {
        if (result.IsSuccess)
            return NoContent();

        return HandleError(result.Error!);
    }

    protected IActionResult HandleResult<T>(Result<T> result)
    {
        if (result.IsSuccess)
            return Ok(result.Value);

        return HandleError(result.Error!);
    }

    private IActionResult HandleError(Error error) => error.Type switch
    {
        ErrorType.NotFound => NotFound(new { error.Id, error.Description }),
        ErrorType.Validation => BadRequest(new { error.Id, error.Description }),
        ErrorType.Unauthorized => Unauthorized(new { error.Id, error.Description }),
        _ => StatusCode(StatusCodes.Status500InternalServerError, new { error.Id, error.Description })
    };
}
