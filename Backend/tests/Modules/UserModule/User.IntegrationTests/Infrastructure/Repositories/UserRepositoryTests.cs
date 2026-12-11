using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Storage;
using UserModule.Domain.Entities;
using UserModule.Infrastructure.Persistence;
using UserModule.Infrastructure.Repositories;
using Tests.Modules.UserModule.IntegrationTests.Fixtures;
using Tests.Modules.UserModule.IntegrationTests.Data;
using UserEntity = UserModule.Domain.Entities.User;

namespace Tests.Modules.UserModule.IntegrationTests.Infrastructure.Repositories;

[TestClass]
public class UserRepositoryTests
{


    private UserDbContext _context = null!;
    private UserRepository _repository = null!;
    private IDbContextTransaction _transaction = null!;

    // ---------- Test data ----------

    private Task<UserEntity> AddUserAsync(string? email = null)
        => UserTestData.AddUserAsync(_context, email);

    // ---------- Lifecycle ----------

    [TestInitialize]
    public async Task TestInitialize()
    {
        _context = new UserDbContext(AssemblyFixture.Options);
        _transaction = await _context.Database.BeginTransactionAsync();
        _repository = new UserRepository(_context, new UpperInvariantLookupNormalizer());
    }

    [TestCleanup]
    public async Task TestCleanup()
    {
        await _transaction.RollbackAsync();
        await _transaction.DisposeAsync();
        await _context.DisposeAsync();
    }

    // ---------- GetAllAsync ----------

    [TestMethod]
    public async Task GetAllAsync_ShouldReturnEmptyList_WhenNoUsersExist()
    {
        var result = await _repository.GetAllAsync();

        Assert.IsNotNull(result);
        Assert.IsEmpty(result);
    }

    [TestMethod]
    public async Task GetAllAsync_ShouldReturnAllUsers_WhenMultipleUsersExist()
    {
        var first = await AddUserAsync("first@example.com");
        var second = await AddUserAsync("second@example.com");

        var result = await _repository.GetAllAsync();

        Assert.HasCount(2, result);
        CollectionAssert.AreEquivalent(
            new[] { first.Id, second.Id },
            result.Select(u => u.Id).ToArray());
    }

    [TestMethod]
    public async Task GetAllAsync_ShouldReturnTrackedEntities()
    {
        await AddUserAsync("tracked@example.com");

        _context.ChangeTracker.Clear();

        var result = await _repository.GetAllAsync();

        Assert.HasCount(1, result);

        Assert.AreEqual(
            1,
            _context.ChangeTracker.Entries<UserEntity>().Count());
    }

    // ---------- GetByIdAsync ----------

    [TestMethod]
    public async Task GetByIdAsync_ShouldReturnUser_WhenUserExists()
    {
        var user = await AddUserAsync();

        var result = await _repository.GetByIdAsync(user.Id);

        Assert.IsNotNull(result);
        Assert.AreEqual(user.Id, result.Id);
        Assert.AreEqual(UserTestData.ValidFirstName, result.FirstName);
        Assert.AreEqual(UserTestData.ValidLastName, result.LastName);
        Assert.AreEqual(UserTestData.ValidBirthday, result.DateOfBirth);
        Assert.AreEqual(user.RoleId, result.RoleId);
    }

    [TestMethod]
    public async Task GetByIdAsync_ShouldReturnOnlyMatchingUser_WhenMultipleUsersExist()
    {
        await AddUserAsync("other@example.com");
        var target = await AddUserAsync("target@example.com");

        var result = await _repository.GetByIdAsync(target.Id);

        Assert.IsNotNull(result);
        Assert.AreEqual(target.Id, result.Id);
        Assert.AreEqual("target@example.com", result.Email);
    }

    [TestMethod]
    public async Task GetByIdAsync_ShouldReturnNull_WhenUserDoesNotExist()
    {
        var result = await _repository.GetByIdAsync("non-existing-id");

        Assert.IsNull(result);
    }

    [TestMethod]
    public async Task GetByIdAsync_ShouldReturnNull_WhenIdIsEmpty()
    {
        await AddUserAsync();

        var result = await _repository.GetByIdAsync(string.Empty);

        Assert.IsNull(result);
    }

    // ---------- GetByEmailAsync ----------

    [TestMethod]
    public async Task GetByEmailAsync_ShouldReturnUser_WhenEmailExists()
    {
        var user = await AddUserAsync("test@example.com");

        var result = await _repository.GetByEmailAsync("test@example.com");

        Assert.IsNotNull(result);
        Assert.AreEqual(user.Id, result.Id);
    }

    [TestMethod]
    public async Task GetByEmailAsync_ShouldBeCaseInsensitive()
    {
        var user = await AddUserAsync("Test@Example.com");

        var result = await _repository.GetByEmailAsync("tEsT@eXaMpLe.COM");

        Assert.IsNotNull(result);
        Assert.AreEqual(user.Id, result.Id);
    }

    [TestMethod]
    public async Task GetByEmailAsync_ShouldReturnCorrectUser_WhenMultipleUsersExist()
    {
        await AddUserAsync("a@example.com");
        var target = await AddUserAsync("b@example.com");

        var result = await _repository.GetByEmailAsync("b@example.com");

        Assert.IsNotNull(result);
        Assert.AreEqual(target.Id, result.Id);
    }

    [TestMethod]
    public async Task GetByEmailAsync_ShouldReturnNull_WhenEmailDoesNotExist()
    {
        await AddUserAsync("exists@example.com");

        var result = await _repository.GetByEmailAsync("missing@example.com");

        Assert.IsNull(result);
    }

    // ---------- ExistsByEmailAsync ----------

    [TestMethod]
    public async Task ExistsByEmailAsync_ShouldReturnTrue_WhenEmailExists()
    {
        await AddUserAsync("test@example.com");

        var result = await _repository.ExistsByEmailAsync("test@example.com");

        Assert.IsTrue(result);
    }

    [TestMethod]
    public async Task ExistsByEmailAsync_ShouldBeCaseInsensitive()
    {
        await AddUserAsync("Test@Example.com");

        var result = await _repository.ExistsByEmailAsync("TEST@example.com");

        Assert.IsTrue(result);
    }

    [TestMethod]
    public async Task ExistsByEmailAsync_ShouldReturnFalse_WhenEmailDoesNotExist()
    {
        await AddUserAsync("exists@example.com");

        var result = await _repository.ExistsByEmailAsync("missing@example.com");

        Assert.IsFalse(result);
    }

    [TestMethod]
    public async Task ExistsByEmailAsync_ShouldReturnFalse_WhenNoUsersExist()
    {
        var result = await _repository.ExistsByEmailAsync("anyone@example.com");

        Assert.IsFalse(result);
    }
}