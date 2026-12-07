using System;
using UserModule.Application.DTOs.Authentication;

namespace UserModule.Application.Features.Authentication.Commands.Login;

public record LoginCommand(LoginUserDto Dto, CancellationToken CancellationToken = default);
