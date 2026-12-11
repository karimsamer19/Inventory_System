using UserModule.Application.Common.Results.Enums;
using UserModule.Application.Common.Results.Helpers;
using UserModule.Application.DTOs.UserDTOs.Commands;
using UserModule.Application.Features.Users.Commands.UpdateUser;
using UserModule.Domain.Entities;

namespace Tests.Modules.UserModule.UnitTests.Features.Users.Commands;

[TestClass]
public class UpdateUserHandlerTests
{
    [TestMethod]
    public async Task Handle_WhenUserExists_DelegatesUpdateAndReturnsItsResult()
    {
        var user = UserFeatureTestData.CreateUser();
        var repository = new FakeUserRepository { UserById = user };
        var identityService = new FakeIdentityService
        {
            UpdateResult = OpreationResult.Failure(EnOpreationResults.Failed, ["Update rejected"])
        };
        var handler = new UpdateUserHandler(identityService, repository);
        using var cts = new CancellationTokenSource();

        var result = await handler.Handle(
            new UpdateUserCommand(
                user.Id,
                new UpdateUserDto("Updated", "User", null, null)),
            cts.Token);

        Assert.AreSame(identityService.UpdateResult, result);
        Assert.AreSame(user, identityService.UpdatedUser);
        Assert.AreEqual(user.Id, repository.RequestedId);
        Assert.AreEqual(cts.Token, identityService.LastCancellationToken);
    }

    [TestMethod]
    public async Task Handle_WhenUserDoesNotExist_ReturnsNotFoundWithoutUpdating()
    {
        var repository = new FakeUserRepository();
        var identityService = new FakeIdentityService();
        var handler = new UpdateUserHandler(identityService, repository);

        var result = await handler.Handle(
            new UpdateUserCommand(
                "missing-user",
                new UpdateUserDto("Updated", "User", null, null)));

        Assert.AreEqual(EnOpreationResults.NotFound, result.Status);
        Assert.AreEqual(0, identityService.UpdateCallCount);
    }

    [TestMethod]
    public async Task Handle_WhenDateOfBirthProvided_UpdatesUserBirthday()
    {
        var user = UserFeatureTestData.CreateUser();
        var newDateOfBirth = new DateOnly(2005, 5, 15);

        var repository = new FakeUserRepository { UserById = user };
        var identityService = new FakeIdentityService();
        var handler = new UpdateUserHandler(identityService, repository);

        var result = await handler.Handle(
            new UpdateUserCommand(
                user.Id,
                new UpdateUserDto("Updated", "User", newDateOfBirth, null)));

        Assert.AreEqual(EnOpreationResults.Success, result.Status);
        Assert.AreEqual(newDateOfBirth, user.DateOfBirth);
        Assert.AreSame(user, identityService.UpdatedUser);
        Assert.AreEqual(1, identityService.UpdateCallCount);
    }
    [TestMethod]
    public async Task Handle_WhenAddressProvided_UpdatesUserAddress()
    {
        var user = UserFeatureTestData.CreateUser();

        var newAddress = new Address(
            "Egypt",
            "Cairo",
            "Nasr City",
            "10");

        var repository = new FakeUserRepository { UserById = user };
        var identityService = new FakeIdentityService();
        var handler = new UpdateUserHandler(identityService, repository);

        var result = await handler.Handle(
            new UpdateUserCommand(
                user.Id,
                new UpdateUserDto("Updated", "User", null, newAddress)));

        Assert.AreEqual(EnOpreationResults.Success, result.Status);
        Assert.AreEqual(newAddress, user.Address);
        Assert.AreSame(user, identityService.UpdatedUser);
        Assert.AreEqual(1, identityService.UpdateCallCount);
    }
}
