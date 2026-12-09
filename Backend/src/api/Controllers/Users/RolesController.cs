using Microsoft.AspNetCore.Mvc;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.DTOs.RoleDTOs.Commands;
using UserModule.Application.Features.Roles.Commands.CreateRole;
using UserModule.Application.Features.Roles.Commands.DeleteRole;
using UserModule.Application.Features.Roles.Queries.GetAllRoles;

namespace api.Controllers.Users
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController(
        CreateRoleHandler _createHandler, GetAllRolesHandler allRolesHandler, DeleteRoleHandler _deleteHandler) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetRoles(CancellationToken cancellationToken)
        {
            return Ok(await allRolesHandler.Handle(cancellationToken));
        }
        [HttpPost]
        public async Task<IActionResult> CreateRole([FromBody] CreateRoleDto dto, CancellationToken cancellationToken)
        {
            CreateRoleCommand request = new(dto);
            OpreationResult result = await _createHandler.Handle(request, cancellationToken);

            return result.Status switch
            {
                EnOpreationResults.Success => StatusCode(StatusCodes.Status201Created, result),
                EnOpreationResults.Failed => BadRequest(result),
                EnOpreationResults.NotFound => NotFound(result),
                EnOpreationResults.Conflict => Conflict(result),
                _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteRole([FromRoute] Guid id, CancellationToken cancellationToken)
        {

            DeleteRoleCommand command = new(id);
            OpreationResult result = await _deleteHandler.Handle(command, cancellationToken);

            return result.Status switch
            {
                EnOpreationResults.Success => Ok( result),
                EnOpreationResults.Failed => BadRequest(result),
                EnOpreationResults.NotFound => NotFound(result),
                EnOpreationResults.Conflict => Conflict(result),
                _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }
    }
}
