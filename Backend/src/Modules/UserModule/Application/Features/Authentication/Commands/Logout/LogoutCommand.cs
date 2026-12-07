using System;
using UserModule.Application.DTOs.Authentication;

namespace UserModule.Application.Features.Authentication.Commands.Logout;

public record LogoutCommand(LogoutDto Dto);
