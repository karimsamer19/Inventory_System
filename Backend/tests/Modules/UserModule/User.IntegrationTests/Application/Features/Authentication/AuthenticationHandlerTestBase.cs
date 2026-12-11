using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Tests.Modules.UserModule.IntegrationTests.Data;
using Tests.Modules.UserModule.IntegrationTests.Fixtures;
using UserModule.Application.Interfaces.Configuration;
using UserModule.Application.Interfaces.Identity;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.Security;
using UserModule.Application.Interfaces.UnitOfWork;
using UserModule.Domain.Entities;
using UserModule.Infrastructure.Configuration;
using UserModule.Infrastructure.Identity;
using UserModule.Infrastructure.Persistence;
using UserModule.Infrastructure.Repositories;
using UserModule.Infrastructure.Security;
using UserModule.Infrastructure.UnitOfWork;

namespace Tests.Modules.UserModule.IntegrationTests.Application.Features.Authentication;

public abstract class AuthenticationHandlerTestBase
{
    protected const string ValidPassword = "P@ssw0rd123";

    protected UserDbContext Context { get; private set; } = null!;
    private IDbContextTransaction _transaction = null!;
    protected TestCurrentUserService CurrentUser { get; private set; } = null!;

    [TestInitialize]
    public async Task TestInitialize()
    {
        Context = new UserDbContext(AssemblyFixture.Options);
        _transaction = await Context.Database.BeginTransactionAsync();
        CurrentUser = new TestCurrentUserService();
    }

    [TestCleanup]
    public async Task TestCleanup()
    {
        await _transaction.RollbackAsync();
        await _transaction.DisposeAsync();
        await Context.DisposeAsync();
    }

    protected IUserRepository CreateUserRepository()
        => new UserRepository(Context, new UpperInvariantLookupNormalizer());

    protected IRoleRepository CreateRoleRepository()
        => new RoleRepository(Context);

    protected IRefreshTokenRepository CreateRefreshTokenRepository()
        => new RefreshTokenRepository(Context);

    protected ICommitChanges CreateCommitChanges()
        => new CommitChanges(Context);

    protected IIdentityService CreateIdentityService()
        => new IdentityService(CreateUserManager(Context));

    protected static IOptions<JwtOptions> CreateJwtOptions()
        => Options.Create(new JwtOptions
        {
            SecretKey = "SuperSecretIntegrationTestSigningKey_AtLeast32Bytes!",
            Issuer = "InventorySystem.Tests",
            Audience = "InventorySystem.Tests.Client",
            AccessTokenExpirationMinutes = 15,
            RefreshTokenExpirationDays = 7
        });

    protected static ITokenService CreateTokenService()
        => new TokenService(CreateJwtOptions());

    protected static ITokenSettings CreateTokenSettings()
        => new TokenSettings(CreateJwtOptions());

    protected static UserManager<User> CreateUserManager(UserDbContext context)
    {
        var store = new UserStore<User, IdentityRole, UserDbContext, string>(context);

        return new UserManager<User>(
            store,
            Options.Create(new IdentityOptions
            {
                User = { RequireUniqueEmail = true }
            }),
            new PasswordHasher<User>(),
            [new UserValidator<User>()],
            [new PasswordValidator<User>()],
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            null!,
            NullLogger<UserManager<User>>.Instance);
    }

    protected async Task<Permission> SeedPermissionAsync(string? title = null)
    {
        var permission = new Permission(
            title ?? $"Perm_{Guid.NewGuid():N}"[..20],
            "Integration test permission");

        await Context.Permissions.AddAsync(permission);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        return permission;
    }

    protected async Task<Role> SeedRoleAsync(
        bool isActive = true,
        bool isDefault = false,
        string? title = null,
        params Guid[] permissionIds)
    {
        var role = new Role(
            title ?? $"Role_{Guid.NewGuid():N}"[..20],
            "Integration test role",
            isDefault);

        if (isActive)
            role.Activate();

        foreach (var permissionId in permissionIds)
            role.AddPermission(permissionId);

        await Context.roles.AddAsync(role);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        return role;
    }

    protected async Task<User> SeedUserWithPasswordAsync(
        bool isActive = true,
        string? email = null,
        string? userName = null,
        Guid? roleId = null,
        string password = ValidPassword)
    {
        var effectiveRoleId = roleId ?? (await SeedRoleAsync()).Id;
        var user = UserTestData.CreateUser(
            effectiveRoleId,
            UserTestData.ValidBirthday,
            email: email,
            userName: userName);

        if (isActive)
            user.Activate();

        var result = await CreateIdentityService().CreateAsync(user, password);
        Assert.IsTrue(result.Succeeded, string.Join(", ", result.Errors));

        Context.ChangeTracker.Clear();

        return user;
    }

    protected async Task<(RefreshToken Entity, string RawToken)> SeedRefreshTokenAsync(
        string userId,
        DateTime? expiresAt = null,
        bool revoked = false)
    {
        var tokenService = CreateTokenService();
        var rawToken = tokenService.GenerateRefreshToken();
        var hash = tokenService.HashRefreshToken(rawToken);
        var refreshToken = new RefreshToken(
            hash,
            userId,
            expiresAt ?? DateTime.UtcNow.AddDays(7));

        if (revoked)
            refreshToken.Revoke();

        await Context.RefreshTokens.AddAsync(refreshToken);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        return (refreshToken, rawToken);
    }

    protected sealed class TestCurrentUserService : ICurrentUserService
    {
        public string? UserId { get; set; }
        public bool IsAuthenticated => !string.IsNullOrWhiteSpace(UserId);
    }
}
