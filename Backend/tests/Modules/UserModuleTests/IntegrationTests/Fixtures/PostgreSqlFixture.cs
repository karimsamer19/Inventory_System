using Testcontainers.PostgreSql;

namespace UserModuleTests.IntegrationTests.Fixtures;

public sealed class PostgreSqlFixture
{

    private readonly PostgreSqlContainer _container;

    public string ConnectionString =>
        _container.GetConnectionString();

    [Obsolete]
    public PostgreSqlFixture()
    {
        _container = new PostgreSqlBuilder()
            .WithImage("postgres:17-alpine")
            .WithDatabase("user_integration_test")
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
