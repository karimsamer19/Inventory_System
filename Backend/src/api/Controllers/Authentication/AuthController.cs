using api.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.DTOs.Authentication.Commands.Login;
using UserModule.Application.DTOs.Authentication.Commands.Register;
using UserModule.Application.DTOs.Authentication.Commands.TokenRefresh;
using UserModule.Application.Features.Authentication.Commands.Login;
using UserModule.Application.Features.Authentication.Commands.Register;
using UserModule.Application.Features.Authentication.Commands.TokenRefresh;
using UserModule.Application.Features.Authentication.Queries.GetCurrentUser;

namespace api.Controllers.Authentication;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class AuthController(
    RegisterHandler registerHandler, LoginHandler loginHandler, RefreshTokenHandler refreshTokenHandler,
    GetCurrentUserHandler getCurrentUserHandler) : ControllerBase
{

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterUserDto dto, CancellationToken cancellationToken)
    {
        RegisterCommand request = new(dto);
        OpreationResult result = await registerHandler.Handle(request, cancellationToken);

        return this.ToActionResult(result);
    }
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginUserDto dto, CancellationToken cancellationToken)
    {
        LoginCommand command = new(dto);
        OpreationResult result = await loginHandler.Handle(command, cancellationToken);
        return this.ToActionResult(result);
    }
    [HttpPost("refresh-token")]
    [AllowAnonymous]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenDto dto, CancellationToken cancellationToken)
    {
        RefreshTokenCommand command = new(dto);
        OpreationResult result = await refreshTokenHandler.Handle(command, cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> GetCurrentUser(CancellationToken cancellationToken)
    {
        GetCurrentUserQuery query = new();
        var result = await getCurrentUserHandler.Handle(query, cancellationToken);

        return this.ToActionResult(result);
    }
}

