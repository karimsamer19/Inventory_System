using UserModule.Application.DTOs.RoleDTOs.Commands;
using UserModule.Application.DTOs.RoleDTOs.Queries;
using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Common.Mapping;

public static class RoleMapper
{
    public static Role ToRole(CreateRoleDto dto)
    {
        return new(dto.Title, dto.Description, dto.IsDefault);
    }
    public static Role ToRole(UpdateRoleDto dto)
    {
        return new(dto.Title, dto.Description);
    }
    public static GetRoleDto ToRoleDto(Role role)
    {
        return new GetRoleDto(
            role.Id,
            role.Title,
            role.Description,
            role.StatusString(),
            role.IsDefault
        );
    }
    public static GetDetailsRoleDto ToRoleDetailsDto(Role role)
    {
        return new GetDetailsRoleDto(
            role.Id,
            role.Title,
            role.Description,
            role.StatusString(),
            role.IsDefault,
            role.RolePermissions.Select(rp => rp.Permission.Title).ToList()
        );
    }
    public static IReadOnlyList<GetRoleDto> ToRoleDtoList(IEnumerable<Role> roles)
    {
        return roles.Select(ToRoleDto).ToList();
    }
    public static IReadOnlyList<GetDetailsRoleDto> ToRoleDetailsDtoList(IEnumerable<Role> roles)
    {
        return roles.Select(ToRoleDetailsDto).ToList();
    }
}
