using Microsoft.EntityFrameworkCore.Design;
using BuildingBlocks.Infrastructure.Configrations;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;

namespace WarehouseModule.Infrastructure.Persistence;

public class WarehouseDbContextFactory : IDesignTimeDbContextFactory<WarehouseDbContext>
{
    public WarehouseDbContext CreateDbContext(string[] args)
    {
        EnvironmentConfiguration.LoadEnvVariables();
        IConfiguration configuration = new ConfigurationBuilder()
            .AddEnvironmentVariables()
            .Build();
        string connectionString = EnvironmentConfiguration.GetConnectionDbString(configuration);

        var optionsBuilder = new DbContextOptionsBuilder<WarehouseDbContext>();
        optionsBuilder.UseNpgsql(connectionString);

        return new WarehouseDbContext(optionsBuilder.Options);
    }
}
