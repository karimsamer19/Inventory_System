using UserModule.Application.Interfaces.Persistence.Repositories;

namespace UserModule.Application.Features.Permissions.Queries.ExistsByTitle;

public class ExistsByTitleHandler(IPermissionRepository repository)
{
    public async Task<bool> Handle(ExistsPermissionByTitleQuery query)
    {
        var permission = await repository.GetByTitleAsync(query.Title);
        return permission == null;
    }

}
