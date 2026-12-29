using Ardalis.Result.AspNetCore;
using Mediator;
using api.Authorization;
using UserModule.Application.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using UserModule.Application.DTOs.UserDTOs.Commands;
using UserModule.Application.DTOs.UserDTOs.Queries;

using UserModule.Application.Features.Users.Commands.ChangeUserRole;
using UserModule.Application.Features.Users.Commands.ChangeUserStatus;
using UserModule.Application.Features.Users.Commands.CreateUser;
using UserModule.Application.Features.Users.Commands.DeleteUser;
using UserModule.Application.Features.Users.Commands.UpdateUser;

using UserModule.Application.Features.Users.Queries.CheckUserEmailExists;
using UserModule.Application.Features.Users.Queries.GetAllUsers;
using UserModule.Application.Features.Users.Queries.GetUserByEmail;
using UserModule.Application.Features.Users.Queries.GetUserById;

namespace api.Controllers.Users;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class UsersController(ISender sender) : ControllerBase
{
    [HttpGet]
    [HasPermission(UserPermissions.UsersView)]
    public async Task<ActionResult<IReadOnlyList<UserResponseDto>>> GetAllUsers(
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new GetAllUsersQuery(), cancellationToken);
        
        return this.ToActionResult(result);
    }

    [HttpGet("exists")]
    [HasPermission(UserPermissions.UsersView)]
    public async Task<ActionResult<bool>> IsUserExistByEmail(
        [FromQuery] string email,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new CheckUserEmailExistsQuery(email), cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("email")]
    [HasPermission(UserPermissions.UsersView)]
    public async Task<ActionResult<UserDetailsDto>> GetUserByEmail(
        [FromQuery] string email,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new GetUserByEmailQuery(email), cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpGet("{id}")]
    [HasPermission(UserPermissions.UsersView)]
    public async Task<ActionResult<UserDetailsDto>> GetUserById(
        [FromRoute] string id,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new GetUserByIdQuery(id), cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPost]
    [HasPermission(UserPermissions.UsersCreate)]
    public async Task<IActionResult> CreateUser(
        [FromBody] CreateUserDto dto,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new CreateUserCommand(dto), cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPatch("{id}")]
    [HasPermission(UserPermissions.UsersUpdate)]
    public async Task<IActionResult> UpdateUserInfo(
        [FromRoute] string id,
        [FromBody] UpdateUserDto dto,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new UpdateUserCommand(id, dto), cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPut("{id}/role")]
    [HasPermission(UserPermissions.UsersUpdate)]
    public async Task<IActionResult> ChangeUserRole(
        [FromRoute] string id,
        [FromBody] ChangeUserRoleDto dto,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new ChangeUserRoleCommand(id, dto), cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpPut("{id}/status")]
    [HasPermission(UserPermissions.UsersUpdate)]
    public async Task<IActionResult> ChangeUserStatus(
        [FromRoute] string id,
        [FromBody] ChangeUserStatusDto dto,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new ChangeUserStatusCommand(id, dto), cancellationToken);

        return this.ToActionResult(result);
    }

    [HttpDelete("{id}")]
    [HasPermission(UserPermissions.UsersDelete)]
    public async Task<IActionResult> DeleteUser(
        [FromRoute] string id,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new DeleteUserCommand(id), cancellationToken);

        return this.ToActionResult(result);
    }
}
