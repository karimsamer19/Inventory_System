using UserModule.Domain.Entities;
using UserModule.Infrastructure.Persistence;
using UserEntity = UserModule.Domain.Entities.User;

namespace UserModule.IntegrationTests.Data;

public static class UserTestData
{
    public static readonly DateOnly ValidBirthday =
        DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-25);

    public const string ValidFirstName = "Karim";
    public const string ValidLastName = "Samer";

    public static Role CreateRole()
    {
        return new Role(
            "Administrator",
            "System administrator role");
    }

    /// <summary>
    /// Unique per call, so several users can be inserted in one test
    /// without violating the unique indexes on email / username.
    /// </summary>
    public static string UniqueEmail() =>
        $"user_{Guid.NewGuid():N}@test.com";

    public static string UniqueUserName() =>
        $"user_{Guid.NewGuid().ToString("N")[..12]}";

    public static UserEntity CreateUser(
        Guid roleId,
        DateOnly? birthday = null,
        Address? address = null,
        string? email = null,
        string? userName = null)
    {
        return new UserEntity(
            roleId,
            ValidFirstName,
            ValidLastName,
            email ?? UniqueEmail(),
            userName ?? UniqueUserName(),
            birthday,
            address);
    }

    /// <summary>
    /// Inserts a Role and a User into the database and saves them.
    /// Do NOT call AddAsync again on the returned user.
    /// </summary>
    public static async Task<UserEntity> AddUserAsync(
        UserDbContext context,
        string? email = null)
    {
        var role = CreateRole();
        await context.Set<Role>().AddAsync(role);

        var user = CreateUser(role.Id, ValidBirthday, email: email);

        // Tests expect UserName == Email when an email is given.
        // Set directly: the domain validation doesn't allow '@' in user names.
        if (email is not null)
            user.UserName = email;

        // Inserting through the DbContext bypasses UserManager,
        // so the normalized values must be set manually.
        user.NormalizedEmail = user.Email!.ToUpperInvariant();
        user.NormalizedUserName = user.UserName!.ToUpperInvariant();

        await context.Users.AddAsync(user);
        await context.SaveChangesAsync();

        // Force the repository to read from the database, not the change tracker
        context.ChangeTracker.Clear();

        return user;
    }

    /// <summary>
    /// Saves a Role and returns a new User that is NOT added to the context yet
    /// (e.g. to be created through UserManager / the repository).
    /// </summary>
    public static async Task<UserEntity> NewUserAsync(
        UserDbContext context,
        string email)
    {
        var role = CreateRole();
        await context.Set<Role>().AddAsync(role);
        await context.SaveChangesAsync();

        var user = CreateUser(role.Id, ValidBirthday, email: email);

        // Tests expect UserName == Email (set directly: the domain
        // validation doesn't allow '@' in user names).
        user.UserName = email;

        return user;
    }
}