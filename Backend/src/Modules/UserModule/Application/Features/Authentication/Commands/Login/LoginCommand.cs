using Ardalis.Result;
using Mediator;
using UserModule.Application.DTOs.Authentication.Commands.Login;

namespace UserModule.Application.Features.Authentication.Commands.Login;

public record LoginCommand(LoginUserDto Dto) : IRequest<Result<LoginResponseDto>>;
