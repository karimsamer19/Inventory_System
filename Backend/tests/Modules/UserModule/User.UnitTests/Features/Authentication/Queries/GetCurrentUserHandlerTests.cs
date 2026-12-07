using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Features.Authentication.Queries.GetCurrentUser;

namespace Tests.Modules.UserModule.UnitTests.Features.Authentication.Queries;

[TestClass]
public class GetCurrentUserHandlerTests
{
    [TestMethod]
    public async Task Handle_WhenUserIsNotAuthenticated_ReturnsFailureWithoutLookingUpUser()
    {
        var userRepository = new FakeAuthenticationUserRepository();
        var handler = new GetCurrentUserHandler(
            new FakeAuthenticationCurrentUserService(),
            userRepository);

        var result = await handler.Handle(new GetCurrentUserQuery());

        Assert.AreEqual(EnOpreationResults.Failed, result.Status);
        Assert.AreEqual(0, userRepository.GetByIdCallCount);
    }

    [TestMethod]
    public async Task Handle_WhenCurrentUserDoesNotExist_ReturnsNotFound()
    {
        var userRepository = new FakeAuthenticationUserRepository();
        var handler = new GetCurrentUserHandler(
            new FakeAuthenticationCurrentUserService { UserId = AuthenticationTestData.UserId },
            userRepository);

        var result = await handler.Handle(new GetCurrentUserQuery());

        Assert.AreEqual(EnOpreationResults.NotFound, result.Status);
        Assert.AreEqual(AuthenticationTestData.UserId, userRepository.RequestedId);
    }

    [TestMethod]
    public async Task Handle_WhenCurrentUserExists_ReturnsMappedUser()
    {
        var user = AuthenticationTestData.CreateUser();
        var userRepository = new FakeAuthenticationUserRepository { UserById = user };
        using var cts = new CancellationTokenSource();
        var handler = new GetCurrentUserHandler(
            new FakeAuthenticationCurrentUserService { UserId = user.Id },
            userRepository);

        var result = await handler.Handle(new GetCurrentUserQuery(), cts.Token);

        Assert.IsTrue(result.Succeeded);
        Assert.IsNotNull(result.Data);
        Assert.AreEqual(user.Id, result.Data.Id);
        Assert.AreEqual(user.FirstName, result.Data.FirstName);
        Assert.AreEqual(user.LastName, result.Data.LastName);
        Assert.AreEqual(user.Email, result.Data.Email);
        Assert.AreEqual(user.UserName, result.Data.UserName);
        Assert.AreEqual(cts.Token, userRepository.LastCancellationToken);
    }
}
