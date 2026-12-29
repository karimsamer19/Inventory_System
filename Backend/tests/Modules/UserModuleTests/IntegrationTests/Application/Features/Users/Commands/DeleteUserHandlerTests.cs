using Microsoft.EntityFrameworkCore;
using Ardalis.Result;
using UserModule.Application.Features.Users.Commands.DeleteUser;

namespace UserModuleTests.IntegrationTests.Application.Features.Users.Commands;

[TestClass]
public class DeleteUserHandlerTests : UserHandlerTestBase
{
    private DeleteUserHandler CreateHandler()
        => new(CreateIdentityService(), CreateUserRepository());

    [TestMethod]
    public async Task Handle_WhenUserExists_DeletesUserFromDatabase()
    {
        var target = await SeedUserAsync();
        var other = await SeedUserAsync();

        var result = await CreateHandler().Handle(
            new DeleteUserCommand(target.Id),
            CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(ResultStatus.Ok, result.Status);

        Context.ChangeTracker.Clear();

        var targetExists = await Context.Users.AnyAsync(u => u.Id == target.Id);
        var otherExists = await Context.Users.AnyAsync(u => u.Id == other.Id);

        Assert.IsFalse(targetExists);
        Assert.IsTrue(otherExists);
    }

    [TestMethod]
    public async Task Handle_WhenUserDoesNotExist_ReturnsNotFound()
    {
        var existing = await SeedUserAsync();

        var result = await CreateHandler().Handle(
            new DeleteUserCommand("missing-user-id"),
            CancellationToken.None);

        Assert.IsFalse(result.IsSuccess);
        Assert.AreEqual(ResultStatus.NotFound, result.Status);
        Assert.IsNotEmpty(result.Errors);

        var existingStillPresent = await Context.Users.AnyAsync(u => u.Id == existing.Id);
        Assert.IsTrue(existingStillPresent);
    }

    [TestMethod]
    public async Task Handle_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        var user = await SeedUserAsync();

        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            async () => await CreateHandler().Handle(new DeleteUserCommand(user.Id), cts.Token));

        Context.ChangeTracker.Clear();

        var exists = await Context.Users.AnyAsync(u => u.Id == user.Id);
        Assert.IsTrue(exists);
    }
}
