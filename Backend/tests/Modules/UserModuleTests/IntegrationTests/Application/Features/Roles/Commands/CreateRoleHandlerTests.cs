using Microsoft.EntityFrameworkCore;
using Ardalis.Result;
using UserModule.Application.DTOs.RoleDTOs.Commands;
using UserModule.Application.Features.Roles.Commands.CreateRole;
using UserModule.Domain.Enums;

namespace UserModuleTests.IntegrationTests.Application.Features.Roles.Commands;

[TestClass]
public class CreateRoleHandlerTests : RoleHandlerTestBase
{
    private CreateRoleHandler CreateHandler()
        => new(CreateRoleCommandRepository(), CreateCommitChanges());

    [TestMethod]
    public async Task Handle_WhenCommandIsValid_CreatesAndPersistsRole()
    {
        var title = UniqueTitle("Admin");
        var dto = new CreateRoleDto(title, "Full system access", IsDefault: true);

        var result = await CreateHandler().Handle(
            new CreateRoleCommand(dto),
            CancellationToken.None);

        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(ResultStatus.Ok, result.Status);

        Context.ChangeTracker.Clear();

        var saved = await Context.roles.AsNoTracking()
            .SingleOrDefaultAsync(r => r.Title == title);

        Assert.IsNotNull(saved);
        Assert.AreEqual(title, saved.Title);
        Assert.AreEqual("Full system access", saved.Description);
        Assert.IsTrue(saved.IsDefault);
        Assert.AreEqual(RoleStatus.InActive, saved.Status);
    }

    [TestMethod]
    public async Task Handle_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        var title = UniqueTitle("Cancelled");
        var dto = new CreateRoleDto(title, "Should not persist");

        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            async () => await CreateHandler().Handle(new CreateRoleCommand(dto), cts.Token));

        var exists = await Context.roles.AnyAsync(r => r.Title == title);
        Assert.IsFalse(exists);
    }
}
