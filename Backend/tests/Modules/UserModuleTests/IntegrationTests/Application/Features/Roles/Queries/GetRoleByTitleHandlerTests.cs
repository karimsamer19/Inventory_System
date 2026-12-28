using Ardalis.Result;
using UserModule.Application.Features.Roles.Queries.GetRoleByTitle;

namespace UserModuleTests.IntegrationTests.Application.Features.Roles.Queries;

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

        var result = await CreateHandler().Handle(new GetRoleByTitleQuery(title), CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(role.Id, result.Value.Id);
        Assert.AreEqual(title, result.Value.Title);
        Assert.AreEqual("Read-only auditor", result.Value.Description);
        Assert.AreEqual("Active", result.Value.Status);
        Assert.IsTrue(result.Value.isDefault);
    }

    [TestMethod]
    public async Task Handle_WhenRoleDoesNotExist_ReturnsNotFound()
    {
        await SeedRoleAsync();

        var result = await CreateHandler().Handle(
            new GetRoleByTitleQuery(UniqueTitle("Missing")),
            CancellationToken.None);

        Assert.AreEqual(ResultStatus.NotFound, result.Status);
    }

    [TestMethod]
    public async Task Handle_WhenTitleDiffersInCase_ReturnsNotFound()
    {
        var title = UniqueTitle("CaseRole");
        await SeedRoleAsync(title: title);

        var result = await CreateHandler().Handle(
            new GetRoleByTitleQuery(title.ToUpperInvariant()),
            CancellationToken.None);

        Assert.AreEqual(ResultStatus.NotFound, result.Status);
    }
}
