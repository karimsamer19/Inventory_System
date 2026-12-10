using UserModule.Application.DTOs.RoleDTOs.Queries;
using UserModule.Application.Features.Common.Mapping;
using UserModule.Application.Interfaces.Persistence.Repositories;

namespace UserModule.Application.Features.Roles.Queries.GetAllRoles;

public class GetAllRolesHandler(IRoleRepository Repository)
{
    public async Task<IEnumerable<GetRoleDto>> Handle(
        GetAllRolesQuery query,
        CancellationToken cancellationToken = default)
    {
        var roles = await Repository.GetAllAsync(cancellationToken);

        return RoleMapper.ToRoleDtoList(roles);
    }
}
