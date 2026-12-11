using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Tests.Modules.UserModule.IntegrationTests.Data;
using Tests.Modules.UserModule.IntegrationTests.Fixtures;
using UserModule.Application.Interfaces.Identity;
using UserModule.Application.Interfaces.Persistence.Repositories;
using UserModule.Application.Interfaces.UnitOfWork;
using UserModule.Domain.Entities;
using UserModule.Infrastructure.Identity;
using UserModule.Infrastructure.Persistence;
using UserModule.Infrastructure.Repositories;
using UserModule.Infrastructure.UnitOfWork;

namespace Tests.Modules.UserModule.IntegrationTests.Application.Features.Users;

public abstract class UserHandlerTestBase
{
    protected const string ValidPassword = "P@ssw0rd123";

    protected UserDbContext Context { get; private set; } = null!;
    private IDbContextTransaction _transaction = null!;

    [TestInitialize]
    public async Task TestInitialize()
    {
        Context = new UserDbContext(AssemblyFixture.Options);
        _transaction = await Context.Database.BeginTransactionAsync();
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

    protected ICommitChanges CreateCommitChanges()
        => new CommitChanges(Context);

    protected IIdentityService CreateIdentityService()
        => new IdentityService(CreateUserManager(Context));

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

    protected async Task<Role> SeedRoleAsync(bool isActive = true, string? title = null)
    {
        var role = new Role(
            title ?? $"Role_{Guid.NewGuid():N}"[..20],
            "Integration test role");

        if (isActive)
            role.Activate();

        await Context.roles.AddAsync(role);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        return role;
    }

    protected async Task<User> SeedUserAsync(
        bool isActive = false,
        string? email = null,
        string? userName = null,
        Guid? roleId = null,
        DateOnly? birthday = null,
        Address? address = null)
    {
        var effectiveRoleId = roleId ?? (await SeedRoleAsync()).Id;
        var user = UserTestData.CreateUser(
            effectiveRoleId,
            birthday ?? UserTestData.ValidBirthday,
            address,
            email,
            userName);

        if (isActive)
            user.Activate();

        user.NormalizedEmail = user.Email!.ToUpperInvariant();
        user.NormalizedUserName = user.UserName!.ToUpperInvariant();

        await Context.Users.AddAsync(user);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        return user;
    }
}
