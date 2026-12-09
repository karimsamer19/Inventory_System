using System;
using UserModule.Application.DTOs.UserDTOs.Commands;

namespace UserModule.Application.Features.Users.Commands.ChangeUserStatus;

public record ChangeUserStatusCommand(ChangeUserStatusDto Dto);
