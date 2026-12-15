using UserModule.Domain.Entities;
namespace UserModule.Application.Interfaces.Persistence.Repositories;

public interface IRoleCommandRepository
{
    void Add(Role role);
    void Remove(Role role);
}
