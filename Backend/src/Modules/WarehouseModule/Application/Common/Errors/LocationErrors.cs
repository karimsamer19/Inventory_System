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
}
