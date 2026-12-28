using api.Authorization;
using BuildingBlocks.Application.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserModule.Application.Authorization;

namespace api.Controllers.Users;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class PermissionsController(IEnumerable<IPermissionProvider> permissionProviders) : ControllerBase
{
    [HttpGet]
    [HasPermission(UserPermissions.PermissionsView)]
    public IActionResult GetPermissions()
    {
        var permissions = permissionProviders
            .SelectMany(p => p.Permissions)
            .Distinct(StringComparer.Ordinal)
            .OrderBy(p => p, StringComparer.Ordinal)
            .ToList();

        return Ok(permissions);
    }
}
