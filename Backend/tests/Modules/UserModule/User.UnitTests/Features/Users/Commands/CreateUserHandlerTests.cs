using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.DTOs.UserDTOs.Commands;
using UserModule.Application.Features.Users.Commands.CreateUser;

namespace Tests.Modules.UserModule.UnitTests.Features.Users.Commands;

[TestClass]
public class CreateUserHandlerTests
{
    [TestMethod]
    public async Task Handle_MapsUserAndReturnsIdentityServiceResult()
    {
        var identityService = new FakeIdentityService
        {
            CreateResult = OpreationResult.Failure(EnOpreationResults.Conflict, ["Email already exists"])
        };
        var handler = new CreateUserHandler(identityService);
        var roleId = Guid.NewGuid();
        var dto = new CreateUserDto(
            "new.user@example.com",
            "dto-password",
            "New",
            "User",
            "new_user",
            roleId,
            null,
            null);
        using var cts = new CancellationTokenSource();

        var result = await handler.Handle(
            new CreateUserCommand(dto, "command-password"),
            cts.Token);

        Assert.AreSame(identityService.CreateResult, result);
        Assert.IsNotNull(identityService.CreatedUser);
        Assert.AreEqual(roleId, identityService.CreatedUser.RoleId);
        Assert.AreEqual("new.user@example.com", identityService.CreatedUser.Email);
        Assert.AreEqual("New", identityService.CreatedUser.FirstName);
        Assert.AreEqual("User", identityService.CreatedUser.LastName);
        Assert.AreEqual("new_user", identityService.CreatedUser.UserName);
        Assert.AreEqual("command-password", identityService.Password);
        Assert.AreEqual(cts.Token, identityService.LastCancellationToken);
    }
}
