using api.Authorization;
using api.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Common.Results.Helpers;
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
public class RolesController(
    ExistsRoleByTitleHandler existsRoleByTitleHandler, GetRoleByTitleHandler getRoleByTitleHandler,
    GetAllRolesHandler allRolesHandler, GetRoleByIdHandler getRoleByIdHandler,
    CreateRoleHandler _createHandler, UpdateRoleHandler updateRoleHandler, DeleteRoleHandler _deleteHandler,
    AddPermissionToRoleHandler addPermissionToRoleHandler, AddPermissionsToRoleHandler addPermissionsToRoleHandler, RemovePermissionToRoleHandler removePermissionToRoleHandler
    ) : ControllerBase
{
    [HttpGet]
    [Authorize(PermissionNames.Roles.View)]
    public async Task<IActionResult> GetRoles(CancellationToken cancellationToken)
    {
        GetAllRolesQuery query = new();
        return Ok(await allRolesHandler.Handle(query, cancellationToken));
    }

    [HttpGet("{id:guid}")]
    [Authorize(PermissionNames.Roles.View)]
    public async Task<IActionResult> GetRoleById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        GetRoleByIdQuery query = new(id);
        GetRoleDto? role = await getRoleByIdHandler.Handle(query, cancellationToken);
        return role != null ? Ok(role) : NotFound("Role Not Found :(");
    }

    [HttpGet("exists")]
    [Authorize(PermissionNames.Roles.View)]
    public async Task<IActionResult> ExistsRoleByTitle([FromQuery] string title)
    {
        ExistsRoleByTitleQuery query = new(title);
        return await existsRoleByTitleHandler.Handle(query) ? Ok(true) : NotFound(false);
    }

    [HttpGet("title")]
    [Authorize(PermissionNames.Roles.View)]
    public async Task<IActionResult> GetRoleByTitle([FromQuery] string title)
    {
        GetRoleByTitleQuery query = new(title);
        var role = await getRoleByTitleHandler.Handle(query);
        return role != null ? Ok(role) : NotFound("Role not found");
    }

    [HttpPost]
    [Authorize(PermissionNames.Roles.Create)]
    public async Task<IActionResult> CreateRole(
        [FromBody] CreateRoleDto dto, CancellationToken cancellationToken)
    {
        CreateRoleCommand request = new(dto);
        OpreationResult result = await _createHandler.Handle(request, cancellationToken);

        return this.ToCreatedActionResult(result);
    }

    [HttpPut("{roleId}")]
    [Authorize(PermissionNames.Roles.Update)]
    public async Task<IActionResult> UpdateRole(
        [FromRoute] Guid roleId, [FromBody] UpdateRoleDto dto, CancellationToken cancellationToken)
    {
        UpdateRoleCommand command = new(dto);
        OpreationResult result = await updateRoleHandler.Handle(roleId, command, cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(PermissionNames.Roles.Delete)]
    public async Task<IActionResult> DeleteRole([FromRoute] Guid id, CancellationToken cancellationToken)
    {

        DeleteRoleCommand command = new(id);
        OpreationResult result = await _deleteHandler.Handle(command, cancellationToken);

        return this.ToActionResult(result);

    }

    [HttpPost("{roleId:guid}/permissions/{permissionId:guid}")]
    [Authorize(PermissionNames.Roles.ManagePermissions)]
    public async Task<IActionResult> AddPermissionToRole(
        [FromRoute] Guid roleId, [FromRoute] Guid permissionId, CancellationToken cancellationToken)
    {
        AddPermissionToRoleDto dto = new(roleId, permissionId);
        AddPermissionToRoleCommand command = new(dto);
        var result = await addPermissionToRoleHandler.Handle(command, cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPost("{roleId:guid}/permissions")]
    [Authorize(PermissionNames.Roles.ManagePermissions)]
    public async Task<IActionResult> AddPermissionsToRole([FromRoute] Guid roleId,
        [FromBody] ICollection<Guid> permissionsId, CancellationToken cancellationToken)
    {
        var command = new AddPermissionsToRoleCommand(roleId, permissionsId);
        var result = await addPermissionsToRoleHandler.Handle(command, cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpDelete("{roleId:guid}/permissions/{permissionId:guid}")]
    [Authorize(PermissionNames.Roles.ManagePermissions)]
    public async Task<IActionResult> DeletePermissionToRole(
        [FromRoute] Guid roleId, [FromRoute] Guid permissionId, CancellationToken cancellationToken)
    {
        RemovePermissionToRoleDto dto = new(roleId, permissionId);
        RemovePermissionToRoleCommand command = new(dto);
        var result = await removePermissionToRoleHandler.Handle(command, cancellationToken);
        return this.ToActionResult(result);
    }
}

