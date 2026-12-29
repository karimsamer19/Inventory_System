using Ardalis.Result;
using Mediator;
using UserModule.Application.Interfaces.Persistence.Repositories;

namespace UserModule.Application.Features.Users.Queries.CheckUserEmailExists;

public class CheckUserEmailExistsHandler(IUserRepository Repository)
    : IRequestHandler<CheckUserEmailExistsQuery, Result<bool>>
{
    public async ValueTask<Result<bool>> Handle(
        CheckUserEmailExistsQuery query, CancellationToken cancellationToken)
    {
        var exists = await Repository.ExistsByEmailAsync(query.Email, cancellationToken);
        return Result.Success(exists);
    }
}
