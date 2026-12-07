using UserModule.Application.Common.Results.Helpers;
using UserModule.Domain.Entities;
using UserModule.Domain.Enums;

namespace UserModule.Application.Interfaces.Persistence.Repositories;

public interface IRoleCommandRepository
{
    void Add(Role role);
    void Remove(Role role);
}
