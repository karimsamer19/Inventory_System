using Microsoft.EntityFrameworkCore;
using UserModule.Infrastructure.Persistence;

namespace UserModuleTests.IntegrationTests.Fixtures;

[TestClass]
public static class AssemblyFixture
{
    private static readonly SemaphoreSlim InitLock = new(1, 1);
    private static PostgreSqlFixture? _fixture;
    private static DbContextOptions<UserDbContext>? _options;

    public static DbContextOptions<UserDbContext> Options =>
        GetOptionsAsync().GetAwaiter().GetResult();

    public static async Task<DbContextOptions<UserDbContext>> GetOptionsAsync()
    {
        if (_options is not null)
            return _options;

        await InitLock.WaitAsync();
        try
        {
            if (_options is not null)
                return _options;

            _fixture = new PostgreSqlFixture();
            await _fixture.InitializeAsync();

            var options = new DbContextOptionsBuilder<UserDbContext>()
                .UseNpgsql(_fixture.ConnectionString)
                .Options;

            await using var db = new UserDbContext(options);
            await db.Database.MigrateAsync();

            _options = options;
            return _options;
        }
        finally
        {
            InitLock.Release();
        }
    }

    [AssemblyCleanup]
    public static async Task AssemblyCleanup()
    {
        if (_fixture is not null)
        {
            await _fixture.DisposeAsync();
            _fixture = null;
            _options = null;
        }
    }
}
