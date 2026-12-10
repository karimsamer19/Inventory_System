using UserModule.Application.DTOs.RoleDTOs.Queries;
using UserModule.Application.Features.Common.Mapping;
using UserModule.Application.Interfaces.Persistence.Repositories;

namespace UserModule.Application.Features.Roles.Queries.GetRoleById;

public class GetRoleByIdHandler(IRoleRepository Repository)
{
    public async Task<GetDetailsRoleDto?> Handle(GetRoleByIdQuery query, CancellationToken cancellationToken = default)
    {
        var role = await Repository.GetAsync(query.Id, cancellationToken);
        if (role == null)
            return null;
        return RoleMapper.ToRoleDetailsDto(role);
    }
}
