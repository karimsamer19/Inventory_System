using Ardalis.Result;
using Mediator;
using UserModule.Application.DTOs.Authentication.Commands.Logout;

namespace UserModule.Application.Features.Authentication.Commands.Logout;

public record LogoutCommand(LogoutDto Dto) : IRequest<Result>;
