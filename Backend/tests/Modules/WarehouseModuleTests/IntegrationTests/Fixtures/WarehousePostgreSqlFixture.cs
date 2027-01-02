using Testcontainers.PostgreSql;

namespace WarehouseModuleTests.IntegrationTests.Fixtures;

public sealed class WarehousePostgreSqlFixture : IAsyncDisposable
{
    private readonly PostgreSqlContainer _container;

    public string ConnectionString => _container.GetConnectionString();

    public WarehousePostgreSqlFixture()
    {
        _container = new PostgreSqlBuilder("postgres:17-alpine")
            .WithDatabase("warehouse_integration_test")
            .WithUsername("test_user")
            .WithPassword("test_password")
            .Build();
    }

    public async Task InitializeAsync()
    {
        await _container.StartAsync();
    }

    public async ValueTask DisposeAsync()
    {
        await _container.DisposeAsync();
    }
}
