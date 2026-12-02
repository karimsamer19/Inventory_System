using UserModule.Application.DTOs.RoleDTOs.Queries;
namespace UserModule.Application.DTOs.PermissionDTOs.Queries;

public record GetPermissionDetailsDto(
    Guid Id,
    string Title,
    string Description,
    bool IsAssigned,
    DateTime CreatedAt,
    ICollection<GetRoleDto> Roles
);
