using UserModule.Application.Features.Permissions.Queries.ExistsPermissionByTitle;

namespace Tests.Modules.UserModule.IntegrationTests.Application.Features.Permissions.Queries;

[TestClass]
public class ExistsPermissionByTitleHandlerTests : PermissionHandlerTestBase
{
    private ExistsPermissionByTitleHandler CreateHandler()
        => new(CreatePermissionRepository());

    [TestMethod]
    public async Task Handle_WhenPermissionDoesNotExist_ReturnsTrue()
    {
        await SeedPermissionAsync();

        var result = await CreateHandler().Handle(
            new ExistsPermissionByTitleQuery(UniqueTitle("Missing")));

        Assert.IsTrue(result);
    }

    [TestMethod]
    public async Task Handle_WhenPermissionExists_ReturnsFalse()
    {
        var title = UniqueTitle("Exists");
        await SeedPermissionAsync(title: title);

        var result = await CreateHandler().Handle(
            new ExistsPermissionByTitleQuery(title));

        Assert.IsFalse(result);
    }
}
