using Microsoft.EntityFrameworkCore;
using Tests.Modules.UserModule.IntegrationTests.Data;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.DTOs.Authentication.Commands.Register;
using UserModule.Application.Features.Authentication.Commands.Register;
using UserModule.Domain.Entities;
using UserModule.Domain.Enums;

namespace Tests.Modules.UserModule.IntegrationTests.Application.Features.Authentication.Commands;

[TestClass]
public class RegisterHandlerTests : AuthenticationHandlerTestBase
{
    private RegisterHandler CreateHandler()
        => new(CreateIdentityService(), CreateRoleRepository(), new RegisterValidator());

    [TestMethod]
    public async Task Handle_WhenCommandIsValidAndDefaultRoleExists_RegistersAndPersistsUser()
    {
        var defaultRole = await SeedRoleAsync(isActive: true, isDefault: true, title: "DefaultUser");
        var email = UserTestData.UniqueEmail();
        var userName = UserTestData.UniqueUserName();
        var address = new Address("Egypt", "Cairo", "El Tahrir", "15", "2", "11511");
        var dto = new RegisterUserDto(
            "Karim",
            "Samer",
            email,
            userName,
            ValidPassword,
            ValidPassword,
            UserTestData.ValidBirthday,
            address);

        var result = await CreateHandler().Handle(
            new RegisterCommand(dto),
            CancellationToken.None);

        Assert.IsTrue(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Success, result.Status);

        Context.ChangeTracker.Clear();

        var saved = await Context.Users.AsNoTracking()
            .SingleOrDefaultAsync(u => u.Email == email);

        Assert.IsNotNull(saved);
        Assert.AreEqual(defaultRole.Id, saved.RoleId);
        Assert.AreEqual(userName, saved.UserName);
        Assert.AreEqual("Karim", saved.FirstName);
        Assert.AreEqual("Samer", saved.LastName);
        Assert.AreEqual(UserStatus.Suspended, saved.Status);
        Assert.AreEqual(address, saved.Address);
    }

    [TestMethod]
    public async Task Handle_WhenValidationFails_ReturnsFailureWithoutPersistingUser()
    {
        await SeedRoleAsync(isActive: true, isDefault: true);
        var email = UserTestData.UniqueEmail();
        var dto = new RegisterUserDto(
            "Karim",
            "Samer",
            email,
            UserTestData.UniqueUserName(),
            ValidPassword,
            "DifferentPassword123!",
            UserTestData.ValidBirthday,
            null);

        var result = await CreateHandler().Handle(
            new RegisterCommand(dto),
            CancellationToken.None);

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Failed, result.Status);
        Assert.IsFalse(await Context.Users.AnyAsync(u => u.Email == email));
    }

    [TestMethod]
    public async Task Handle_WhenDefaultRoleDoesNotExist_ReturnsNotFound()
    {
        var email = UserTestData.UniqueEmail();
        var dto = new RegisterUserDto(
            "Karim",
            "Samer",
            email,
            UserTestData.UniqueUserName(),
            ValidPassword,
            ValidPassword,
            UserTestData.ValidBirthday,
            null);

        var result = await CreateHandler().Handle(
            new RegisterCommand(dto),
            CancellationToken.None);

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.NotFound, result.Status);
        Assert.IsFalse(await Context.Users.AnyAsync(u => u.Email == email));
    }

    [TestMethod]
    public async Task Handle_WhenEmailAlreadyExists_ReturnsFailure()
    {
        var defaultRole = await SeedRoleAsync(isActive: true, isDefault: true);
        var existingEmail = UserTestData.UniqueEmail();
        await SeedUserWithPasswordAsync(email: existingEmail, roleId: defaultRole.Id);

        var dto = new RegisterUserDto(
            "Ali",
            "Hassan",
            existingEmail,
            UserTestData.UniqueUserName(),
            ValidPassword,
            ValidPassword,
            UserTestData.ValidBirthday,
            null);

        var result = await CreateHandler().Handle(
            new RegisterCommand(dto),
            CancellationToken.None);

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Failed, result.Status);
    }

    [TestMethod]
    public async Task Handle_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        await SeedRoleAsync(isActive: true, isDefault: true);
        var email = UserTestData.UniqueEmail();
        var dto = new RegisterUserDto(
            "Karim",
            "Samer",
            email,
            UserTestData.UniqueUserName(),
            ValidPassword,
            ValidPassword,
            UserTestData.ValidBirthday,
            null);

        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            () => CreateHandler().Handle(new RegisterCommand(dto), cts.Token));
    }
}
