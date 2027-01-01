using Ardalis.Result;

namespace WarehouseModule.Application.Common.Errors;

public static class WarehouseErrors
{
    public static Result WarehouseNotFound(Guid id) =>
        Result.NotFound($"Warehouse with Id:{id} Not Found :(");

    public static Result WarehouseNotFoundByName(string name) =>
        Result.NotFound($"Warehouse with Name:{name} Not Found :(");

    public static Result WarehouseNotFoundByCode(string code) =>
        Result.NotFound($"Warehouse with Code:{code} Not Found :(");

    public static Result WarehouseNameAlreadyExists(string name) =>
        Result.Conflict($"Warehouse with Name:{name} Already Exists");

    public static Result WarehouseCodeAlreadyExists(string code) =>
        Result.Conflict($"Warehouse with Code:{code} Already Exists");

    public static Result WarehouseArchived(Guid id) =>
        Result.Conflict($"Warehouse with Id:{id} is Archived");

    public static Result WarehouseNotArchived(Guid id) =>
        Result.Conflict($"Warehouse with Id:{id} is not Archived", "Only archived warehouses can be restored");

    public static Result WarehouseIsAlreadyActive(Guid id) =>
        Result.Conflict($"Warehouse with Id:{id} is Already Active");

    public static Result WarehouseNotActive(Guid id) =>
        Result.Conflict($"Warehouse with Id:{id} is not Active", "Only active warehouses can be deactivated");

    public static Result CannotDeactivateWarehouseWithActiveLocations(Guid id) =>
        Result.Conflict($"Warehouse with Id:{id} has active locations", "Deactivate all locations in this warehouse first");

    public static Result CannotArchiveActiveWarehouse(Guid id) =>
        Result.Conflict($"Warehouse with Id:{id} is Active", "Cannot archive an active warehouse");

    public static Result CannotArchiveWarehouseWithNonArchivedLocations(Guid id) =>
        Result.Conflict($"Warehouse with Id:{id} has non-archived locations", "Archive all locations in this warehouse first");

    public static Result CannotArchiveWarehouseWithActiveEmployees(Guid id) =>
        Result.Conflict($"Warehouse with Id:{id} has active or suspended employees", "End all employee assignments in this warehouse first");

    public static Result CannotDeleteActiveWarehouse(Guid id) =>
        Result.Conflict($"Warehouse with Id:{id} is Active", "Cannot delete an active warehouse");

    public static Result CannotDeleteInactiveWarehouse(Guid id) =>
        Result.Conflict($"Warehouse with Id:{id} is Inactive", "Cannot delete an inactive warehouse");

    public static Result CannotDeleteWarehouseWithLocations(Guid id) =>
        Result.Conflict($"Warehouse with Id:{id} has locations", "Cannot delete a warehouse that has locations");

    public static Result CannotDeleteWarehouseWithEmployees(Guid id) =>
        Result.Conflict($"Warehouse with Id:{id} has employee assignments", "Cannot delete a warehouse that has employees");
}
