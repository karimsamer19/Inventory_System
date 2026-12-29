using Ardalis.Result;
using UserModule.Application.Features.Users.Queries.GetAllUsers;

namespace UserModuleTests.IntegrationTests.Application.Features.Users.Queries;

[TestClass]
public class GetAllUsersHandlerTests : UserHandlerTestBase
{
    private GetAllUsersHandler CreateHandler()
        => new(CreateUserRepository());

    [TestMethod]
    public async Task Handle_WhenNoUsersExist_ReturnsEmptyList()
    {
        var result = await CreateHandler().Handle(new GetAllUsersQuery(), CancellationToken.None);

        Assert.AreEqual(ResultStatus.Ok, result.Status);
        Assert.IsNotNull(result.Value);
        Assert.IsEmpty(result.Value);
    }

    [TestMethod]
    public async Task Handle_WhenMultipleUsersExist_ReturnsAllMappedUsers()
    {
        var role = await SeedRoleAsync();
        var activeUser = await SeedUserAsync(isActive: true, roleId: role.Id);
        var suspendedUser = await SeedUserAsync(isActive: false, roleId: role.Id);

        var result = await CreateHandler().Handle(new GetAllUsersQuery(), CancellationToken.None);

        Assert.AreEqual(ResultStatus.Ok, result.Status);
        Assert.IsNotNull(result.Value);
        Assert.HasCount(2, result.Value);

        var activeDto = result.Value.SingleOrDefault(u => u.Id == activeUser.Id);
        Assert.IsNotNull(activeDto);
        Assert.AreEqual(activeUser.Email, activeDto.Email);
        Assert.AreEqual(activeUser.UserName, activeDto.UserName);
        Assert.AreEqual(activeUser.FirstName, activeDto.FirstName);
        Assert.AreEqual(activeUser.LastName, activeDto.LastName);
        Assert.AreEqual("Active", activeDto.Status);

        var suspendedDto = result.Value.SingleOrDefault(u => u.Id == suspendedUser.Id);
        Assert.IsNotNull(suspendedDto);
        Assert.AreEqual(suspendedUser.Email, suspendedDto.Email);
        Assert.AreEqual("Suspended", suspendedDto.Status);
    }

    [TestMethod]
    public async Task Handle_WhenCancellationRequested_ThrowsOperationCanceledException()
    {
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(
            async () => await CreateHandler().Handle(new GetAllUsersQuery(), cts.Token));
    }
}
