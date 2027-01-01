using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.DTOs.EmployeeDTOs.Responses;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.EmployeeRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.WarehouseRepositories;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.EmployeeFeatures.Queries.GetEmployeesByWarehouseId;

public class GetEmployeesByWarehouseIdHandler(
    IEmployeeQueryRepository employeeQueryRepository,
    IWarehouseQueryRepository warehouseQueryRepository)
    : IRequestHandler<GetEmployeesByWarehouseIdQuery, Result<ICollection<EmployeeResponse>>>
{
    public async ValueTask<Result<ICollection<EmployeeResponse>>> Handle(
        GetEmployeesByWarehouseIdQuery request,
        CancellationToken cancellationToken)
    {
        bool warehouseExists = await warehouseQueryRepository.ExistsWarehouseById(request.WarehouseId, cancellationToken);

        if (!warehouseExists)
            return EmployeeErrors.WarehouseNotFound(request.WarehouseId);

        ICollection<Employee> employees = await employeeQueryRepository.GetEmployeesByWarehouseId(
            request.WarehouseId,
            cancellationToken);

        return Result.Success(EmployeeMapper.ToEmployeeResponses(employees));
    }
}
