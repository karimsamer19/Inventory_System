using Tests.Modules.UserModule.IntegrationTests.Data;
using UserModule.Application.Features.Users.Queries.CheckUserEmailExists;

namespace Tests.Modules.UserModule.IntegrationTests.Application.Features.Users.Queries;

[TestClass]
public class CheckUserEmailExistsHandlerTests : UserHandlerTestBase
{
    private CheckUserEmailExistsHandler CreateHandler()
        => new(CreateUserRepository());

    [TestMethod]
    public async Task Handle_WhenEmailExists_ReturnsTrue()
    {
        var email = UserTestData.UniqueEmail();
        await SeedUserAsync(email: email);

        var result = await CreateHandler().Handle(
            new CheckUserEmailExistsQuery(email),
            CancellationToken.None);

        Assert.IsTrue(result);
    }

    [TestMethod]
    public async Task Handle_WhenEmailDiffersInCase_ReturnsTrue()
    {
        var email = $"CaseCheck_{Guid.NewGuid():N}@Example.com";
        await SeedUserAsync(email: email);

        var result = await CreateHandler().Handle(
            new CheckUserEmailExistsQuery(email.ToUpperInvariant()),
            CancellationToken.None);

        Assert.IsTrue(result);
    }

    [TestMethod]
    public async Task Handle_WhenEmailDoesNotExist_ReturnsFalse()
    {
        await SeedUserAsync();

        var result = await CreateHandler().Handle(
            new CheckUserEmailExistsQuery(UserTestData.UniqueEmail()),
            CancellationToken.None);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public async Task Handle_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            () => CreateHandler().Handle(
                new CheckUserEmailExistsQuery(UserTestData.UniqueEmail()),
                cts.Token));
    }
}
