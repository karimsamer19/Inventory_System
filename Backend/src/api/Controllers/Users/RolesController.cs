using api.Authorization;
using Ardalis.Result.AspNetCore;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserModule.Application.Authorization;
using UserModule.Application.DTOs.RoleDTOs.Commands;
using UserModule.Application.DTOs.RoleDTOs.Queries;
using UserModule.Application.Features.Roles.Commands.AddPermissionsToRole;
using UserModule.Application.Features.Roles.Commands.AddPermissionToRole;
using UserModule.Application.Features.Roles.Commands.CreateRole;
using UserModule.Application.Features.Roles.Commands.DeleteRole;
using UserModule.Application.Features.Roles.Commands.RemovePermissionToRole;
using UserModule.Application.Features.Roles.Commands.UpdateRole;
using UserModule.Application.Features.Roles.Queries.ExistsRoleByTitle;
using UserModule.Application.Features.Roles.Queries.GetAllRoles;
using UserModule.Application.Features.Roles.Queries.GetRoleById;
using UserModule.Application.Features.Roles.Queries.GetRoleByTitle;

namespace api.Controllers.Users;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class RolesController(ISender sender) : ControllerBase
{
    [HttpGet]
    [HasPermission(UserPermissions.RolesView)]
    public async Task<ActionResult<IReadOnlyList<GetRoleDto>>> GetRoles(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetAllRolesQuery(), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpGet("{id:guid}")]
    [HasPermission(UserPermissions.RolesView)]
    public async Task<ActionResult<GetDetailsRoleDto>> GetRoleById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetRoleByIdQuery(id), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpGet("exists")]
    [HasPermission(UserPermissions.RolesView)]
    public async Task<ActionResult<bool>> ExistsRoleByTitle([FromQuery] string title, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new ExistsRoleByTitleQuery(title), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpGet("title")]
    [HasPermission(UserPermissions.RolesView)]
    public async Task<ActionResult<GetRoleDto>> GetRoleByTitle([FromQuery] string title, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetRoleByTitleQuery(title), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPost]
    [HasPermission(UserPermissions.RolesCreate)]
    public async Task<IActionResult> CreateRole([FromBody] CreateRoleDto dto, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new CreateRoleCommand(dto), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPut("{roleId:guid}")]
    [HasPermission(UserPermissions.RolesUpdate)]
    public async Task<IActionResult> UpdateRole([FromRoute] Guid roleId, [FromBody] UpdateRoleDto dto, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new UpdateRoleCommand(roleId, dto), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpDelete("{id:guid}")]
    [HasPermission(UserPermissions.RolesDelete)]
    public async Task<IActionResult> DeleteRole([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteRoleCommand(id), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPost("{roleId:guid}/permissions/{permission}")]
    [HasPermission(UserPermissions.RolesManagePermissions)]
    public async Task<IActionResult> AddPermissionToRole([FromRoute] Guid roleId, [FromRoute] string permission, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new AddPermissionToRoleCommand(new AddPermissionToRoleDto(roleId, permission)), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPost("{roleId:guid}/permissions")]
    [HasPermission(UserPermissions.RolesManagePermissions)]
    public async Task<IActionResult> AddPermissionsToRole([FromRoute] Guid roleId, [FromBody] ICollection<string> permissions, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new AddPermissionsToRoleCommand(roleId, permissions), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpDelete("{roleId:guid}/permissions/{permission}")]
    [HasPermission(UserPermissions.RolesManagePermissions)]
    public async Task<IActionResult> DeletePermissionToRole([FromRoute] Guid roleId, [FromRoute] string permission, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new RemovePermissionToRoleCommand(new RemovePermissionToRoleDto(roleId, permission)), cancellationToken);
        return this.ToActionResult(result);
    }
}
