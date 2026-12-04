using Microsoft.EntityFrameworkCore;
using UserModule.Infrastructure.Persistence;

namespace Tests.Modules.UserModule.IntegrationTests.Fixtures;

[TestClass]
public static class AssemblyFixture
{
    private static PostgreSqlFixture _fixture = null!;

    public static DbContextOptions<UserDbContext> Options { get; private set; } = null!;

    [AssemblyInitialize]
    public static async Task AssemblyInitialize(TestContext context)
    {
        _fixture = new PostgreSqlFixture();
        await _fixture.InitializeAsync();

        Options = new DbContextOptionsBuilder<UserDbContext>()
            .UseNpgsql(_fixture.ConnectionString)
            .Options;

        await using var db = new UserDbContext(Options);
        await db.Database.MigrateAsync();
    }

    [AssemblyCleanup]
    public static async Task AssemblyCleanup()
    {
        await _fixture.DisposeAsync();
    }
}