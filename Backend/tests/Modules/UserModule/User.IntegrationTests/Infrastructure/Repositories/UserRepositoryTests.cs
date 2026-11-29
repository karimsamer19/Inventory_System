using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using UserModule.Infrastructure.Persistence;
using UserModule.Infrastructure.Repositories;
using User.IntegrationTests.Fixtures;
using UserModule.Domain.Entities;
using UserEntity = UserModule.Domain.Entities.User;

namespace User.IntegrationTests.Infrastructure.Repositories;

[TestClass]
public class UserRepositoryTests
{
    // ---------- Shared state (one container per test class) ----------

    private static PostgreSqlFixture _fixture = null!;
    private static DbContextOptions<UserDbContext> _options = null!;

    // ---------- Per-test state ----------

    private UserDbContext _context = null!;
    private UserRepository _repository = null!;
    private IDbContextTransaction _transaction = null!;

    // ---------- Test data ----------

    private static readonly DateOnly ValidBirthday =
        DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-25);

    private const string ValidFirstName = "Karim";
    private const string ValidLastName = "Samer";

    private static Role CreateRole()
    {
        return new Role(
            "Administrator",
            "System administrator role");
    }

    private static UserEntity CreateUser(
        Guid roleId,
        DateOnly? birthday = null,
        Address? address = null)
    {
        return new UserEntity(
            roleId,
            ValidFirstName,
            ValidLastName,
            birthday,
            address);
    }

    /// <summary>
    /// Inserts a Role and a User into the database and saves them.
    /// Do NOT call AddAsync again on the returned user.
    /// </summary>
    private async Task<UserEntity> AddUserAsync(string? email = null)
    {
        var role = CreateRole();
        await _context.Set<Role>().AddAsync(role);

        var user = CreateUser(role.Id, ValidBirthday);
        user.Id = Guid.NewGuid().ToString();

        if (email is not null)
        {
            user.Email = email;
            user.NormalizedEmail = email.ToUpperInvariant();
        }

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        // Force the repository to read from the database, not the change tracker
        _context.ChangeTracker.Clear();

        return user;
    }

    // ---------- Lifecycle ----------

    [ClassInitialize]
    public static async Task ClassInitialize(TestContext context)
    {
        // Start PostgreSQL container
        _fixture = new PostgreSqlFixture();
        await _fixture.InitializeAsync();

        // Configure DbContext
        _options = new DbContextOptionsBuilder<UserDbContext>()
            .UseNpgsql(_fixture.ConnectionString)
            .Options;

        // Apply migrations
        await using var dbContext = new UserDbContext(_options);
        await dbContext.Database.MigrateAsync();
    }

    [TestInitialize]
    public async Task TestInitialize()
    {
        _context = new UserDbContext(_options);

        // Each test runs inside its own transaction
        _transaction = await _context.Database.BeginTransactionAsync();

        _repository = new UserRepository(_context);
    }

    [TestCleanup]
    public async Task TestCleanup()
    {
        await _transaction.RollbackAsync();
        await _transaction.DisposeAsync();
        await _context.DisposeAsync();
    }

    [ClassCleanup]
    public static async Task ClassCleanup()
    {
        await _fixture.DisposeAsync();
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
    public async Task GetAllAsync_ShouldReturnUntrackedEntities()
    {
        await AddUserAsync("tracked@example.com");

        var result = await _repository.GetAllAsync();

        Assert.HasCount(1, result);
        Assert.AreEqual(0, _context.ChangeTracker.Entries<UserEntity>().Count());
    }

    // ---------- GetByIdAsync ----------

    [TestMethod]
    public async Task GetByIdAsync_ShouldReturnUser_WhenUserExists()
    {
        var user = await AddUserAsync();

        var result = await _repository.GetByIdAsync(user.Id);

        Assert.IsNotNull(result);
        Assert.AreEqual(user.Id, result.Id);
        Assert.AreEqual(ValidFirstName, result.FirstName);
        Assert.AreEqual(ValidLastName, result.LastName);
        Assert.AreEqual(ValidBirthday, result.DateOfBirth);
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