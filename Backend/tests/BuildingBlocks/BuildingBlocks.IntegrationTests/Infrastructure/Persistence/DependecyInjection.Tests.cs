using BuildingBlocks.Infrastructure.Configrations;
namespace Inventory.Tests.BuildingBlocks.IntegrationTests.Infrastructure.Persistence;

[TestClass]
public class DependecyInjectionTests
{

    [TestMethod]
    public void TestLoadEnvVariablesIsNotNullOrEmpty()
    {
        EnvironmentConfiguration.LoadEnvVariables();
        // Act
        var dbHost = Environment.GetEnvironmentVariable("DB_HOST");
        var dbPort = Environment.GetEnvironmentVariable("DB_PORT");
        var dbName = Environment.GetEnvironmentVariable("DB_NAME");
        var databaseUser = Environment.GetEnvironmentVariable("DB_USER");
        var databasePassword = Environment.GetEnvironmentVariable("DB_PASSWORD");

        // Assert
        Assert.IsFalse(string.IsNullOrWhiteSpace(dbHost));
        Assert.IsFalse(string.IsNullOrWhiteSpace(dbPort));
        Assert.IsFalse(string.IsNullOrWhiteSpace(dbName));
        Assert.IsFalse(string.IsNullOrWhiteSpace(databaseUser));
        Assert.IsFalse(string.IsNullOrWhiteSpace(databasePassword));
    }
}
