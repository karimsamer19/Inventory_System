using UserModule.Application.Features.Permissions.Queries.GetPermissionById;

namespace Tests.Modules.UserModule.IntegrationTests.Application.Features.Permissions.Queries;

[TestClass]
public class GetPermissionByIdHandlerTests : PermissionHandlerTestBase
{
    private GetPermissionByIdHandler CreateHandler()
        => new(CreatePermissionRepository());

    [TestMethod]
    public async Task Handle_WhenPermissionExists_ReturnsMappedDetailsDto()
    {
        var permission = await SeedPermissionAsync(
            title: UniqueTitle("Read"),
            description: "Can read records");

        var result = await CreateHandler().Handle(
            new GetPermissionByIdQuery(permission.Id),
            CancellationToken.None);

        Assert.IsNotNull(result);
        Assert.AreEqual(permission.Id, result.Id);
        Assert.AreEqual(permission.Title, result.Title);
        Assert.AreEqual("Can read records", result.Description);
        Assert.IsFalse(result.IsAssigned);
        Assert.IsEmpty(result.Roles);
    }

    [TestMethod]
    public async Task Handle_WhenPermissionDoesNotExist_ReturnsNull()
    {
        var result = await CreateHandler().Handle(
            new GetPermissionByIdQuery(Guid.NewGuid()),
            CancellationToken.None);

        Assert.IsNull(result);
    }

    [TestMethod]
    public async Task Handle_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        var permission = await SeedPermissionAsync();
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            () => CreateHandler().Handle(new GetPermissionByIdQuery(permission.Id), cts.Token));
    }
}
