namespace UserModule.Application.DTOs.PermissionDTOs.Queries;

public record GetPermissionDto(
    Guid Id,
    string Title,
    string Description
);
