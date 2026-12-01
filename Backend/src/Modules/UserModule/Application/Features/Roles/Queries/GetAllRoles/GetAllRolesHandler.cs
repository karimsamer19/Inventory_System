using UserModule.Application.DTOs.RoleDTOs.Queries;
using UserModule.Application.Features.Roles.Mapping;
using UserModule.Application.Interfaces.Persistence.Repositories;

namespace UserModule.Application.Features.Roles.Queries.GetAllRoles;

public class GetAllRolesHandler(IRoleRepository Repository)
{
    public async Task<IEnumerable<GetRoleDto>> Handle(CancellationToken cancellationToken = default)
    {
        var roles = await Repository.GetAllAsync(cancellationToken);

        return RoleMapper.ToRoleDtoList(roles);
    }
}
