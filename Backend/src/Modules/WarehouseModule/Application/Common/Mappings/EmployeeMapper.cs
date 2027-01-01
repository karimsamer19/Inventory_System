using WarehouseModule.Application.DTOs.EmployeeDTOs.Requests;
using WarehouseModule.Application.DTOs.EmployeeDTOs.Responses;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Common.Mappings;

public static class EmployeeMapper
{
    public static Employee ToEmployee(AssignEmployeeRequest request, string assignedById)
    {
        return new(
            request.UserId,
            request.WarehouseId,
            request.WarehousePositionId,
            assignedById,
            request.EndAt
        );
    }

    public static EmployeeResponse ToEmployeeResponse(Employee employee)
    {
        return new(
            employee.Id,
            employee.UserId,
            employee.WarehouseId,
            employee.WarehousePositionId,
            employee.Position?.Name,
            employee.Status.ToString(),
            employee.AssignedAt,
            employee.EndAt
        );
    }

    public static ICollection<EmployeeResponse> ToEmployeeResponses(ICollection<Employee> employees)
    {
        return [.. employees.Select(ToEmployeeResponse)];
    }

    public static EmployeeDetailsResponse ToEmployeeDetailsResponse(Employee employee)
    {
        return new(
            employee.Id,
            employee.UserId,
            employee.WarehouseId,
            employee.WarehousePositionId,
            employee.Position?.Name,
            employee.Status.ToString(),
            employee.AssignedAt,
            employee.AssignedById,
            employee.EndAt,
            employee.UpdatedAt,
            employee.UpdatedBy
        );
    }

    public static ICollection<EmployeeDetailsResponse> ToEmployeeDetailsResponses(ICollection<Employee> employees)
    {
        return [.. employees.Select(ToEmployeeDetailsResponse)];
    }
}
