using UserModule.Application.DTOs.PermissionDTOs.Queries;
using UserModule.Application.Features.Common.Mapping;
using UserModule.Application.Features.Roles.Queries.GetRoleByTitle;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Permissions.Queries.GetByTitle;

public class GetByTitleHandler(IPermissionRepository repository)
{
    public async Task<GetPermissionDetailsDto?> Handle(GetTitleQuery query)
    {
        Permission? permission = await repository.GetByTitleAsync(query.Title);

        if (permission == null)
            return null;

        return PermissionMapper.ToPermissionDetailsDto(permission);
    }
}
