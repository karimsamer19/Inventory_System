using Ardalis.Result;
using Mediator;
using UserModule.Application.DTOs.RoleDTOs.Queries;
using UserModule.Application.Common.Mapping;
using UserModule.Application.Interfaces.Persistence.Repositories;

namespace UserModule.Application.Features.Roles.Queries.GetRoleByTitle;

public class GetRoleByTitleHandler(IRoleRepository repository)
    : IRequestHandler<GetRoleByTitleQuery, Result<GetRoleDto>>
{
    public async ValueTask<Result<GetRoleDto>> Handle(
        GetRoleByTitleQuery query,
        CancellationToken cancellationToken)
    {
        var role = await repository.GetByTitleAsync(query.Title);
        if (role == null)
            return Result.NotFound("Role not found.");

        return Result.Success(RoleMapper.ToRoleDto(role));
    }
}
