using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using UserModule.Infrastructure;
using UserModule.Infrastructure.Persistence;
using BuildingBlocks.Infrastructure.Configrations;


namespace Tests.Modules.UserModule.IntegrationTests.Infrastructure;

[TestClass]
public class TestAddUserService
{
    [TestMethod]
    public void AddUserInfrastructure_ShouldRegisterUserDbContext()
    {
        // Arrange
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["DB_HOST"] = "localhost",
                ["DB_PORT"] = "5432",
                ["DB_NAME"] = "TestDb",
                ["DB_USER"] = "test",
                ["DB_PASSWORD"] = "test"
            })
            .Build();

        var connectionString =
            EnvironmentConfiguration.GetConnectionDbString(configuration);

        var services = new ServiceCollection();

        // Act
        services.AddUserInfrastructure(configuration);

        using var serviceProvider = services.BuildServiceProvider();
        using var scope = serviceProvider.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<UserDbContext>();

        // Assert
        Assert.IsNotNull(dbContext);

        Assert.AreEqual(
            "Npgsql.EntityFrameworkCore.PostgreSQL",
            dbContext.Database.ProviderName
        );

        Assert.AreEqual(
            connectionString,
            dbContext.Database.GetConnectionString()
        );
    }
}