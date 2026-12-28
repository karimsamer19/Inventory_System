using Ardalis.Result;
using Mediator;
using UserModule.Application.DTOs.RoleDTOs.Queries;
using UserModule.Application.Common.Mapping;
using UserModule.Application.Interfaces.Persistence.Repositories;

namespace UserModule.Application.Features.Roles.Queries.GetRoleById;

public class GetRoleByIdHandler(IRoleRepository repository)
    : IRequestHandler<GetRoleByIdQuery, Result<GetDetailsRoleDto>>
{
    public async ValueTask<Result<GetDetailsRoleDto>> Handle(
        GetRoleByIdQuery query,
        CancellationToken cancellationToken)
    {
        var role = await repository.GetAsync(query.Id, cancellationToken);
        if (role == null)
            return Result.NotFound("Role not found.");

        return Result.Success(RoleMapper.ToRoleDetailsDto(role));
    }
}
