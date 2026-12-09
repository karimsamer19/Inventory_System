using Microsoft.AspNetCore.Mvc;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.DTOs.Authentication.Commands.Register;
using UserModule.Application.Features.Authentication.Commands.Register;

namespace api.Controllers.Authentication
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(RegisterHandler registerHandler) : ControllerBase
    {

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterUserDto dto, CancellationToken cancellationToken)
        {
            RegisterCommand request = new(dto);
            OpreationResult result = await registerHandler.Handle(request, cancellationToken);

            return this.ToActionResult(result);
        }
    }
}
