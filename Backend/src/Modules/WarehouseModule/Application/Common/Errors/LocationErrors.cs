using Ardalis.Result;

namespace WarehouseModule.Application.Common.Errors;

public static class LocationErrors
{
    public static Result LocationNotFound(Guid id) =>
        Result.NotFound($"Location with Id:{id} Not Found :(");

    public static Result LocationNotFoundByName(string name) =>
        Result.NotFound($"Location with Name:{name} Not Found :(");

    public static Result LocationNotFoundByCode(string code) =>
        Result.NotFound($"Location with Code:{code} Not Found :(");

    public static Result ParentLocationNotFound(Guid parentLocationId) =>
        Result.NotFound($"Parent Location with Id:{parentLocationId} Not Found :(");

    public static Result WarehouseNotFound(Guid warehouseId) =>
        Result.NotFound($"Warehouse with Id:{warehouseId} Not Found :(");

    public static Result LocationTypeNotFound(Guid locationTypeId) =>
        Result.NotFound($"Location Type with Id:{locationTypeId} Not Found :(");

    public static Result LocationNameAlreadyExists(string name) =>
        Result.Conflict($"Location with Name:{name} Already Exists");

    public static Result LocationCodeAlreadyExists(string code) =>
        Result.Conflict($"Location with Code:{code} Already Exists");

    public static Result LocationArchived(Guid id) =>
        Result.Conflict($"Location with Id:{id} is Archived");

    public static Result LocationNotArchived(Guid id) =>
        Result.Conflict($"Location with Id:{id} is not Archived", "Only archived locations can be restored");

    public static Result LocationIsAlreadyActive(Guid id) =>
        Result.Conflict($"Location with Id:{id} is Already Active");

    public static Result LocationNotActive(Guid id) =>
        Result.Conflict($"Location with Id:{id} is not Active", "Only active locations can be deactivated");

    public static Result WarehouseArchived(Guid warehouseId) =>
        Result.Conflict($"Warehouse with Id:{warehouseId} is Archived", "Cannot create location in an archived warehouse");

    public static Result WarehouseNotActive(Guid warehouseId) =>
        Result.Conflict($"Warehouse with Id:{warehouseId} is not Active", "Only locations in active warehouses can be activated");

    public static Result LocationTypeNotActive(Guid locationTypeId) =>
        Result.Conflict($"Location Type with Id:{locationTypeId} is not Active", "Location Type must be active");

    public static Result ParentLocationArchived(Guid parentLocationId) =>
        Result.Conflict($"Parent Location with Id:{parentLocationId} is Archived", "Cannot use an archived location as parent");

    public static Result ParentLocationNotActive(Guid parentLocationId) =>
        Result.Conflict($"Parent Location with Id:{parentLocationId} is not Active", "Parent location must be active before activating child");

    public static Result ParentLocationDifferentWarehouse(Guid parentLocationId, Guid warehouseId) =>
        Result.Conflict($"Parent Location with Id:{parentLocationId} does not belong to Warehouse:{warehouseId}", "Parent and child locations must belong to the same warehouse");

    public static Result LocationTypeNotAllowedAsChild(Guid parentTypeId, Guid childTypeId) =>
        Result.Conflict($"Location Type:{childTypeId} is not allowed as a child of Location Type:{parentTypeId}", "Location type hierarchy rule violated");

    public static Result CannotSetSelfAsParent(Guid id) =>
        Result.Conflict($"Location with Id:{id} cannot be its own parent");

    public static Result CannotSetDescendantAsParent(Guid locationId, Guid targetParentId) =>
        Result.Conflict($"Location:{locationId} cannot be moved under its descendant:{targetParentId}", "Circular location hierarchy is not allowed");

    public static Result NewLocationTypeDoesNotAllowExistingChildren(Guid locationId, Guid newLocationTypeId) =>
        Result.Conflict($"Location Type:{newLocationTypeId} does not allow one or more existing children of Location:{locationId}");

    public static Result CannotChangeLocationTypeWithStock(Guid locationId) =>
        Result.Conflict($"Location with Id:{locationId} currently has stock", "Cannot change to a location type that cannot store stock");

    public static Result CannotDeactivateLocationWithActiveChildren(Guid id) =>
        Result.Conflict($"Location with Id:{id} has active child locations", "Deactivate child locations first");

    public static Result CannotArchiveActiveLocation(Guid id) =>
        Result.Conflict($"Location with Id:{id} is Active", "Cannot archive an active location");

    public static Result CannotArchiveLocationWithNonArchivedChildren(Guid id) =>
        Result.Conflict($"Location with Id:{id} has non-archived child locations", "Archive child locations first");

    public static Result CannotArchiveLocationWithStock(Guid id) =>
        Result.Conflict($"Location with Id:{id} currently has stock", "Cannot archive a location that holds stock");

    public static Result CannotDeleteActiveLocation(Guid id) =>
        Result.Conflict($"Location with Id:{id} is Active", "Cannot delete an active location");

    public static Result CannotDeleteInactiveLocation(Guid id) =>
        Result.Conflict($"Location with Id:{id} is Inactive", "Cannot delete an inactive location");

    public static Result CannotDeleteLocationWithChildren(Guid id) =>
        Result.Conflict($"Location with Id:{id} has child locations", "Cannot delete a location that has children");

    public static Result CannotDeleteLocationWithStock(Guid id) =>
        Result.Conflict($"Location with Id:{id} currently has stock", "Cannot delete a location that holds stock");
}
