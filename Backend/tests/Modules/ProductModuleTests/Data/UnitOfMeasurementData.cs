using ProductModule.Domain.Entities;

namespace ProductModuleTests.Data;

public static class UnitOfMeasurementTestData
{
    public static readonly string ValidCreatorId = Guid.NewGuid().ToString();
    public static readonly string ValidUpdaterId = Guid.NewGuid().ToString();

    public const string ValidName = "Kilogram";
    public const string ValidSymbol = "kg";
    public const string ValidDescription = "Unit of weight";

    public static UnitOfMeasurement CreateUnit(
        string name = ValidName,
        string symbol = ValidSymbol,
        string? description = ValidDescription,
        string? createdById = null)
    {
        return new UnitOfMeasurement(name, symbol, description, createdById ?? ValidCreatorId);
    }

    public static UnitOfMeasurement CreateActiveUnit()
    {
        var unit = CreateUnit();
        unit.Activate(ValidUpdaterId);
        return unit;
    }
}