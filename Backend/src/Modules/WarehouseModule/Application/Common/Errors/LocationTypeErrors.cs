using System;
using Ardalis.Result;

namespace WarehouseModule.Application.Common.Errors;

public static class LocationTypeErrors
{
    public static Result LocationTypeNotFound(Guid id) => Result.NotFound($"LocationType with Id:{id} Not Found :(");
    public static Result LocationTypeNotFound(string name) => Result.NotFound($"LocationType with Name:{name} Not Found :(");
    public static Result LocationTypeIsAlreadyExists(string name) => Result.Conflict($"LocationType with Name:{name} Already Exists");
    public static Result LocationTypeIsAlreadyActive(Guid id) => Result.Conflict($"LocationType with Id:{id} Already Active");
    public static Result LocationTypeIsAlreadyInactive(Guid id) => Result.Conflict($"LocationType with Id:{id} Already Inacitve");
    public static Result CannotDeleteActiveLocationType(Guid id) =>
        Result.Conflict($"LocationType with id:{id} is active", "You cannot delete LocationType active ");
}
