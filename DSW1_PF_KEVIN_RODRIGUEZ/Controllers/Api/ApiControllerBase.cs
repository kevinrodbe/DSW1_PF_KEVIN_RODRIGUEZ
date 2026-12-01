using Microsoft.AspNetCore.Mvc;
using DSW1_PF_KEVIN_RODRIGUEZ.Services;

namespace DSW1_PF_KEVIN_RODRIGUEZ.Controllers.Api;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected ActionResult Failure<T>(ServiceResult<T> result)
    {
        var statusCode = result.Status switch
        {
            ResultStatus.NotFound => StatusCodes.Status404NotFound,
            ResultStatus.Conflict => StatusCodes.Status409Conflict,
            ResultStatus.Unavailable => StatusCodes.Status503ServiceUnavailable,
            _ => StatusCodes.Status400BadRequest
        };
        return Problem(statusCode: statusCode, title: result.Error);
    }
}
