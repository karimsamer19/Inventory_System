using Microsoft.Extensions.Configuration;

namespace BuildingBlocks.Infrastructure.Configrations;

public static class EnvironmentConfiguration
{
    public static void LoadEnvVariables()
    {
        var projectRoot = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "../../../../../")
        );
        var envPath = Path.Combine(projectRoot, ".env");
        
        if (File.Exists(envPath))
            DotNetEnv.Env.Load(envPath);
    }

    public static string GetConnectionDbString(IConfiguration configuration)
    {
        var dbHost = configuration["DB_HOST"];
        var dbPort = configuration["DB_PORT"];
        var dbName = configuration["DB_NAME"];
        var dbUser = configuration["DB_USER"];
        var dbPassword = configuration["DB_PASSWORD"];

        if (string.IsNullOrWhiteSpace(dbHost) ||
            string.IsNullOrWhiteSpace(dbPort) ||
            string.IsNullOrWhiteSpace(dbName) ||
            string.IsNullOrWhiteSpace(dbUser) ||
            string.IsNullOrWhiteSpace(dbPassword))
        {
            throw new InvalidOperationException(
                "One or more database environment variables are missing."
            );
        }

        return $"Host={dbHost};Port={dbPort};Database={dbName};Username={dbUser};Password={dbPassword}";
    }
}