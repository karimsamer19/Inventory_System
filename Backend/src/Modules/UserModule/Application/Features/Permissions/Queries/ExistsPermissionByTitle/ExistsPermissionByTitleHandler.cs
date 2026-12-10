using UserModule.Application.Interfaces.Persistence.Repositories;

namespace UserModule.Application.Features.Permissions.Queries.ExistsPermissionByTitle;

public class ExistsPermissionByTitleHandler(IPermissionRepository repository)
{
    public async Task<bool> Handle(ExistsPermissionByTitleQuery query)
    {
        var permission = await repository.GetByTitleAsync(query.Title);
        return permission == null;
    }
}
