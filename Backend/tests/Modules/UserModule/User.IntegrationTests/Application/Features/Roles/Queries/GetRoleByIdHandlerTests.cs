using UserModule.Application.Features.Roles.Queries.GetRoleById;

namespace Tests.Modules.UserModule.IntegrationTests.Application.Features.Roles.Queries;

[TestClass]
public class GetRoleByIdHandlerTests : RoleHandlerTestBase
{
    private GetRoleByIdHandler CreateHandler()
        => new(CreateRoleRepository());

    [TestMethod]
    public async Task Handle_WhenRoleExistsWithPermissions_ReturnsMappedDetailsDto()
    {
        var firstPermission = await SeedPermissionAsync(UniqueTitle("Read"));
        var secondPermission = await SeedPermissionAsync(UniqueTitle("Write"));
        var role = await SeedRoleAsync(
            title: UniqueTitle("Manager"),
            description: "Manager role",
            isActive: true,
            isDefault: false,
            firstPermission.Id,
            secondPermission.Id);

        var result = await CreateHandler().Handle(
            new GetRoleByIdQuery(role.Id),
            CancellationToken.None);

        Assert.IsNotNull(result);
        Assert.AreEqual(role.Id, result.Id);
        Assert.AreEqual(role.Title, result.Title);
        Assert.AreEqual("Manager role", result.Description);
        Assert.AreEqual("Active", result.Status);
        Assert.IsFalse(result.isDefault);
        Assert.HasCount(2, result.Permissions);
        CollectionAssert.AreEquivalent(
            new[] { firstPermission.Title, secondPermission.Title },
            result.Permissions.ToArray());
    }

    [TestMethod]
    public async Task Handle_WhenRoleDoesNotExist_ReturnsNull()
    {
        var result = await CreateHandler().Handle(
            new GetRoleByIdQuery(Guid.NewGuid()),
            CancellationToken.None);

        Assert.IsNull(result);
    }

    [TestMethod]
    public async Task Handle_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        var role = await SeedRoleAsync();
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            () => CreateHandler().Handle(new GetRoleByIdQuery(role.Id), cts.Token));
    }
}
