using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Domain.Entities;
using UserModule.Infrastructure.Persistence;

namespace UserModule.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly UserDbContext _context;
    private readonly ILookupNormalizer _normalizer;

    public UserRepository(UserDbContext context, ILookupNormalizer normalizer)
    {
        _context = context;
        _normalizer = normalizer;
    }
    public async Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Users.ToListAsync(cancellationToken);
    }
    public async Task<User?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .Include(user => user.Role).ThenInclude(role => role.RolePermissions)
            .ThenInclude(rp => rp.Permission).AsSplitQuery()
            .FirstOrDefaultAsync(user => user.Id == id, cancellationToken);
    }
    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        string? normalizedEmail = _normalizer.NormalizeEmail(email);
        return await _context.Users.Include(user => user.Role)
            .ThenInclude(role => role.RolePermissions)
            .FirstOrDefaultAsync(user => user.NormalizedEmail == normalizedEmail, cancellationToken);
    }
    public async Task<User?> FindByNameAsync(string username, CancellationToken cancellationToken = default)
    {
        string? normalizedUsername = _normalizer.NormalizeName(username);

        return await _context.Users.Include(user => user.Role).ThenInclude(role => role.RolePermissions).FirstOrDefaultAsync(
            user => user.NormalizedUserName == normalizedUsername, cancellationToken);
    }

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        string? normalizedEmail = _normalizer.NormalizeEmail(email);
        return await _context.Users.AnyAsync(user => user.NormalizedEmail == normalizedEmail, cancellationToken);
    }
    public async Task<User?> FindByIdentifierAsync(string identifier, CancellationToken cancellationToken = default)
    {
        var query = _context.Users
            .Include(user => user.Role).ThenInclude(role => role.RolePermissions)
            .ThenInclude(rp => rp.Permission).AsSplitQuery();

        if (UserValidations.IsEmailValid(identifier))
        {
            string normalizedEmail = _normalizer.NormalizeEmail(identifier)!;
            return await query.FirstOrDefaultAsync(user => user.NormalizedEmail == normalizedEmail, cancellationToken);
        }

        string normalizedUsername = _normalizer.NormalizeName(identifier)!;
        return await query.FirstOrDefaultAsync(user => user.NormalizedUserName == normalizedUsername, cancellationToken);
    }
}
