using Ardalis.Result;
using Mediator;
using UserModule.Application.DTOs.Authentication.Commands.TokenRefresh;

namespace UserModule.Application.Features.Authentication.Commands.TokenRefresh;

public record RefreshTokenCommand(RefreshTokenDto refreshTokenDto) : IRequest<Result<RefreshTokenResponseDto>>;
