using Microsoft.EntityFrameworkCore;
using WarehouseModule.Infrastructure.Persistence;

namespace WarehouseModuleTests.IntegrationTests.Fixtures;

[TestClass]
public static class WarehouseAssemblyFixture
{
    private static readonly SemaphoreSlim InitLock = new(1, 1);
    private static WarehousePostgreSqlFixture? _fixture;
    private static DbContextOptions<WarehouseDbContext>? _options;

    public static string ConnectionString => GetConnectionStringAsync().GetAwaiter().GetResult();

    public static DbContextOptions<WarehouseDbContext> Options => GetOptionsAsync().GetAwaiter().GetResult();

    public static async Task<string> GetConnectionStringAsync()
    {
        await GetOptionsAsync();
        return _fixture!.ConnectionString;
    }

    public static async Task<DbContextOptions<WarehouseDbContext>> GetOptionsAsync()
    {
        if (_options is not null)
            return _options;

        await InitLock.WaitAsync();
        try
        {
            if (_options is not null)
                return _options;

            _fixture = new WarehousePostgreSqlFixture();
            await _fixture.InitializeAsync();

            var options = new DbContextOptionsBuilder<WarehouseDbContext>()
                .UseNpgsql(_fixture.ConnectionString)
                .Options;

            await using var db = new WarehouseDbContext(options);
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
