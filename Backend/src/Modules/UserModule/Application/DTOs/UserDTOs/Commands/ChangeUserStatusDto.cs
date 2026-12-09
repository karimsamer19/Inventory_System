using System;
using UserModule.Domain.Enums;

namespace UserModule.Application.DTOs.UserDTOs.Commands;

public record ChangeUserStatusDto(string UserId, UserStatus Status);