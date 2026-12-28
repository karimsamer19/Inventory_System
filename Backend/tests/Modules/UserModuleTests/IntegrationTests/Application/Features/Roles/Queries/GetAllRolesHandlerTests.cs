using UserModule.Application.Features.Roles.Queries.GetAllRoles;

namespace UserModuleTests.IntegrationTests.Application.Features.Roles.Queries;

[TestClass]
public class GetAllRolesHandlerTests : RoleHandlerTestBase
{
    private GetAllRolesHandler CreateHandler()
        => new(CreateRoleRepository());

    [TestMethod]
    public async Task Handle_WhenRolesExist_ReturnsMappedRoleDtos()
    {
        var activeRole = await SeedRoleAsync(
            title: UniqueTitle("Active"),
            description: "Active role",
            isActive: true,
            isDefault: false);
        var inactiveDefaultRole = await SeedRoleAsync(
            title: UniqueTitle("Default"),
            description: "Default role",
            isActive: false,
            isDefault: true);

        var result = (await CreateHandler().Handle(
            new GetAllRolesQuery(),
            CancellationToken.None)).Value.ToList();

        var activeDto = result.SingleOrDefault(r => r.Id == activeRole.Id);
        Assert.IsNotNull(activeDto);
        Assert.AreEqual(activeRole.Title, activeDto.Title);
        Assert.AreEqual("Active", activeDto.Status);
        Assert.IsFalse(activeDto.isDefault);

        var defaultDto = result.SingleOrDefault(r => r.Id == inactiveDefaultRole.Id);
        Assert.IsNotNull(defaultDto);
        Assert.AreEqual(inactiveDefaultRole.Title, defaultDto.Title);
        Assert.AreEqual("Inactive", defaultDto.Status);
        Assert.IsTrue(defaultDto.isDefault);
    }

    [TestMethod]
    public async Task Handle_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            async () => await CreateHandler().Handle(new GetAllRolesQuery(), cts.Token));
    }
}
