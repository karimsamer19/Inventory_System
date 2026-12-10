using api.Authorization;
using api.Controllers.Authentication;
using api.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserModule.Application.Common.Results.Helpers;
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
// [Authorize]
public class UsersController(
    CheckUserEmailExistsHandler checkUserEmailHandler, GetAllUsersHandler usersHandler,
    GetUserbyEmailHandler getUserByEmailHandler, GetUserByIdHandler getUserByIdHandler,
    ChangeUserRoleHandler changeUserRoleHandler, ChangeUserStatusHandler changeUserStatusHandler, CreateUserHandler createUserHandler,
    DeleteUserHandler deleteUserHandler, UpdateUserHandler updateUserHandler) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = PermissionNames.Users.View)]
    public async Task<IActionResult> GetAllUsers(CancellationToken cancellationToken)
    {
        return Ok(await usersHandler.Handle(cancellationToken));
    }
    [HttpGet("exists")]
    [Authorize(Policy = PermissionNames.Users.View)]
    public async Task<IActionResult> IsUserExistByEmail([FromQuery] string email, CancellationToken cancellationToken)
    {
        CheckUserEmailExistsQuery query = new(email);
        bool exists = await checkUserEmailHandler.Handle(query, cancellationToken);
        return exists ? Ok(true) : NotFound(false);
    }
    [HttpGet("email")]
    [Authorize(Policy = PermissionNames.Users.View)]
    public async Task<IActionResult> GetUserByEmail(
        [FromQuery] string email, CancellationToken cancellationToken)
    {
        GetUserByEmailQuery query = new(email);
        UserDetailsDto? user = await getUserByEmailHandler.Handle(query, cancellationToken);

        return user != null ? Ok(user) : NotFound("User Not Found");
    }

    [HttpGet("{id}")]
    [Authorize(Policy = PermissionNames.Users.View)]
    public async Task<IActionResult> GetUserById(
        [FromRoute] string id, CancellationToken cancellationToken)
    {
        GetUserByIdQuery query = new(id);
        UserDetailsDto? user = await getUserByIdHandler.Handle(query, cancellationToken);

        return user != null ? Ok(user) : NotFound("User Not Found");
    }

    [HttpPost]
    [Authorize(Policy = PermissionNames.Users.Create)]
    public async Task<IActionResult> CreateUser(
        [FromBody] CreateUserDto dto, CancellationToken cancellationToken
    )
    {
        CreateUserCommand command = new(dto);
        var result = await createUserHandler.Handle(command, cancellationToken);
        return this.ToCreatedActionResult(result);
    }
    [HttpPatch("{id}")]
    [Authorize(Policy = PermissionNames.Users.Update)]
    public async Task<IActionResult> UpdateUserInfo(
        [FromRoute] string id, [FromBody] UpdateUserDto dto, CancellationToken cancellationToken)
    {
        UpdateUserCommand command = new(id, dto);
        var result = await updateUserHandler.Handle(command, cancellationToken);
        return this.ToActionResult(result);
    }
    [HttpPut("{id}/role")]
    [Authorize(Policy = PermissionNames.Users.Update)]
    public async Task<IActionResult> ChangeUserRole([FromRoute] string id, [FromBody] ChangeUserRoleDto dto, CancellationToken cancellationToken)
    {
        ChangeUserRoleCommand command = new(dto);
        var result = await changeUserRoleHandler.Handle(id, command, cancellationToken);
        return this.ToActionResult(result);
    }
    [HttpPut("{id}/status")]
    [Authorize(Policy = PermissionNames.Users.Update)]
    public async Task<IActionResult> ChangeUserStatus([FromRoute] string id, [FromBody] ChangeUserStatusDto dto, CancellationToken cancellationToken)
    {
        ChangeUserStatusCommand command = new(dto);
        var result = await changeUserStatusHandler.Handle(id, command, cancellationToken);
        return this.ToActionResult(result);
    }
    [HttpDelete("{id}")]
    [Authorize(Policy = PermissionNames.Users.Delete)]
    public async Task<IActionResult> DeleteUser([FromRoute] string id, CancellationToken cancellationToken)
    {
        DeleteUserCommand command = new(id);
        var result = await deleteUserHandler.Handle(command, cancellationToken);
        return this.ToActionResult(result);
    }
}

