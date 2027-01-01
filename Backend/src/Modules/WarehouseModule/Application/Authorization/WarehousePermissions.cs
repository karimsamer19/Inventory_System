using BuildingBlocks.Application.Authorization;

namespace WarehouseModule.Application.Authorization;

public static class WarehousePermissions
{
    public const string WarehousesView = "warehouse.view";
    public const string WarehousesCreate = "warehouse.create";
    public const string WarehousesUpdate = "warehouse.update";
    public const string WarehousesDelete = "warehouse.delete";

    public const string LocationsView = "location.view";
    public const string LocationsCreate = "location.create";
    public const string LocationsUpdate = "location.update";
    public const string LocationsDelete = "location.delete";

    public const string LocationTypesView = "location_type.view";
    public const string LocationTypesCreate = "location_type.create";
    public const string LocationTypesUpdate = "location_type.update";
    public const string LocationTypesDelete = "location_type.delete";
    public const string LocationTypesManageRules = "location_type.manage_rules";

    public const string PositionsView = "position.view";
    public const string PositionsCreate = "position.create";
    public const string PositionsUpdate = "position.update";
    public const string PositionsDelete = "position.delete";

    public const string EmployeesView = "employee.view";
    public const string EmployeesCreate = "employee.create";
    public const string EmployeesUpdate = "employee.update";
    public const string EmployeesDelete = "employee.delete";

    public static IReadOnlyCollection<string> All { get; } =
    [
        WarehousesView,
        WarehousesCreate,
        WarehousesUpdate,
        WarehousesDelete,
        LocationsView,
        LocationsCreate,
        LocationsUpdate,
        LocationsDelete,
        LocationTypesView,
        LocationTypesCreate,
        LocationTypesUpdate,
        LocationTypesDelete,
        LocationTypesManageRules,
        PositionsView,
        PositionsCreate,
        PositionsUpdate,
        PositionsDelete,
        EmployeesView,
        EmployeesCreate,
        EmployeesUpdate,
        EmployeesDelete,
    ];
}

public sealed class WarehousePermissionProvider : IPermissionProvider
{
    public IReadOnlyCollection<string> Permissions => WarehousePermissions.All;
}
