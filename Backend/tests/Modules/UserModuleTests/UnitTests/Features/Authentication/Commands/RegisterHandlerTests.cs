using Ardalis.Result;
using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.DTOs.Authentication.Commands.Register;
using UserModule.Application.Features.Authentication.Commands.Register;
using UserModule.Domain.Entities;

namespace UserModuleTests.UnitTests.Features.Authentication.Commands;

[TestClass]
public class RegisterHandlerTests
{
    private static RegisterCommand ValidCommand()
        => new(new RegisterUserDto(
            "Jane",
            "Doe",
            "jane.doe@example.com",
            "jane_doe",
            "Password123",
            "Password123",
            null,
            null));

    [TestMethod]
    public async Task Handle_WhenValidAndDefaultRoleExists_CreatesUserAndReturnsIdentityResult()
    {
        var role = new Role("Default Role", "Default role description", isDefault: true);
        var roleRepository = new FakeAuthenticationRoleRepository { DefaultRole = role };
        var identityService = new FakeAuthenticationIdentityService
        {
            CreateResult = OpreationResult.Failure(EnOpreationResults.Conflict, ["Email already exists"])
        };
        using var cts = new CancellationTokenSource();
        var handler = new RegisterHandler(
            identityService,
            roleRepository,
            new RegisterValidator());

        var result = await handler.Handle(ValidCommand(), cts.Token);

        Assert.AreEqual(ResultStatus.Error, result.Status);
        Assert.IsNotNull(identityService.CreatedUser);
        Assert.AreEqual(role.Id, identityService.CreatedUser.RoleId);
        Assert.AreEqual("jane.doe@example.com", identityService.CreatedUser.Email);
        Assert.AreEqual("jane_doe", identityService.CreatedUser.UserName);
        Assert.AreEqual("Password123", identityService.CreatedPassword);
        Assert.AreEqual(1, roleRepository.FindDefaultRoleCallCount);
        Assert.AreEqual(cts.Token, roleRepository.LastCancellationToken);
    }

    [TestMethod]
    public async Task Handle_WhenDefaultRoleDoesNotExist_ReturnsNotFound()
    {
        var identityService = new FakeAuthenticationIdentityService();
        var roleRepository = new FakeAuthenticationRoleRepository();
        var handler = new RegisterHandler(
            identityService,
            roleRepository,
            new RegisterValidator());

        var result = await handler.Handle(ValidCommand(), CancellationToken.None);

        Assert.AreEqual(ResultStatus.NotFound, result.Status);
        Assert.AreEqual(0, identityService.CreateCallCount);
    }

    [TestMethod]
    public async Task Handle_WhenValidationFails_ReturnsFailureWithoutLookingUpRole()
    {
        var identityService = new FakeAuthenticationIdentityService();
        var roleRepository = new FakeAuthenticationRoleRepository();
        var handler = new RegisterHandler(
            identityService,
            roleRepository,
            new RegisterValidator());
        var invalidCommand = new RegisterCommand(
            new RegisterUserDto("", "", "invalid-email", "", "short", "different", null, null));

        var result = await handler.Handle(invalidCommand, CancellationToken.None);

        Assert.AreEqual(ResultStatus.Invalid, result.Status);
        Assert.AreEqual(0, roleRepository.FindDefaultRoleCallCount);
        Assert.AreEqual(0, identityService.CreateCallCount);
    }
}
