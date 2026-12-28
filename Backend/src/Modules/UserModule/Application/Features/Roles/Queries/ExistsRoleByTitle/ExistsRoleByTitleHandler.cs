using Ardalis.Result;
using Mediator;
using UserModule.Application.Interfaces.Persistence.Repositories;

namespace UserModule.Application.Features.Roles.Queries.ExistsRoleByTitle;

public class ExistsRoleByTitleHandler(IRoleRepository repository)
    : IRequestHandler<ExistsRoleByTitleQuery, Result<bool>>
{
    public async ValueTask<Result<bool>> Handle(ExistsRoleByTitleQuery query, CancellationToken cancellationToken)
    {
        var exists = await repository.ExistsByTitleAsync(query.Title);
        return Result.Success(exists);
    }
}
