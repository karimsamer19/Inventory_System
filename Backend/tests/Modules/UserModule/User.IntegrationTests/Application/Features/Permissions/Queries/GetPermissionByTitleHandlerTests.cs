using UserModule.Application.Features.Permissions.Queries.GetPermissionByTitle;

namespace Tests.Modules.UserModule.IntegrationTests.Application.Features.Permissions.Queries;

[TestClass]
public class GetPermissionByTitleHandlerTests : PermissionHandlerTestBase
{
    private GetPermissionByTitleHandler CreateHandler()
        => new(CreatePermissionRepository());

    [TestMethod]
    public async Task Handle_WhenPermissionExists_ReturnsMappedDetailsDto()
    {
        var title = UniqueTitle("Export");
        var permission = await SeedPermissionAsync(
            title: title,
            description: "Can export reports");

        var result = await CreateHandler().Handle(
            new GetPermissionByTitleQuery(title),
            CancellationToken.None);

        Assert.IsNotNull(result);
        Assert.AreEqual(permission.Id, result.Id);
        Assert.AreEqual(title, result.Title);
        Assert.AreEqual("Can export reports", result.Description);
        Assert.IsFalse(result.IsAssigned);
        Assert.IsEmpty(result.Roles);
    }

    [TestMethod]
    public async Task Handle_WhenPermissionDoesNotExist_ReturnsNull()
    {
        await SeedPermissionAsync();

        var result = await CreateHandler().Handle(
            new GetPermissionByTitleQuery(UniqueTitle("Missing")),
            CancellationToken.None);

        Assert.IsNull(result);
    }

    [TestMethod]
    public async Task Handle_WhenTitleDiffersInCase_ReturnsNull()
    {
        var title = UniqueTitle("CasePerm");
        await SeedPermissionAsync(title: title);

        var result = await CreateHandler().Handle(
            new GetPermissionByTitleQuery(title.ToUpperInvariant()),
            CancellationToken.None);

        Assert.IsNull(result);
    }

    [TestMethod]
    public async Task Handle_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        var title = UniqueTitle("Cancelled");
        await SeedPermissionAsync(title: title);

        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            () => CreateHandler().Handle(new GetPermissionByTitleQuery(title), cts.Token));
    }
}
