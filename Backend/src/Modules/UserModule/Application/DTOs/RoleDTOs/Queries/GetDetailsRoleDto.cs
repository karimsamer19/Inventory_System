namespace UserModule.Application.DTOs.RoleDTOs.Queries;

public record class GetDetailsRoleDto(
    Guid Id, string Name, string Description,
    string Status, IReadOnlyList<string> Permissions) : GetRoleDto(Id, Name, Description, Status);