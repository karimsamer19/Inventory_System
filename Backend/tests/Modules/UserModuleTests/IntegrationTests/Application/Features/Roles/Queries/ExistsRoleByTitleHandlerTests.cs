using UserModule.Application.Features.Roles.Queries.ExistsRoleByTitle;

namespace UserModuleTests.IntegrationTests.Application.Features.Roles.Queries;

[TestClass]
public class ExistsRoleByTitleHandlerTests : RoleHandlerTestBase
{
    private ExistsRoleByTitleHandler CreateHandler()
        => new(CreateRoleRepository());

    [TestMethod]
    public async Task Handle_WhenRoleExists_ReturnsTrue()
    {
        var title = UniqueTitle("Exists");
        await SeedRoleAsync(title: title);

        var result = await CreateHandler().Handle(new ExistsRoleByTitleQuery(title), CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);
        Assert.IsTrue(result.Value);
    }

    [TestMethod]
    public async Task Handle_WhenRoleDoesNotExist_ReturnsFalse()
    {
        await SeedRoleAsync();

        var result = await CreateHandler().Handle(
            new ExistsRoleByTitleQuery(UniqueTitle("Missing")),
            CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);
        Assert.IsFalse(result.Value);
    }
}
