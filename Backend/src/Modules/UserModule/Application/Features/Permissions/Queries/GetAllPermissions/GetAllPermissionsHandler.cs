using UserModule.Application.DTOs.PermissionDTOs.Queries;
using UserModule.Application.Features.Common.Mapping;
using UserModule.Application.Interfaces.Persistence.Repositories;

namespace UserModule.Application.Features.Permissions.Queries.GetAllPermissions;

public class GetAllPermissionsHandler(IPermissionRepository Repository)
{
    public async Task<List<GetPermissionDto>> Handle(
        GetAllPermissionsQuery query,
        CancellationToken cancellationToken = default)
    {
        // Implement the logic to retrieve all permissions from the repository
        // For example:
        var permissions = await Repository.GetAllAsync();
        return permissions.Select(PermissionMapper.ToPermissionDto).ToList();
    }
}
