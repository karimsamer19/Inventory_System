using System;
using UserModule.Application.DTOs.PermissionDTOs.Commands;
using UserModule.Application.DTOs.PermissionDTOs.Queries;
using UserModule.Application.DTOs.RoleDTOs.Queries;
using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Common.Mapping;

public static class PermissionMapper
{
    public static Permission ToPermission(CreatePermissionDto createPermissionDto)
    {
        return new Permission(
            createPermissionDto.Title,
            createPermissionDto.Description
        );
    }
    public static Permission ToPermission(UpdatePermissionDto updatePermissionDto)
    {
        return new Permission(
            updatePermissionDto.Title,
            updatePermissionDto.Description
        );
    }

    public static GetPermissionDetailsDto ToPermissionDetailsDto(Permission permission)
    {
        return new GetPermissionDetailsDto(
            permission.Id,
            permission.Title,
            permission.Description,
            permission.IsAssigned(),
            permission.CreatedAt,
            permission.RolesPermission.Select(rp => new GetRoleDto(
                rp.Role.Id,
                rp.Role.Title,
                rp.Role.Description,
                rp.Role.StatusString(),
                rp.Role.IsDefault
            )).ToList()
        );
    }
    public static GetPermissionDto ToPermissionDto(Permission permission)
    {
        return new GetPermissionDto(
            permission.Id,
            permission.Title,
            permission.Description
        );
    }

}
