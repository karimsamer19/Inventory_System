using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.DTOs.Authentication.Tokens;
using UserModule.Application.Interfaces.Configuration;
using UserModule.Application.Interfaces.Identity;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.Security;
using UserModule.Application.Interfaces.Persistence.UnitOfWork;

using UserModule.Domain.Entities;

namespace UserModuleTests.UnitTests.Features.Authentication;

internal sealed class FakeAuthenticationIdentityService : IIdentityService
{
    public bool PasswordIsValid { get; set; }
    public OpreationResult CreateResult { get; set; } = OpreationResult.Success();
    public User? CreatedUser { get; private set; }
    public User? CheckedUser { get; private set; }
    public string? CreatedPassword { get; private set; }
    public int CreateCallCount { get; private set; }

    public Task<OpreationResult> CreateAsync(
        User user,
        string password,
        CancellationToken cancellationToken = default)
    {
        CreatedUser = user;
        CreatedPassword = password;
        CreateCallCount++;
        return Task.FromResult(CreateResult);
    }

    public Task<OpreationResult> UpdateAsync(User user, CancellationToken cancellationToken = default)
        => Task.FromResult(OpreationResult.Success());

    public Task<OpreationResult> DeleteAsync(User user, CancellationToken cancellationToken = default)
        => Task.FromResult(OpreationResult.Success());

    public Task<bool> CheckPasswordAsync(User user, string password)
    {
        CheckedUser = user;
        return Task.FromResult(PasswordIsValid);
    }
}

internal sealed class FakeAuthenticationUserRepository : IUserRepository
{
    public User? UserById { get; set; }
    public User? UserByIdentifier { get; set; }
    public string? RequestedId { get; private set; }
    public string? RequestedIdentifier { get; private set; }
    public int GetByIdCallCount { get; private set; }
    public int FindByIdentifierCallCount { get; private set; }
    public CancellationToken LastCancellationToken { get; private set; }

    public Task<User?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        RequestedId = id;
        GetByIdCallCount++;
        LastCancellationToken = cancellationToken;
        return Task.FromResult(UserById);
    }

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        => Task.FromResult<User?>(null);

    public Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<User>>([]);

    public Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default)
        => Task.FromResult(false);

    public Task<User?> FindByNameAsync(string username, CancellationToken cancellationToken = default)
        => Task.FromResult<User?>(null);

    public Task<User?> FindByIdentifierAsync(string identifier, CancellationToken cancellationToken = default)
    {
        RequestedIdentifier = identifier;
        FindByIdentifierCallCount++;
        return Task.FromResult(UserByIdentifier);
    }
}

internal sealed class FakeAuthenticationRoleRepository : IRoleRepository
{
    public Role? DefaultRole { get; set; }
    public int FindDefaultRoleCallCount { get; private set; }
    public CancellationToken LastCancellationToken { get; private set; }

    public Task<Role?> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        LastCancellationToken = cancellationToken;
        return Task.FromResult<Role?>(null);
    }

    public Task<Role?> GetByTitleAsync(string title) => Task.FromResult<Role?>(null);

    public Task<ICollection<Role>> GetAllAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<ICollection<Role>>(new List<Role>());

    public Task<bool> ExistsByTitleAsync(string title) => Task.FromResult(false);

    public Task<Role?> FindDefaultRole(CancellationToken cancellationToken = default)
    {
        FindDefaultRoleCallCount++;
        LastCancellationToken = cancellationToken;
        return Task.FromResult(DefaultRole);
    }
}

internal sealed class FakeAuthenticationRefreshTokenRepository : IRefreshTokenRepository
{
    public RefreshToken? Token { get; set; }
    public RefreshToken? AddedToken { get; private set; }
    public RefreshToken? UpdatedToken { get; private set; }
    public string? RequestedHash { get; private set; }
    public int FindCallCount { get; private set; }
    public CancellationToken LastCancellationToken { get; private set; }

    public Task<RefreshToken?> FindByHashAsync(
        string tokenHash,
        CancellationToken cancellationToken = default)
    {
        RequestedHash = tokenHash;
        FindCallCount++;
        LastCancellationToken = cancellationToken;
        return Task.FromResult(Token);
    }

    public Task AddAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default)
    {
        AddedToken = refreshToken;
        LastCancellationToken = cancellationToken;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(RefreshToken token, CancellationToken cancellationToken = default)
    {
        UpdatedToken = token;
        LastCancellationToken = cancellationToken;
        return Task.CompletedTask;
    }
}

internal sealed class FakeAuthenticationTokenService : ITokenService
{
    public const string AccessToken = "generated-access-token";
    public const string RefreshToken = "generated-refresh-token";
    public AccessTokenUserDto? AccessTokenUser { get; private set; }

    public string GenerateAccessToken(AccessTokenUserDto userData)
    {
        AccessTokenUser = userData;
        return AccessToken;
    }

    public string GenerateRefreshToken() => RefreshToken;

    public string HashRefreshToken(string refreshToken) => $"hash:{refreshToken}";
}

internal sealed class FakeAuthenticationTokenSettings : ITokenSettings
{
    public int AccessTokenExpirationMinutes => 15;
    public int RefreshTokenExpirationDays => 7;
}

internal sealed class FakeAuthenticationCommitChanges : ICommitChanges
{
    public int CallCount { get; private set; }
    public CancellationToken LastCancellationToken { get; private set; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        CallCount++;
        LastCancellationToken = cancellationToken;
        return Task.FromResult(1);
    }
}

internal sealed class FakeAuthenticationCurrentUserService : ICurrentUserService
{
    public string? UserId { get; set; }
    public bool IsAuthenticated => !string.IsNullOrWhiteSpace(UserId);
}

internal static class AuthenticationTestData
{
    public const string UserId = "test-user-id";

    public static User CreateUser(bool active = false, Role? role = null)
    {
        role ??= new Role("Test Role", "Test role description");
        var user = new User(
            role.Id,
            "Test",
            "User",
            "test.user@example.com",
            "test_user",
            null,
            null);

        if (active)
            user.Activate();

        typeof(User).GetProperty(nameof(User.Role))!.SetValue(user, role);
        return user;
    }

    public static RefreshToken CreateRefreshToken(string userId, string rawToken = "current-refresh-token")
        => new($"hash:{rawToken}", userId, DateTime.UtcNow.AddDays(1));

    public static RefreshToken CreateExpiredRefreshToken(string userId)
    {
        var token = CreateRefreshToken(userId);
        typeof(RefreshToken).GetProperty(nameof(RefreshToken.ExpiresAt))!
            .SetValue(token, DateTime.UtcNow.AddMinutes(-1));
        return token;
    }
}
