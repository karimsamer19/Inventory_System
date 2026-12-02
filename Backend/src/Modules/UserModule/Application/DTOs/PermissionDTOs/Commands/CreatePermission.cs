using System;

namespace UserModule.Application.DTOs.PermissionDTOs.Commands;

public record CreatePermissionDto(
    string Title,
    string Description
);