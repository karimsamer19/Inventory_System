using Microsoft.AspNetCore.Mvc;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Common.Results.Helpers;

namespace api.Extensions;

public static class OperationResultExtensions
{
    public static IActionResult ToActionResult(this ControllerBase controller, OpreationResult result)
    {
        return result.Status switch
        {
            EnOpreationResults.Success => controller.Ok(result),
            EnOpreationResults.Failed => controller.BadRequest(result),
            EnOpreationResults.NotFound => controller.NotFound(result),
            EnOpreationResults.Conflict => controller.Conflict(result),
            _ => controller.StatusCode(StatusCodes.Status500InternalServerError)
        };
    }
    public static IActionResult ToCreatedActionResult(this ControllerBase controller, OpreationResult result)
    {
        return result.Status == EnOpreationResults.Success
            ? controller.StatusCode(StatusCodes.Status201Created, result)
            : controller.ToActionResult(result);
    }
}