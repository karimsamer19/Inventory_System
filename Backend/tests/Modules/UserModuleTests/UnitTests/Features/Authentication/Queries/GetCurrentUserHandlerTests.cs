using Ardalis.Result;
using UserModule.Application.Features.Authentication.Queries.GetCurrentUser;

namespace UserModuleTests.UnitTests.Features.Authentication.Queries;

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

        var result = await handler.Handle(new GetCurrentUserQuery(), CancellationToken.None);

        Assert.AreEqual(ResultStatus.Unauthorized, result.Status);
        Assert.AreEqual(0, userRepository.GetByIdCallCount);
    }

    [TestMethod]
    public async Task Handle_WhenCurrentUserDoesNotExist_ReturnsNotFound()
    {
        var userRepository = new FakeAuthenticationUserRepository();
        var handler = new GetCurrentUserHandler(
            new FakeAuthenticationCurrentUserService { UserId = AuthenticationTestData.UserId },
            userRepository);

        var result = await handler.Handle(new GetCurrentUserQuery(), CancellationToken.None);

        Assert.AreEqual(ResultStatus.NotFound, result.Status);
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

        Assert.IsTrue(result.IsSuccess);
        Assert.IsNotNull(result.Value);
        Assert.AreEqual(user.Id, result.Value.Id);
        Assert.AreEqual(user.FirstName, result.Value.FirstName);
        Assert.AreEqual(user.LastName, result.Value.LastName);
        Assert.AreEqual(user.Email, result.Value.Email);
        Assert.AreEqual(user.UserName, result.Value.UserName);
        Assert.AreEqual(cts.Token, userRepository.LastCancellationToken);
    }
}
