using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.Interfaces.Identity;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Domain.Entities;

namespace UserModuleTests.UnitTests.Features.Users;

internal sealed class FakeUserRepository : IUserRepository
{
    public User? UserById { get; set; }
    public User? UserByEmail { get; set; }
    public IReadOnlyList<User> Users { get; set; } = [];
    public bool EmailExists { get; set; }
    public string? RequestedId { get; private set; }
    public string? RequestedEmail { get; private set; }
    public CancellationToken LastCancellationToken { get; private set; }

    public Task<User?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        RequestedId = id;
        LastCancellationToken = cancellationToken;
        return Task.FromResult(UserById);
    }

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        RequestedEmail = email;
        LastCancellationToken = cancellationToken;
        return Task.FromResult(UserByEmail);
    }

    public Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        LastCancellationToken = cancellationToken;
        return Task.FromResult(Users);
    }

    public Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        RequestedEmail = email;
        LastCancellationToken = cancellationToken;
        return Task.FromResult(EmailExists);
    }

    public Task<User?> FindByNameAsync(string username, CancellationToken cancellationToken = default)
        => Task.FromResult<User?>(null);

    public Task<User?> FindByIdentifierAsync(string identifier, CancellationToken cancellationToken = default)
        => Task.FromResult<User?>(null);
}

internal sealed class FakeIdentityService : IIdentityService
{
    public OpreationResult CreateResult { get; set; } = OpreationResult.Success();
    public OpreationResult UpdateResult { get; set; } = OpreationResult.Success();
    public OpreationResult DeleteResult { get; set; } = OpreationResult.Success();
    public User? CreatedUser { get; private set; }
    public User? UpdatedUser { get; private set; }
    public User? DeletedUser { get; private set; }
    public string? Password { get; private set; }
    public int UpdateCallCount { get; private set; }
    public int DeleteCallCount { get; private set; }
    public CancellationToken LastCancellationToken { get; private set; }

    public Task<OpreationResult> CreateAsync(
        User user,
        string password,
        CancellationToken cancellationToken = default)
    {
        CreatedUser = user;
        Password = password;
        LastCancellationToken = cancellationToken;
        return Task.FromResult(CreateResult);
    }

    public Task<OpreationResult> UpdateAsync(User user, CancellationToken cancellationToken = default)
    {
        UpdatedUser = user;
        UpdateCallCount++;
        LastCancellationToken = cancellationToken;
        return Task.FromResult(UpdateResult);
    }

    public Task<OpreationResult> DeleteAsync(User user, CancellationToken cancellationToken = default)
    {
        DeletedUser = user;
        DeleteCallCount++;
        LastCancellationToken = cancellationToken;
        return Task.FromResult(DeleteResult);
    }

    public Task<bool> CheckPasswordAsync(User user, string password)
        => Task.FromResult(false);
}

internal static class UserFeatureTestData
{
    public static User CreateUser(string email = "user@example.com", Role? role = null)
    {
        role ??= new Role("Test Role", "Test role description");
        var user = new User(
            role.Id,
            "Test",
            "User",
            email,
            "test_user",
            null,
            null);

        typeof(User).GetProperty(nameof(User.Role))!.SetValue(user, role);
        return user;
    }
}
