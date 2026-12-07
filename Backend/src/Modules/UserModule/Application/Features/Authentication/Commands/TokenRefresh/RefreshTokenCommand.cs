using System;
using UserModule.Application.DTOs.Authentication;

namespace UserModule.Application.Features.Authentication.Commands.TokenRefresh;

public record RefreshTokenCommand(RefreshTokenDto refreshTokenDto);