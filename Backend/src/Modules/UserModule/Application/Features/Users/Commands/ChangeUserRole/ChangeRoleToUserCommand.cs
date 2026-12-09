using System;
using UserModule.Application.DTOs.UserDTOs.Commands;

namespace UserModule.Application.Features.Users.Commands.ChangeUserRole;

public record ChangeUserRoleCommand(ChangeUserRoleDto Dto);
