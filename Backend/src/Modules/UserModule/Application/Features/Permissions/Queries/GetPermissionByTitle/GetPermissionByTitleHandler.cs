using UserModule.Application.DTOs.PermissionDTOs.Queries;
using UserModule.Application.Features.Common.Mapping;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Domain.Entities;

namespace UserModule.Application.Features.Permissions.Queries.GetPermissionByTitle;

public class GetPermissionByTitleHandler(IPermissionRepository repository)
{
    public async Task<GetPermissionDetailsDto?> Handle(GetPermissionByTitleQuery query, CancellationToken cancellationToken = default)
    {
        Permission? permission = await repository.GetByTitleAsync(query.Title, cancellationToken);

        if (permission == null)
            return null;

        return PermissionMapper.ToPermissionDetailsDto(permission);
    }
}
