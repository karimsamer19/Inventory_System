using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Features.Roles.Commands.CreateRole;
using UserModule.Application.DTOs.RoleDTOs.Commands;

namespace Tests.Modules.UserModule.UnitTests.Features.Roles.Commands;

[TestClass]
public class CreateRoleHandlerTests
{
    [TestMethod]
    public async Task Handle_AddsMappedRoleAndReturnsSuccess()
    {
        var repository = new FakeRoleCommandRepository();
        using var cts = new CancellationTokenSource();
        var commitChanges = new FakeCommitChanges
        {
            Result = 1
        };
        var handler = new CreateRoleHandler(repository, commitChanges);

        var result = await handler.Handle(
            new CreateRoleCommand(new CreateRoleDto("Warehouse Manager", "Manage warehouses")),
            cts.Token);

        Assert.AreEqual(EnOpreationResults.Success, result.Status);
        Assert.IsNotNull(repository.AddedRole);
        Assert.AreEqual("Warehouse Manager", repository.AddedRole.Title);
        Assert.AreEqual("Manage warehouses", repository.AddedRole.Description);
        Assert.AreEqual(1, commitChanges.CallCount);
        Assert.AreEqual(cts.Token, commitChanges.LastCancellationToken);
    }

    [TestMethod]
    public async Task Handle_WhenSaveReturnsZero_ReturnsFailed()
    {
        var repository = new FakeRoleCommandRepository();
        var commitChanges = new FakeCommitChanges { Result = 0 };
        var handler = new CreateRoleHandler(repository, commitChanges);

        var result = await handler.Handle(
            new CreateRoleCommand(new CreateRoleDto("Warehouse Manager", "Manage warehouses")),
            CancellationToken.None);

        Assert.AreEqual(EnOpreationResults.Failed, result.Status);
    }
}
