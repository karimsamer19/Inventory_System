using System;
using UserModule.Domain.Enums;

namespace UserModule.Application.DTOs.UserDTOs.Commands;

public record ChangeUserStatusDto(UserStatus Status);