using Microsoft.EntityFrameworkCore;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.DTOs.PermissionDTOs.Commands;
using UserModule.Application.Features.Permissions.Commands.CreatePermission;
using UserModule.Application.Features.Permissions.Commands.CreatePermissions;

namespace Tests.Modules.UserModule.IntegrationTests.Application.Features.Permissions.Commands;

[TestClass]
public class CreatePermissionsHandlerTests : PermissionHandlerTestBase
{
    private CreatePermissionsHandler CreateHandler()
        => new(
            CreatePermissionCommandRepository(),
            CreateCommitChanges(),
            new CreatePermissionsValidator());

    [TestMethod]
    public async Task Handle_WhenAllDtosAreValid_CreatesAndPersistsAllPermissions()
    {
        var firstTitle = UniqueTitle("First");
        var secondTitle = UniqueTitle("Second");
        var dtos = new List<CreatePermissionDto>
        {
            new(firstTitle, "First permission description"),
            new(secondTitle, "Second permission description")
        };

        var result = await CreateHandler().Handle(
            new CreatePermissionsCommand(dtos),
            CancellationToken.None);

        Assert.IsTrue(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Success, result.Status);

        Context.ChangeTracker.Clear();

        var saved = await Context.Permissions.AsNoTracking()
            .Where(p => p.Title == firstTitle || p.Title == secondTitle)
            .ToListAsync();

        Assert.HasCount(2, saved);
    }

    [TestMethod]
    public async Task Handle_WhenAnyDtoFailsValidation_ReturnsFailureWithoutPersistingAnyPermission()
    {
        var validTitle = UniqueTitle("Valid");
        var dtos = new List<CreatePermissionDto>
        {
            new(validTitle, "Valid permission description"),
            new(string.Empty, string.Empty)
        };

        var result = await CreateHandler().Handle(
            new CreatePermissionsCommand(dtos),
            CancellationToken.None);

        Assert.IsFalse(result.Succeeded);
        Assert.AreEqual(EnOpreationResults.Failed, result.Status);
        Assert.IsNotEmpty(result.Errors);

        var exists = await Context.Permissions.AnyAsync(p => p.Title == validTitle);
        Assert.IsFalse(exists);
    }

    [TestMethod]
    public async Task Handle_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        var title = UniqueTitle("Cancelled");
        var dtos = new List<CreatePermissionDto>
        {
            new(title, "Valid permission description")
        };

        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            () => CreateHandler().Handle(new CreatePermissionsCommand(dtos), cts.Token));

        var exists = await Context.Permissions.AnyAsync(p => p.Title == title);
        Assert.IsFalse(exists);
    }
}
