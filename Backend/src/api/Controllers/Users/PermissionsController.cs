using api.Authorization;
using api.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserModule.Application.DTOs.PermissionDTOs.Commands;
using UserModule.Application.Features.Permissions.Commands.CreatePermission;
using UserModule.Application.Features.Permissions.Commands.CreatePermissions;
using UserModule.Application.Features.Permissions.Commands.DeletePermission;
using UserModule.Application.Features.Permissions.Commands.UpdatePermission;
using UserModule.Application.Features.Permissions.Queries.ExistsPermissionByTitle;
using UserModule.Application.Features.Permissions.Queries.GetAllPermissions;
using UserModule.Application.Features.Permissions.Queries.GetPermissionById;
using UserModule.Application.Features.Permissions.Queries.GetPermissionByTitle;

namespace api.Controllers.Users
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PermissionsController(
        ExistsPermissionByTitleHandler existsPermissionByTitleHandler, GetAllPermissionsHandler getAllPermissionsHandler,
        GetPermissionByIdHandler getPermissionByIdHandler, GetPermissionByTitleHandler getPermissionByTitleHandler,
        CreatePermissionHandler createPermissionHandler, DeletePermissionHandler deletePermissionHandler, UpdatePermissionHandler updatePermissionHandler,
        CreatePermissionsHandler createPermissionsHandler
        ) : ControllerBase
    {
        [HttpGet("exists")]
        [Authorize(Policy = PermissionNames.Permissions.View)]
        public async Task<IActionResult> ExisitsPermissionByTitle([FromQuery] string title)
        {
            ExistsPermissionByTitleQuery query = new(title);
            return await existsPermissionByTitleHandler.Handle(query) ? Ok(true) : NotFound(false);
        }

        [HttpGet]
        [Authorize(Policy = PermissionNames.Permissions.View)]
        public async Task<IActionResult> GetPermissions(CancellationToken cancellationToken)
        {
            GetAllPermissionsQuery query = new();
            return Ok(await getAllPermissionsHandler.Handle(query, cancellationToken));
        }

        [HttpGet("{id}")]
        [Authorize(Policy = PermissionNames.Permissions.View)]
        public async Task<IActionResult> GetPermissionById(Guid id, CancellationToken cancellationToken)
        {
            GetPermissionByIdQuery query = new(id);
            var permission = await getPermissionByIdHandler.Handle(query, cancellationToken);

            return permission != null ? Ok(permission) : NotFound("Permission Not Found");
        }

        [HttpGet("title")]
        [Authorize(Policy = PermissionNames.Permissions.View)]
        public async Task<IActionResult> GetPermissionByTitle(string title, CancellationToken cancellationToken)
        {
            GetPermissionByTitleQuery query = new(title);
            var permission = await getPermissionByTitleHandler.Handle(query, cancellationToken);
            return permission != null ? Ok(permission) : NotFound("Permission Not Found");
        }

        [HttpPost]
        [Authorize(Policy = PermissionNames.Permissions.Create)]
        public async Task<IActionResult> CreatePermission([FromBody] CreatePermissionDto dto, CancellationToken cancellationToken)
        {
            CreatePermissionCommand command = new(dto);
            var result = await createPermissionHandler.Handle(command, cancellationToken);
            return this.ToCreatedActionResult(result);
        }

        [HttpPost("bulk")]
        [Authorize(Policy = PermissionNames.Permissions.Create)]
        public async Task<IActionResult> CreatePermissions([FromBody] ICollection<CreatePermissionDto> dtos, CancellationToken cancellationToken)
        {
            CreatePermissionsCommand command = new(dtos);
            var result = await createPermissionsHandler.Handle(command, cancellationToken);
            return this.ToCreatedActionResult(result);
        }

        [HttpPut("{roleId}")]
        [Authorize(Policy = PermissionNames.Permissions.Update)]
        public async Task<IActionResult> UpdatePermission(Guid roleId, [FromBody] UpdatePermissionDto dto, CancellationToken cancellationToken)
        {
            UpdatePermissionCommand command = new(dto);
            var result = await updatePermissionHandler.Handle(roleId, command, cancellationToken);
            return this.ToActionResult(result);
        }

        [HttpDelete("{roleId}")]
        [Authorize(Policy = PermissionNames.Permissions.Delete)]
        public async Task<IActionResult> DeletePermission(Guid roleId, CancellationToken cancellationToken)
        {
            DeletePermissionCommand command = new(roleId);
            var result = await deletePermissionHandler.Handle(command, cancellationToken);
            return this.ToActionResult(result);
        }

    }
}
