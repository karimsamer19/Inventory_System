using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Domain.Entities;
using UserModule.Infrastructure.Persistence;

namespace UserModule.Infrastructure.Repositories;

public class PermissionCommandRepository(UserDbContext context) : IPermissionCommandRepository
{

    public void Add(Permission permission)
    {
        ArgumentNullException.ThrowIfNull(permission);
        context.Permissions.Add(permission);
    }

    public void Remove(Permission permission)
    {
        ArgumentNullException.ThrowIfNull(permission);
        context.Permissions.Remove(permission);
    }
}
