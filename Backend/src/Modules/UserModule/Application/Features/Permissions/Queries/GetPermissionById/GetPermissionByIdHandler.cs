using System;
using UserModule.Application.DTOs.PermissionDTOs.Queries;
using UserModule.Application.Features.Common.Mapping;
using UserModule.Application.Interfaces.Persistence.Repositories;

namespace UserModule.Application.Features.Permissions.Queries.GetPermissionById;

public class GetPermissionByIdHandler(IPermissionRepository Repository)
{
    public async Task<GetPermissionDetailsDto?> Handle(GetPermissionByIdQuery query, CancellationToken cancellationToken = default)
    {
        var permission = await Repository.GetAsync(query.Id, cancellationToken);
        return permission != null ? PermissionMapper.ToPermissionDetailsDto(permission) : null;
    }

}
