namespace UserModule.Application.DTOs.RoleDTOs.Commands;

public record class UpdateRoleDto(Guid Id, string Title, string Description);
