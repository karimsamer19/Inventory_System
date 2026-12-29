using Microsoft.EntityFrameworkCore;
using Ardalis.Result;
using UserModule.Application.DTOs.UserDTOs.Commands;
using UserModule.Application.Features.Users.Commands.UpdateUser;
using UserModule.Domain.Entities;

namespace UserModuleTests.IntegrationTests.Application.Features.Users.Commands;

[TestClass]
public class UpdateUserHandlerTests : UserHandlerTestBase
{
    private UpdateUserHandler CreateHandler()
        => new(CreateIdentityService(), CreateUserRepository());

    [TestMethod]
    public async Task Handle_WhenUserExistsAndAllFieldsProvided_UpdatesAndPersistsUser()
    {
        var user = await SeedUserAsync();
        var newBirthday = DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-22);
        var newAddress = new Address("Egypt", "Alexandria", "Corniche Rd", "45", "12", "21500");
        var dto = new UpdateUserDto("Ahmed", "Mostafa", newBirthday, newAddress);

        var result = await CreateHandler().Handle(new UpdateUserCommand(user.Id, dto), CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(ResultStatus.Ok, result.Status);

        Context.ChangeTracker.Clear();

        var saved = await Context.Users.AsNoTracking()
            .SingleAsync(u => u.Id == user.Id);

        Assert.AreEqual("Ahmed", saved.FirstName);
        Assert.AreEqual("Mostafa", saved.LastName);
        Assert.AreEqual(newBirthday, saved.DateOfBirth);
        Assert.AreEqual(newAddress, saved.Address);
    }

    [TestMethod]
    public async Task Handle_WhenOnlyFirstNameProvided_UpdatesOnlyFirstName()
    {
        var user = await SeedUserAsync();
        var originalLastName = user.LastName;
        var originalBirthday = user.DateOfBirth;
        var dto = new UpdateUserDto("Youssef", null, null, null);

        var result = await CreateHandler().Handle(new UpdateUserCommand(user.Id, dto), CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);

        Context.ChangeTracker.Clear();

        var saved = await Context.Users.AsNoTracking()
            .SingleAsync(u => u.Id == user.Id);

        Assert.AreEqual("Youssef", saved.FirstName);
        Assert.AreEqual(originalLastName, saved.LastName);
        Assert.AreEqual(originalBirthday, saved.DateOfBirth);
    }

    [TestMethod]
    public async Task Handle_WhenOnlyAddressProvided_ReplacesExistingAddress()
    {
        var initialAddress = new Address("Egypt", "Cairo", "Old St", "1");
        var user = await SeedUserAsync(address: initialAddress);
        var updatedAddress = new Address("Egypt", "Giza", "New St", "99", "3", "12511");

        var result = await CreateHandler().Handle(
            new UpdateUserCommand(user.Id, new UpdateUserDto(null, null, null, updatedAddress)),
            CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);

        Context.ChangeTracker.Clear();

        var saved = await Context.Users.AsNoTracking()
            .SingleAsync(u => u.Id == user.Id);

        Assert.AreEqual(updatedAddress, saved.Address);
    }

    [TestMethod]
    public async Task Handle_WhenUserDoesNotExist_ReturnsNotFound()
    {
        var dto = new UpdateUserDto("Ahmed", "Mostafa", null, null);

        var result = await CreateHandler().Handle(new UpdateUserCommand("missing-user-id", dto), CancellationToken.None);

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(ResultStatus.NotFound, result.Status);
        Assert.IsNotEmpty(result.Errors);
    }

    [TestMethod]
    public async Task Handle_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        var user = await SeedUserAsync();
        var originalFirstName = user.FirstName;
        var dto = new UpdateUserDto("Changed", null, null, null);

        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            async () => await CreateHandler().Handle(new UpdateUserCommand(user.Id, dto), cts.Token));

        Context.ChangeTracker.Clear();

        var saved = await Context.Users.AsNoTracking()
            .SingleAsync(u => u.Id == user.Id);
        Assert.AreEqual(originalFirstName, saved.FirstName);
    }
}
