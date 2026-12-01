using UserModule.Application.Interfaces.Persistence.Repositories;

namespace UserModule.Application.Features.Roles.Queries.ExistsByTitle;

public class ExistsByTitleHandler(IRoleRepository Repository)
{
    public async Task<bool> Handle(ExistsByTitleQuery query)
    {
        return await Repository.ExistsByTitleAsync(query.Title);
    }
}
