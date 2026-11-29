using UserModule.Domain.Entities;
using UserModule.Domain.Enums;

namespace UserModule.Application.Interfaces.Persistence;

public interface IRoleRepository
{
    Task<Role?> GetAsync(int id);
    Task<ICollection<Role>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<bool> CreateAsync(Role role);
    Task<bool> UpdateAsync(Guid roleId, Role role);
    Task<bool> DeleteAsync(Guid roleId);
    Task<bool> UpdateStatus(Guid roleId, RoleStatus status);
}
