using System;
using Microsoft.EntityFrameworkCore;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Infrastructure.Persistence;

public class WarehouseDbContext : DbContext
{
    public WarehouseDbContext(DbContextOptions<WarehouseDbContext> options) : base(options)
    {

    }
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<WarehouseEmployee> Employees => Set<WarehouseEmployee>();
    public DbSet<WarehouseLocation> Locations => Set<WarehouseLocation>();
    public DbSet<WarehousePosition> Positions => Set<WarehousePosition>();
    public DbSet<LocationType> LocationTypes => Set<LocationType>();
    public DbSet<LocationTypeRule> LocationTypeRules => Set<LocationTypeRule>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasPostgresExtension("citext");
        modelBuilder.HasSequence<long>("warehouse_code_seq").StartsAt(1);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(WarehouseDbContext).Assembly);
    }
}
