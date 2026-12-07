using System;

namespace UserModule.Application.DTOs.Authentication.Commands.Logout;

public record LogoutDto(string RefreshToken);