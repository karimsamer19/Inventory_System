using Microsoft.EntityFrameworkCore;
using UserModuleTests.Data;
using Ardalis.Result;
using UserModule.Application.DTOs.UserDTOs.Commands;
using UserModule.Application.Features.Users.Commands.CreateUser;
using UserModule.Domain.Entities;
using UserModule.Domain.Enums;

namespace UserModuleTests.IntegrationTests.Application.Features.Users.Commands;

[TestClass]
public class CreateUserHandlerTests : UserHandlerTestBase
{
    private CreateUserHandler CreateHandler()
        => new(CreateIdentityService());

    [TestMethod]
    public async Task Handle_WhenCommandIsValid_CreatesAndPersistsUser()
    {
        var role = await SeedRoleAsync();
        var email = UserTestData.UniqueEmail();
        var userName = UserTestData.UniqueUserName();
        var address = new Address("Egypt", "Cairo", "Tahrir St", "12", "4B", "11511");
        var dto = new CreateUserDto(
            email,
            ValidPassword,
            "Karim",
            "Samer",
            userName,
            role.Id,
            UserTestData.ValidBirthday,
            address);

        var handler = CreateHandler();
        var result = await handler.Handle(
            new CreateUserCommand(dto),
            CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(ResultStatus.Ok, result.Status);
        Assert.IsEmpty(result.Errors);

        Context.ChangeTracker.Clear();

        var saved = await Context.Users.AsNoTracking()
            .SingleOrDefaultAsync(u => u.Email == email);

        Assert.IsNotNull(saved);
        Assert.AreEqual(role.Id, saved.RoleId);
        Assert.AreEqual("Karim", saved.FirstName);
        Assert.AreEqual("Samer", saved.LastName);
        Assert.AreEqual(userName, saved.UserName);
        Assert.AreEqual(email.ToUpperInvariant(), saved.NormalizedEmail);
        Assert.AreEqual(userName.ToUpperInvariant(), saved.NormalizedUserName);
        Assert.AreEqual(UserTestData.ValidBirthday, saved.DateOfBirth);
        Assert.AreEqual(UserStatus.Suspended, saved.Status);
        Assert.IsNotNull(saved.PasswordHash);
        Assert.AreEqual(address, saved.Address);
    }

    [TestMethod]
    public async Task Handle_WhenOptionalFieldsAreNull_CreatesUserWithoutBirthdayOrAddress()
    {
        var role = await SeedRoleAsync();
        var email = UserTestData.UniqueEmail();
        var userName = UserTestData.UniqueUserName();
        var dto = new CreateUserDto(
            email,
            ValidPassword,
            "Omar",
            "Adel",
            userName,
            role.Id,
            null,
            null);

        var result = await CreateHandler().Handle(
            new CreateUserCommand(dto),
            CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);

        Context.ChangeTracker.Clear();

        var saved = await Context.Users.AsNoTracking()
            .SingleOrDefaultAsync(u => u.Email == email);

        Assert.IsNotNull(saved);
        Assert.IsNull(saved.DateOfBirth);
        Assert.IsNull(saved.Address);
    }

    [TestMethod]
    public async Task Handle_WhenEmailAlreadyExists_ReturnsFailureAndDoesNotCreateUser()
    {
        var role = await SeedRoleAsync();
        var existingEmail = UserTestData.UniqueEmail();
        await SeedUserAsync(email: existingEmail, roleId: role.Id);

        var dto = new CreateUserDto(
            existingEmail,
            ValidPassword,
            "Ali",
            "Hassan",
            UserTestData.UniqueUserName(),
            role.Id,
            null,
            null);

        var result = await CreateHandler().Handle(
            new CreateUserCommand(dto),
            CancellationToken.None);

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(ResultStatus.Error, result.Status);
        Assert.IsNotEmpty(result.Errors);

        var count = await Context.Users.CountAsync(
            u => u.NormalizedEmail == existingEmail.ToUpperInvariant());
        Assert.AreEqual(1, count);
    }

    [TestMethod]
    public async Task Handle_WhenUserNameAlreadyExists_ReturnsFailureAndDoesNotCreateUser()
    {
        var role = await SeedRoleAsync();
        var existingUserName = UserTestData.UniqueUserName();
        await SeedUserAsync(userName: existingUserName, roleId: role.Id);

        var newEmail = UserTestData.UniqueEmail();
        var dto = new CreateUserDto(
            newEmail,
            ValidPassword,
            "Ali",
            "Hassan",
            existingUserName,
            role.Id,
            null,
            null);

        var result = await CreateHandler().Handle(
            new CreateUserCommand(dto),
            CancellationToken.None);

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(ResultStatus.Error, result.Status);
        Assert.IsNotEmpty(result.Errors);

        var exists = await Context.Users.AnyAsync(u => u.Email == newEmail);
        Assert.IsFalse(exists);
    }

    [TestMethod]
    public async Task Handle_WhenPasswordIsWeak_ReturnsFailureWithoutPersistingUser()
    {
        var role = await SeedRoleAsync();
        var email = UserTestData.UniqueEmail();
        var dto = new CreateUserDto(
            email,
            "123",
            "Mona",
            "Tarek",
            UserTestData.UniqueUserName(),
            role.Id,
            null,
            null);

        var result = await CreateHandler().Handle(
            new CreateUserCommand(dto),
            CancellationToken.None);

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(ResultStatus.Error, result.Status);
        Assert.IsTrue(result.Errors.Any(
            error => error.Contains("Password", StringComparison.OrdinalIgnoreCase)));

        var exists = await Context.Users.AnyAsync(u => u.Email == email);
        Assert.IsFalse(exists);
    }

    [TestMethod]
    public async Task Handle_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        var role = await SeedRoleAsync();
        var email = UserTestData.UniqueEmail();
        var dto = new CreateUserDto(
            email,
            ValidPassword,
            "Nour",
            "Khaled",
            UserTestData.UniqueUserName(),
            role.Id,
            null,
            null);

        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            async () => await CreateHandler().Handle(new CreateUserCommand(dto), cts.Token));

        var exists = await Context.Users.AnyAsync(u => u.Email == email);
        Assert.IsFalse(exists);
    }
}
