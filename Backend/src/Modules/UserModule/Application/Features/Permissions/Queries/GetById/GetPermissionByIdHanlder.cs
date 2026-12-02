using System;
using UserModule.Application.DTOs.PermissionDTOs.Queries;
using UserModule.Application.Features.Common.Mapping;
using UserModule.Application.Interfaces.Persistence.Repositories;

namespace UserModule.Application.Features.Permissions.Queries.GetById;

public class GetPermissionByIdHandler(IPermissionRepository Repository)
{
    public async Task<GetPermissionDetailsDto?> Handle(GetPermissionByIdQuery query)
    {
        var permission = await Repository.GetAsync(query.Id);
        return permission != null ? PermissionMapper.ToPermissionDetailsDto(permission) : null;
    }

}
