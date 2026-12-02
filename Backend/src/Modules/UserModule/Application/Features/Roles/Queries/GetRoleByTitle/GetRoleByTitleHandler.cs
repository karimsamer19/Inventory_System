using UserModule.Application.DTOs.RoleDTOs.Queries;
using UserModule.Application.Features.Common.Mapping;
using UserModule.Application.Interfaces.Persistence.Repositories;

namespace UserModule.Application.Features.Roles.Queries.GetRoleByTitle;

public class GetRoleByTitleHandler(IRoleRepository Repository)
{
    public async Task<GetRoleDto?> Handle(GetRoleByTitleQuery query)
    {
        var role = await Repository.GetByTitleAsync(query.Title);
        if (role == null)
            return null;
        return RoleMapper.ToRoleDto(role);
    }
}
