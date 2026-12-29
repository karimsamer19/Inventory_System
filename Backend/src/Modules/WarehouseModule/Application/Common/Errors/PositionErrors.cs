using Ardalis.Result;

namespace WarehouseModule.Application.Common.Errors;

public static class PositionErrors
{
    public static Result PositionNotFound(Guid id) => Result.NotFound($"Position with Id:{id} Not Found :(");
    public static Result PositionNotFound(string name) => Result.NotFound($"Position with Name:{name} Not Found :(");
    public static Result PositionIsAlreadyExists(string name) => Result.Conflict($"Position with Name:{name} Already Exists");
    public static Result PositionIsAlreadyActive(Guid id) => Result.Conflict($"Position with Id:{id} Already Active");
    public static Result PositionIsAlreadyInactive(Guid id) => Result.Conflict($"Position with Id:{id} Already Inacitve");
    public static Result CannotDeleteActivePosition(Guid id) =>
        Result.Conflict($"Position with id:{id} is active", "You cannot delete position active ");
}
