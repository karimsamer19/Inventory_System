
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using UserModule.Infrastructure.Identity;
using UserModule.Infrastructure.Persistence;
using UserModule.IntegrationTests.Fixtures;
using static UserModule.IntegrationTests.Data.UserTestData;
using UserEntity = UserModule.Domain.Entities.User;

namespace UserModule.IntegrationTests.Infrastructure.Identity;

[TestClass]
public class IdentityServiceTests
{
    private const string ValidPassword = "P@ssw0rd123";

    // ---------- Per-test state ----------

    private UserDbContext _context = null!;
    private IDbContextTransaction _transaction = null!;
    private IdentityService _service = null!;

    // ---------- Helpers ----------

    private static UserManager<UserEntity> CreateUserManager(UserDbContext context)
    {
        var store = new UserStore<UserEntity, IdentityRole, UserDbContext, string>(context);

        return new UserManager<UserEntity>(
            store,
            Options.Create(new IdentityOptions()),
            new PasswordHasher<UserEntity>(),
            [new UserValidator<UserEntity>()],
            [new PasswordValidator<UserEntity>()],
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            null!,
            NullLogger<UserManager<UserEntity>>.Instance);
    }

    /// Creates a user through the service and detaches it from the tracker.
    private async Task<UserEntity> SeedUserAsync(string email)
    {
        var user = await NewUserAsync(_context, email);
        var result = await _service.CreateAsync(user, ValidPassword);

        Assert.IsTrue(result.Succeeded);

        _context.ChangeTracker.Clear();

        return user;
    }

    // ---------- Life-Cycle ----------

    [TestInitialize]
    public async Task TestInitialize()
    {
        _context = new UserDbContext(AssemblyFixture.Options);
        _transaction = await _context.Database.BeginTransactionAsync();
        _service = new IdentityService(CreateUserManager(_context));
    }

    [TestCleanup]
    public async Task TestCleanup()
    {
        await _transaction.RollbackAsync();
        await _transaction.DisposeAsync();
        await _context.DisposeAsync();
    }

    // ---------- CreateAsync ----------

    [TestMethod]
    public async Task CreateAsync_ShouldSucceed_WhenUserIsValid()
    {
        var user = await NewUserAsync(_context, "new@example.com");

        var result = await _service.CreateAsync(user, ValidPassword);

        Assert.IsTrue(result.Succeeded);
        Assert.IsEmpty(result.Errors);
    }

    [TestMethod]
    public async Task CreateAsync_ShouldPersistUser_WhenUserIsValid()
    {
        var user = await NewUserAsync(_context, "persist@example.com");

        await _service.CreateAsync(user, ValidPassword);
        _context.ChangeTracker.Clear();

        var saved = await _context.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == user.Id);

