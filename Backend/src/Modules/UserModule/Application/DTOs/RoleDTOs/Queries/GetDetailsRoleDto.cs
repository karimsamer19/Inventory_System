namespace UserModule.Application.DTOs.RoleDTOs.Queries;

public record class GetDetailsRoleDto : GetRoleDto
{
    public IReadOnlyList<string> Permissions { get; init; }

    public GetDetailsRoleDto(
        Guid id, string name, string description, string status, bool isDefault, IReadOnlyList<string> permissions
    ) : base(id, name, description, status, isDefault)
    {
        Permissions = permissions;
    }
}