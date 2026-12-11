using UserModule.Application.Features.Permissions.Queries.GetAllPermissions;

namespace Tests.Modules.UserModule.IntegrationTests.Application.Features.Permissions.Queries;

[TestClass]
public class GetAllPermissionsHandlerTests : PermissionHandlerTestBase
{
    private GetAllPermissionsHandler CreateHandler()
        => new(CreatePermissionRepository());

    [TestMethod]
    public async Task Handle_WhenPermissionsExist_ReturnsMappedPermissionDtos()
    {
        var first = await SeedPermissionAsync(UniqueTitle("First"), "First description");
        var second = await SeedPermissionAsync(UniqueTitle("Second"), "Second description");

        var result = await CreateHandler().Handle(
            new GetAllPermissionsQuery(),
            CancellationToken.None);

        var firstDto = result.SingleOrDefault(p => p.Id == first.Id);
        Assert.IsNotNull(firstDto);
        Assert.AreEqual(first.Title, firstDto.Title);
        Assert.AreEqual("First description", firstDto.Description);

        var secondDto = result.SingleOrDefault(p => p.Id == second.Id);
        Assert.IsNotNull(secondDto);
        Assert.AreEqual(second.Title, secondDto.Title);
        Assert.AreEqual("Second description", secondDto.Description);
    }
}
