namespace UserModule.Application.DTOs.UserDTOs.Commands;

public record ChangeUserRoleDto(string UserId, Guid RoleId);

