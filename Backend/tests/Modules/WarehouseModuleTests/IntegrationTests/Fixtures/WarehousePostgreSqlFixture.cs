using Npgsql;
using Testcontainers.PostgreSql;

namespace WarehouseModuleTests.IntegrationTests.Fixtures;

public sealed class WarehousePostgreSqlFixture : IAsyncDisposable
{
    private PostgreSqlContainer? _container;
    private string? _adminConnectionString;
    private string? _databaseName;

    public string ConnectionString { get; private set; } = string.Empty;

    public async Task InitializeAsync()
    {
        if (string.Equals(Environment.GetEnvironmentVariable("USE_TESTCONTAINERS"), "true", StringComparison.OrdinalIgnoreCase))
        {
            _container = new PostgreSqlBuilder("postgres:17-alpine")
                .WithDatabase("warehouse_integration_test")
                .WithUsername("test_user")
                .WithPassword("test_password")
                .Build();

            await _container.StartAsync();
            ConnectionString = _container.GetConnectionString();
            return;
        }

        var settings = LoadLocalPostgresSettings();
        _databaseName = $"warehouse_test_{Guid.NewGuid():N}";

        var adminBuilder = new NpgsqlConnectionStringBuilder
        {
            Host = settings.Host,
            Port = settings.Port,
            Database = "postgres",
            Username = settings.User,
            Password = settings.Password
        };
        _adminConnectionString = adminBuilder.ConnectionString;

        await using var conn = new NpgsqlConnection(_adminConnectionString);
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand($"CREATE DATABASE \"{_databaseName}\";", conn);
        await cmd.ExecuteNonQueryAsync();

        var testBuilder = new NpgsqlConnectionStringBuilder(adminBuilder.ConnectionString)
        {
            Database = _databaseName
        };
        ConnectionString = testBuilder.ConnectionString;
    }

    public async ValueTask DisposeAsync()
    {
        if (_container is not null)
        {
            await _container.DisposeAsync();
            _container = null;
            return;
        }

        if (_adminConnectionString is not null && _databaseName is not null)
        {
            NpgsqlConnection.ClearAllPools();
            await using var conn = new NpgsqlConnection(_adminConnectionString);
            await conn.OpenAsync();
            await using var terminate = new NpgsqlCommand(
                $"SELECT pg_terminate_backend(pid) FROM pg_stat_activity WHERE datname = '{_databaseName}' AND pid <> pg_backend_pid();",
                conn);
            await terminate.ExecuteNonQueryAsync();

            await using var drop = new NpgsqlCommand($"DROP DATABASE IF EXISTS \"{_databaseName}\";", conn);
            await drop.ExecuteNonQueryAsync();
            _databaseName = null;
        }
    }

    private static (string Host, int Port, string User, string Password) LoadLocalPostgresSettings()
    {
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            var envFile = Path.Combine(dir.FullName, ".env");
            if (File.Exists(envFile))
            {
                foreach (var rawLine in File.ReadAllLines(envFile))
                {
                    var line = rawLine.Trim();
                    if (string.IsNullOrEmpty(line) || line.StartsWith('#'))
                        continue;
                    var idx = line.IndexOf('=');
                    if (idx <= 0)
                        continue;
                    values[line[..idx].Trim()] = line[(idx + 1)..].Trim();
                }
                break;
            }
            dir = dir.Parent;
        }

        string Get(string key, string fallback) =>
            Environment.GetEnvironmentVariable(key)
            ?? (values.TryGetValue(key, out var val) ? val : fallback);

        return (
            Get("DB_HOST", "localhost"),
            int.Parse(Get("DB_PORT", "5433")),
            Get("DB_USER", "postgres"),
            Get("DB_PASSWORD", "postgres")
        );
    }
}
