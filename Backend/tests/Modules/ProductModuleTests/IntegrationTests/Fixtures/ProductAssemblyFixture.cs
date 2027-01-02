using Microsoft.EntityFrameworkCore;
using ProductModule.Infrastructure.Persistence;

namespace ProductModuleTests.IntegrationTests.Fixtures;

[TestClass]
public static class ProductAssemblyFixture
{
    private static readonly SemaphoreSlim InitLock = new(1, 1);
    private static ProductPostgreSqlFixture? _fixture;
    private static DbContextOptions<ProductDbContext>? _options;

    public static string ConnectionString => GetConnectionStringAsync().GetAwaiter().GetResult();

    public static DbContextOptions<ProductDbContext> Options => GetOptionsAsync().GetAwaiter().GetResult();

    public static async Task<string> GetConnectionStringAsync()
    {
        await GetOptionsAsync();
        return _fixture!.ConnectionString;
    }

    public static async Task<DbContextOptions<ProductDbContext>> GetOptionsAsync()
    {
        if (_options is not null)
            return _options;

        await InitLock.WaitAsync();
        try
        {
            if (_options is not null)
                return _options;

            _fixture = new ProductPostgreSqlFixture();
            await _fixture.InitializeAsync();

            var options = new DbContextOptionsBuilder<ProductDbContext>()
                .UseNpgsql(_fixture.ConnectionString)
                .Options;

            await using var db = new ProductDbContext(options);
            await db.Database.EnsureCreatedAsync();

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
