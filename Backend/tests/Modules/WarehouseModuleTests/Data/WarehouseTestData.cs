using WarehouseModule.Domain.Entities;
using WarehouseModule.Domain.ValueObjects;

namespace WarehouseModuleTests.Data;

public static class WarehouseTestData
{
    public static readonly string ValidCreatorId = Guid.NewGuid().ToString();
    public static readonly string ValidUpdaterId = Guid.NewGuid().ToString();

    public const string ValidName = "Main Warehouse";
    public const string ValidCode = "wh-01";
    public const string ExpectedCode = "WH-01";

    public static Address CreateAddress(
        string street = "123 Industrial Rd",
        string city = "Cairo",
        string state = "Cairo",
        string country = "Egypt",
        string postalCode = "11511")
        => new(street, city, state, country, postalCode);

    public static Warehouse CreateWarehouse(
        string name = ValidName,
        string code = ValidCode,
        Address? address = null,
        string? createdById = null)
    {
        return new Warehouse(
            name: name,
            code: code,
            address: address ?? CreateAddress(),
            createdById: createdById ?? ValidCreatorId);
    }

    public static Warehouse CreateActiveWarehouse()
    {
        var warehouse = CreateWarehouse();
        warehouse.Activate(ValidUpdaterId);
        return warehouse;
    }

    public static Warehouse CreateArchivedWarehouse()
    {
        var warehouse = CreateWarehouse();
        warehouse.Archive(ValidUpdaterId);
        return warehouse;
    }
}