        Assert.IsNotNull(saved);
        Assert.AreEqual("persist@example.com", saved.Email);
        Assert.AreEqual(ValidFirstName, saved.FirstName);
    }

    [TestMethod]
    public async Task CreateAsync_ShouldNormalizeUserNameAndEmail()
    {
        var user = await NewUserAsync(_context, "Mixed@Example.com");

        await _service.CreateAsync(user, ValidPassword);
        _context.ChangeTracker.Clear();

        var saved = await _context.Users.AsNoTracking()
            .SingleAsync(u => u.Id == user.Id);

        Assert.AreEqual("MIXED@EXAMPLE.COM", saved.NormalizedUserName);
        Assert.AreEqual("MIXED@EXAMPLE.COM", saved.NormalizedEmail);
    }

    [TestMethod]
    public async Task CreateAsync_ShouldFail_WhenUserNameAlreadyExists()
    {
        var existing = await SeedUserAsync("dup@example.com");

        var duplicate = CreateUser(existing.RoleId, ValidBirthday);
        duplicate.UserName = "dup@example.com";
        duplicate.Email = "other@example.com";

        var result = await _service.CreateAsync(duplicate, ValidPassword);

        Assert.IsFalse(result.Succeeded);
        Assert.IsNotEmpty(result.Errors);
    }

    [TestMethod]
    public async Task CreateAsync_ShouldFail_WhenUserNameIsEmpty()
    {
        var user = await NewUserAsync(_context, "x@example.com");
        user.UserName = string.Empty;

        var result = await _service.CreateAsync(user, ValidPassword);

        Assert.IsFalse(result.Succeeded);
        Assert.IsNotEmpty(result.Errors);
    }

    [TestMethod]
    public async Task CreateAsync_ShouldFail_WhenPasswordIsWeak()
    {
        var user = await NewUserAsync(_context, "weak@example.com");

        var result = await _service.CreateAsync(user, "123");

        Assert.IsFalse(result.Succeeded);
        Assert.IsNotEmpty(result.Errors);
    }

    [TestMethod]
    public async Task CreateAsync_ShouldReturnIdentityErrorDetails_WhenCreationFails()
    {
        var user = await NewUserAsync(_context, "weak-details@example.com");

        var result = await _service.CreateAsync(user, "123");

        Assert.IsFalse(result.Succeeded);
        Assert.IsTrue(result.Errors.Any(
            error => error.Contains("Password", StringComparison.OrdinalIgnoreCase)));
    }

    [TestMethod]
    public async Task CreateAsync_ShouldThrowOperationCanceledException_WhenTokenIsCanceled()
    {
        var user = await NewUserAsync(_context, "cancel@example.com");

        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            () => _service.CreateAsync(user, ValidPassword, cts.Token));

        var exists = await _context.Users.AnyAsync(u => u.Id == user.Id);

        Assert.IsFalse(exists);
    }

    // ---------- UpdateAsync ----------

    [TestMethod]
    public async Task UpdateAsync_ShouldSucceed_AndPersistChanges()
    {
        var user = await SeedUserAsync("update@example.com");

        _context.Attach(user);
        user.UpdateFirstName("Ahmed");

        var result = await _service.UpdateAsync(user);

        _context.ChangeTracker.Clear();

        var saved = await _context.Users.AsNoTracking()
            .SingleAsync(u => u.Id == user.Id);

        Assert.IsTrue(result.Succeeded);
        Assert.IsEmpty(result.Errors);
        Assert.AreEqual("Ahmed", saved.FirstName);
    }

    [TestMethod]
    public async Task UpdateAsync_ShouldFail_WhenUserNameBelongsToAnotherUser()
    {
        await SeedUserAsync("first@example.com");

        var second = await SeedUserAsync("second@example.com");

        _context.Attach(second);
        second.UserName = "first@example.com";

        var result = await _service.UpdateAsync(second);

        Assert.IsFalse(result.Succeeded);
        Assert.IsNotEmpty(result.Errors);
    }

    [TestMethod]
    public async Task UpdateAsync_ShouldThrowOperationCanceledException_WhenTokenIsCanceled()
    {
        var user = await SeedUserAsync("update-cancel@example.com");

        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            () => _service.UpdateAsync(user, cts.Token));

        _context.ChangeTracker.Clear();

        var exists = await _context.Users.AnyAsync(u => u.Id == user.Id);

        Assert.IsTrue(exists);
    }

    // ---------- DeleteAsync ----------

    [TestMethod]
    public async Task DeleteAsync_ShouldSucceed_AndRemoveUser()
    {
        var user = await SeedUserAsync("delete@example.com");

        _context.Attach(user);

        var result = await _service.DeleteAsync(user);

        _context.ChangeTracker.Clear();

        var exists = await _context.Users.AnyAsync(u => u.Id == user.Id);

        Assert.IsTrue(result.Succeeded);
        Assert.IsEmpty(result.Errors);
        Assert.IsFalse(exists);
    }

    [TestMethod]
    public async Task DeleteAsync_ShouldFail_WhenUserDoesNotExist()
    {
        var user = await NewUserAsync(_context, "ghost@example.com");

        var result = await _service.DeleteAsync(user);

        Assert.IsFalse(result.Succeeded);
        Assert.IsNotEmpty(result.Errors);
    }

    [TestMethod]
    public async Task DeleteAsync_ShouldThrowOperationCanceledException_WhenTokenIsCanceled()
    {
        var user = await SeedUserAsync("delete-cancel@example.com");

        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            () => _service.DeleteAsync(user, cts.Token));

        _context.ChangeTracker.Clear();

        var exists = await _context.Users.AnyAsync(u => u.Id == user.Id);

        Assert.IsTrue(exists);
    }
}
