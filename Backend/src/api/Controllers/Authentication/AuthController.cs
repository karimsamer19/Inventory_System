using Ardalis.Result.AspNetCore;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


using UserModule.Application.DTOs.Authentication.Commands.Login;
using UserModule.Application.DTOs.Authentication.Commands.Register;
using UserModule.Application.DTOs.Authentication.Commands.TokenRefresh;
using UserModule.Application.DTOs.Authentication.Queries.GetCurrentUser;
using UserModule.Application.Features.Authentication.Commands.Login;
using UserModule.Application.Features.Authentication.Commands.Register;
using UserModule.Application.Features.Authentication.Commands.TokenRefresh;
using UserModule.Application.Features.Authentication.Queries.GetCurrentUser;

namespace api.Controllers.Authentication;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class AuthController(ISender sender) : ControllerBase
{
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterUserDto dto, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new RegisterCommand(dto), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginUserDto dto, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new LoginCommand(dto), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpPost("refresh-token")]
    [AllowAnonymous]
    public async Task<ActionResult<RefreshTokenResponseDto>> RefreshToken([FromBody] RefreshTokenDto dto, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new RefreshTokenCommand(dto), cancellationToken);
        return this.ToActionResult(result);
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<GetCurrentUserResponseDto>> GetCurrentUser(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetCurrentUserQuery(), cancellationToken);
        return this.ToActionResult(result);
    }
}
