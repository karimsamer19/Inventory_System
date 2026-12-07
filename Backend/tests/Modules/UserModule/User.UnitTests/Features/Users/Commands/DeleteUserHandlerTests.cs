using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.Features.Users.Commands.DeleteUser;

namespace Tests.Modules.UserModule.UnitTests.Features.Users.Commands;

[TestClass]
public class DeleteUserHandlerTests
{
    [TestMethod]
    public async Task Handle_WhenUserExists_DelegatesDeleteAndReturnsItsResult()
    {
        var user = UserFeatureTestData.CreateUser();
        var repository = new FakeUserRepository { UserById = user };
        var identityService = new FakeIdentityService
        {
            DeleteResult = OpreationResult.Failure(EnOpreationResults.Failed, ["Delete rejected"])
        };
        var handler = new DeleteUserHandler(identityService, repository);
        using var cts = new CancellationTokenSource();

        var result = await handler.Handle(new DeleteUserCommand(user.Id), cts.Token);

        Assert.AreSame(identityService.DeleteResult, result);
        Assert.AreSame(user, identityService.DeletedUser);
        Assert.AreEqual(user.Id, repository.RequestedId);
        Assert.AreEqual(cts.Token, identityService.LastCancellationToken);
    }

    [TestMethod]
    public async Task Handle_WhenUserDoesNotExist_ReturnsNotFoundWithoutDeleting()
    {
        var repository = new FakeUserRepository();
        var identityService = new FakeIdentityService();
        var handler = new DeleteUserHandler(identityService, repository);

        var result = await handler.Handle(new DeleteUserCommand("missing-user"));

        Assert.AreEqual(EnOpreationResults.NotFound, result.Status);
        Assert.AreEqual(0, identityService.DeleteCallCount);
    }
}
