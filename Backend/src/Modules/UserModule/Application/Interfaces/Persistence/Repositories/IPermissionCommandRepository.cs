using UserModule.Application.Common.Results.Helpers;
using UserModule.Domain.Entities;

namespace UserModule.Application.Interfaces.Persistence.Repositories;

public interface IPermissionCommandRepository
{
    void Add(Permission permission);
    void Remove(Permission permission);
}
