using Microsoft.VisualStudio.TestTools.UnitTesting;
using UserModule.Application.DTOs.PermissionDTOs.Commands;
using UserModule.Application.Features.Permissions.Commands.CreatePermissions;
using UserModule.Application.Features.Permissions.Commands.CreatePermission;
using UserModule.Domain.Entities;
using UserModule.Application.Interfaces.Persistence.Repositories;
using Tests.Modules.UserModule.UnitTests.Features.Roles;

namespace Tests.Modules.UserModule.UnitTests.Features.Permissions;

[TestClass]
public class CreatePermissionsHandlerTests
{
    private FakeMultiplePermissionCommandRepository _repository = null!;
    private FakeCommitChanges _commitChanges = null!;
    private CreatePermissionsHandler _handler = null!;

    [TestInitialize]
    public void Setup()
    {
        _repository = new FakeMultiplePermissionCommandRepository();
        _commitChanges = new FakeCommitChanges();

        var validator = new CreatePermissionsValidator();

        _handler = new CreatePermissionsHandler(
            _repository,
            _commitChanges,
            validator);
    }

    [TestMethod]
    public async Task Handle_ShouldCreatePermissions_WhenAllDtosAreValid()
    {
        // Arrange
        var dtos = new List<CreatePermissionDto>
        {
            new("Create Product", "Allows creating products"),
            new("Delete Product", "Allows deleting products")
        };

        var command = new CreatePermissionsCommand(dtos);

        using var cts = new CancellationTokenSource();

        // Act
        var result = await _handler.Handle(command, cts.Token);

        // Assert
        Assert.HasCount(2, _repository.AddedPermissions);
        Assert.AreEqual(1, _commitChanges.CallCount);
        Assert.AreEqual(cts.Token, _commitChanges.LastCancellationToken);
    }

    [TestMethod]
    public async Task Handle_ShouldFail_WhenTitleIsEmpty()
    {
        // Arrange
        var dtos = new List<CreatePermissionDto>
        {
            new("", "Allows creating products")
        };

        var command = new CreatePermissionsCommand(dtos);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.IsEmpty(_repository.AddedPermissions);
        Assert.AreEqual(0, _commitChanges.CallCount);
    }

    [TestMethod]
    public async Task Handle_ShouldFail_WhenTitleExceedsMaximumLength()
    {
        // Arrange
        var dtos = new List<CreatePermissionDto>
        {
            new(new string('A', 101), "Allows creating products")
        };

        var command = new CreatePermissionsCommand(dtos);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.IsEmpty(_repository.AddedPermissions);
        Assert.AreEqual(0, _commitChanges.CallCount);
    }

    [TestMethod]
    public async Task Handle_ShouldFail_WhenDescriptionIsEmpty()
    {
        // Arrange
        var dtos = new List<CreatePermissionDto>
        {
            new("Create Product", "")
        };

        var command = new CreatePermissionsCommand(dtos);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.IsEmpty(_repository.AddedPermissions);
        Assert.AreEqual(0, _commitChanges.CallCount);
    }

    [TestMethod]
    public async Task Handle_ShouldFail_WhenDescriptionExceedsMaximumLength()
    {
        // Arrange
        var dtos = new List<CreatePermissionDto>
        {
            new("Create Product", new string('A', 251))
        };

        var command = new CreatePermissionsCommand(dtos);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.IsEmpty(_repository.AddedPermissions);
        Assert.AreEqual(0, _commitChanges.CallCount);
    }

    [TestMethod]
    public async Task Handle_ShouldNotAddAnyPermission_WhenAtLeastOneDtoIsInvalid()
    {
        // Arrange
        var dtos = new List<CreatePermissionDto>
        {
            new("Create Product", "Allows creating products"),
            new("", "Allows deleting products")
        };

        var command = new CreatePermissionsCommand(dtos);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.IsEmpty(_repository.AddedPermissions);
        Assert.AreEqual(0, _commitChanges.CallCount);
    }
}

internal sealed class FakeMultiplePermissionCommandRepository
    : IPermissionCommandRepository
{
    public List<Permission> AddedPermissions { get; } = [];

    public void Add(Permission permission)
        => AddedPermissions.Add(permission);

    public void Remove(Permission permission)
        => AddedPermissions.Remove(permission);
}