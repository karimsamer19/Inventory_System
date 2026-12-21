using api.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace api.Filters;

public class ValidateCurrentUserFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        string? userId = context.HttpContext.User.GetCurrentUserId();

        if (string.IsNullOrWhiteSpace(userId))
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        context.HttpContext.Items["CurrentUserId"] = userId;
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
    }
}