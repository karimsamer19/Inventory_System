using UserModule.Application.Interfaces.Persistence.Repositories;

namespace UserModule.Application.Features.Roles.Queries.ExistsRoleByTitle;

public class ExistsRoleByTitleHandler(IRoleRepository Repository)
{
    public async Task<bool> Handle(ExistsRoleByTitleQuery query)
    {
        return await Repository.ExistsByTitleAsync(query.Title);
    }
}
