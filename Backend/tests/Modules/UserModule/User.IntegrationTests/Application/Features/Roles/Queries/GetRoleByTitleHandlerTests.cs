using UserModule.Application.Features.Roles.Queries.GetRoleByTitle;

namespace Tests.Modules.UserModule.IntegrationTests.Application.Features.Roles.Queries;

[TestClass]
public class GetRoleByTitleHandlerTests : RoleHandlerTestBase
{
    private GetRoleByTitleHandler CreateHandler()
        => new(CreateRoleRepository());

    [TestMethod]
    public async Task Handle_WhenRoleExists_ReturnsMappedRoleDto()
    {
        var title = UniqueTitle("Auditor");
        var role = await SeedRoleAsync(
            title: title,
            description: "Read-only auditor",
            isActive: true,
            isDefault: true);

        var result = await CreateHandler().Handle(new GetRoleByTitleQuery(title));

        Assert.IsNotNull(result);
        Assert.AreEqual(role.Id, result.Id);
        Assert.AreEqual(title, result.Title);
        Assert.AreEqual("Read-only auditor", result.Description);
        Assert.AreEqual("Active", result.Status);
        Assert.IsTrue(result.isDefault);
    }

    [TestMethod]
    public async Task Handle_WhenRoleDoesNotExist_ReturnsNull()
    {
        await SeedRoleAsync();

        var result = await CreateHandler().Handle(
            new GetRoleByTitleQuery(UniqueTitle("Missing")));

        Assert.IsNull(result);
    }

    [TestMethod]
    public async Task Handle_WhenTitleDiffersInCase_ReturnsNull()
    {
        var title = UniqueTitle("CaseRole");
        await SeedRoleAsync(title: title);

        var result = await CreateHandler().Handle(
            new GetRoleByTitleQuery(title.ToUpperInvariant()));

        Assert.IsNull(result);
    }
}
