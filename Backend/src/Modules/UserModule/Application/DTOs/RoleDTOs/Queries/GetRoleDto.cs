namespace UserModule.Application.DTOs.RoleDTOs.Queries;

public record class GetRoleDto(
    Guid Id, string Name, string Description, bool IsActive);
