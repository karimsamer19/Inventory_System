using Ardalis.Result;
using UserModule.Application.Authorization;
using UserModule.Application.Features.Roles.Queries.GetRoleById;

namespace UserModuleTests.IntegrationTests.Application.Features.Roles.Queries;

[TestClass]
public class GetRoleByIdHandlerTests : RoleHandlerTestBase
{
    private GetRoleByIdHandler CreateHandler()
        => new(CreateRoleRepository());

    [TestMethod]
    public async Task Handle_WhenRoleExistsWithPermissions_ReturnsMappedDetailsDto()
    {
        var role = await SeedRoleAsync(
            title: UniqueTitle("Manager"),
            description: "Manager role",
            isActive: true,
            isDefault: false,
            UserPermissions.UsersView,
            UserPermissions.UsersCreate);

        var result = await CreateHandler().Handle(
            new GetRoleByIdQuery(role.Id),
            CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(role.Id, result.Value.Id);
        Assert.AreEqual(role.Title, result.Value.Title);
        Assert.AreEqual("Manager role", result.Value.Description);
        Assert.AreEqual("Active", result.Value.Status);
        Assert.IsFalse(result.Value.isDefault);
        Assert.HasCount(2, result.Value.Permissions);
        CollectionAssert.AreEquivalent(
            new[] { UserPermissions.UsersView, UserPermissions.UsersCreate },
            result.Value.Permissions.ToArray());
    }

    [TestMethod]
    public async Task Handle_WhenRoleDoesNotExist_ReturnsNotFound()
    {
        var result = await CreateHandler().Handle(
            new GetRoleByIdQuery(Guid.NewGuid()),
            CancellationToken.None);

        Assert.AreEqual(ResultStatus.NotFound, result.Status);
    }

    [TestMethod]
    public async Task Handle_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        var role = await SeedRoleAsync();
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            async () => await CreateHandler().Handle(new GetRoleByIdQuery(role.Id), cts.Token));
    }
}
