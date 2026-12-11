using UserModule.Application.Features.Roles.Queries.ExistsRoleByTitle;

namespace Tests.Modules.UserModule.IntegrationTests.Application.Features.Roles.Queries;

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

        var result = await CreateHandler().Handle(new ExistsRoleByTitleQuery(title));

        Assert.IsTrue(result);
    }

    [TestMethod]
    public async Task Handle_WhenRoleDoesNotExist_ReturnsFalse()
    {
        await SeedRoleAsync();

        var result = await CreateHandler().Handle(
            new ExistsRoleByTitleQuery(UniqueTitle("Missing")));

        Assert.IsFalse(result);
    }
}
