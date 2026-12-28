using Ardalis.Result;
using Mediator;
using UserModule.Application.DTOs.RoleDTOs.Queries;
using UserModule.Application.Common.Mapping;
using UserModule.Application.Interfaces.Persistence.Repositories;

namespace UserModule.Application.Features.Roles.Queries.GetAllRoles;

public class GetAllRolesHandler(IRoleRepository repository)
    : IRequestHandler<GetAllRolesQuery, Result<IReadOnlyList<GetRoleDto>>>
{
    public async ValueTask<Result<IReadOnlyList<GetRoleDto>>> Handle(
        GetAllRolesQuery query,
        CancellationToken cancellationToken)
    {
        var roles = await repository.GetAllAsync(cancellationToken);
        return Result.Success(RoleMapper.ToRoleDtoList(roles));
    }
}
