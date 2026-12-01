using UserModule.Application.Interfaces.Persistence.Repositories;

namespace UserModule.Application.Features.Users.Queries.CheckUserEmailExists;

public class CheckUserEmailExistsHandler(IUserRepository Repository)
{

    public async Task<bool> Handle(
        CheckUserEmailExistsQuery query, CancellationToken cancellationToken)
    {
        return await Repository.ExistsByEmailAsync(query.Email, cancellationToken);
    }
}
