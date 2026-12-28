using Ardalis.Result;
using Mediator;
using UserModule.Application.DTOs.Authentication.Commands.Register;

namespace UserModule.Application.Features.Authentication.Commands.Register;

public record RegisterCommand(RegisterUserDto Dto) : IRequest<Result>;
