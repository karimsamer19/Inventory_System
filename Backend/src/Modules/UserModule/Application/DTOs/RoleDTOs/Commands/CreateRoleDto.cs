namespace UserModule.Application.DTOs.RoleDTOs.Commands;

public record CreateRoleDto(
    string Title,
    string Description,
    bool IsDefault = false
);
