namespace UserModule.Application.DTOs.RoleDTOs.Queries;

public record class GetRoleDto(
    Guid Id, string Title, string Description, string Status, bool isDefault
    );
