using UserModule.Application.DTOs.RoleDTOs.Queries;
using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Roles.Mapping;

public static class RoleMapper
{
    public static GetRoleDto ToRoleDto(Role role)
    {
        return new GetRoleDto(
            role.Id,
            role.Title,
            role.Description,
            role.IsActive
        );
    }
    public static GetDetailsRoleDto ToRoleDetailsDto(Role role)
    {
        return new GetDetailsRoleDto(
            role.Id,
            role.Title,
            role.Description,
            role.IsActive,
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
