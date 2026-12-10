using api.Extensions;
using Microsoft.AspNetCore.Mvc;
using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.DTOs.Authentication.Commands.Login;
using UserModule.Application.DTOs.Authentication.Commands.Register;
using UserModule.Application.DTOs.Authentication.Commands.TokenRefresh;
using UserModule.Application.Features.Authentication.Commands.Login;
using UserModule.Application.Features.Authentication.Commands.Register;
using UserModule.Application.Features.Authentication.Commands.TokenRefresh;

namespace api.Controllers.Authentication
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(
        RegisterHandler registerHandler, LoginHandler loginHandler, RefreshTokenHandler refreshTokenHandler) : ControllerBase
    {

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterUserDto dto, CancellationToken cancellationToken)
        {
            RegisterCommand request = new(dto);
            OpreationResult result = await registerHandler.Handle(request, cancellationToken);

            return this.ToActionResult(result);
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginUserDto dto, CancellationToken cancellationToken)
        {
            LoginCommand command = new(dto);
            OpreationResult result = await loginHandler.Handle(command, cancellationToken);
            return this.ToActionResult(result);
        }
        [HttpPost("refresh-token")]
        public async Task<IActionResult> Login([FromBody] RefreshTokenDto dto, CancellationToken cancellationToken)
        {
            RefreshTokenCommand command = new(dto);
            OpreationResult result = await refreshTokenHandler.Handle(command, cancellationToken);
            return this.ToActionResult(result);
        }
    }
}
