using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using UserModule.Application.Interfaces.Identity;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor)
    : ICurrentUserService
{
    private ClaimsPrincipal? User =>
        httpContextAccessor.HttpContext?.User;

    public string? UserId =>
        User?.FindFirstValue(ClaimTypes.NameIdentifier);

    public bool IsAuthenticated =>
        User?.Identity?.IsAuthenticated ?? false;
}