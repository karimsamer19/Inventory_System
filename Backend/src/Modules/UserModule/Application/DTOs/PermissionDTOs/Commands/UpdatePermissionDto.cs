namespace UserModule.Application.DTOs.PermissionDTOs.Commands;

public record class UpdatePermissionDto(
    Guid Id,
    string Title,
    string Description
);
