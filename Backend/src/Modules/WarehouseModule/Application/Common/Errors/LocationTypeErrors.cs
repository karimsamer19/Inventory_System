using System;
using Ardalis.Result;

namespace WarehouseModule.Application.Common.Errors;

public static class LocationTypeErrors
{
    public static Result LocationTypeNotFound(Guid id) => Result.NotFound($"Location Type with Id:{id} Not Found :(");
    public static Result LocationTypeNotFound(string name) => Result.NotFound($"Location Type with Name:{name} Not Found :(");
    public static Result LocationTypeIsAlreadyExists(string name) => Result.Conflict($"Location Type with Name:{name} Already Exists");
    public static Result LocationTypeIsAlreadyActive(Guid id) => Result.Conflict($"Location Type with Id:{id} Already Active");
    public static Result LocationTypeArchived(Guid id) => Result.Conflict($"Location Type with Id:{id} is Archived");
    public static Result LocationTypeIsAlreadyInactive(Guid id) => Result.Conflict($"Location Type with Id:{id} Already Inacitve");
    public static Result CannotDeleteActiveLocationType(Guid id) =>
        Result.Conflict($"Location Type with id:{id} is active", "You cannot delete LocationType active ");
    public static Result CannotDeleteInactiveLocationType(Guid id) =>
        Result.Conflict($"Location Type with id:{id} is active", "You cannot delete LocationType inactive ");
    public static Result CannotDeleteLocationTypeHasChildren(Guid id) =>
        Result.Conflict($"Location Type with id:{id} has children", "You cannot delete LocationType has children");
    public static Result CannotDeleteLocationTypeInUse(Guid id) =>
        Result.Conflict($"Location Type with id:{id} is in use", "You cannot delete LocationType is currently using");
    public static Result CannotDeleteLocationTypeUsedAsChild(Guid id) =>
        Result.Conflict($"Location Type with id:{id} is in use as a child", "You cannot delete Location Type is used as a child");
    public static Result InvalidName() =>
        Result.Conflict("Invalid Name ");
    public static Result SameName() =>
        Result.Conflict("Same Name ");
    public static Result CannotDisableStorageWithStock(Guid id) =>
        Result.Conflict($"Location type with ID: {id} has stock", "Cannot disable storage with stock");
    public static Result LocationTypeNotDraft(Guid id) =>
        Result.Conflict($"Location Type with ID: {id} is not in draft state", "Cannot deactivate location type that is not in draft state");

    public static Result LocationIsActive(Guid id) =>
        Result.Conflict($"Location Type with ID: {id} is active", "Cannot Archive a location type that is active state");

    public static Result CannotAddSelfAsAllowedChild(Guid id) =>
        Result.Conflict($"Location Type with ID: {id} cannot add itself as an allowed child", "Cannot add self as allowed child");

    public static Result CannotAddDescendantAsAllowedChild(Guid parentId, Guid childId) =>
        Result.Conflict($"Location Type with ID: {parentId} cannot add its descendant with ID: {childId} as an allowed child", "Cannot add descendant as allowed child");
    public static Result AllowedChildAlreadyExists(Guid childId) =>
        Result.Conflict($"Allowed Child with ID: {childId} already exists", "Cannot add allowed child that already exists");
    public static Result AllowedChildInUse(Guid childId) =>
        Result.Conflict($"Allowed Child with ID: {childId} is in use", "Cannot remove allowed child that is currently in use");
    public static Result AllowedChildNotFound(Guid childId) =>
        Result.NotFound($"Allowed Child with ID: {childId} Not Found :(");
}
