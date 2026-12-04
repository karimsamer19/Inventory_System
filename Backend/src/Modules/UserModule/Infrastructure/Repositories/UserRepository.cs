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
        return await _context.Users.AsNoTracking().ToListAsync(cancellationToken);
    }
    public async Task<User?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        return await _context.Users.AsNoTracking().FirstOrDefaultAsync(user => user.Id == id, cancellationToken);
    }
    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        string? normalizedEmail = _normalizer.NormalizeEmail(email);
        return await _context.Users.AsNoTracking().FirstOrDefaultAsync(user => user.NormalizedEmail == normalizedEmail, cancellationToken);
    }

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        string? normalizedEmail = _normalizer.NormalizeEmail(email);
        return await _context.Users.AnyAsync(user => user.NormalizedEmail == normalizedEmail, cancellationToken);
    }
}
