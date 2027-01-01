using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.Common.Errors;
using WarehouseModule.Application.Common.Mappings;
using WarehouseModule.Application.DTOs.EmployeeDTOs.Requests;
using WarehouseModule.Application.DTOs.EmployeeDTOs.Responses;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.EmployeeRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.PositionRepositories;
using WarehouseModule.Application.Interfaces.Persistence.Repositories.WarehouseRepositories;
using WarehouseModule.Application.Interfaces.Persistence.UnitOfWork;
using WarehouseModule.Domain.Entities;

namespace WarehouseModule.Application.Features.EmployeeFeatures.Commands.AssignEmployee;

public class AssignEmployeeHandler(
    IEmployeeCommandRepository employeeCommandRepository,
    IEmployeeQueryRepository employeeQueryRepository,
    IWarehouseQueryRepository warehouseQueryRepository,
    IPositionQueryRepository positionQueryRepository,
    ICommitChanges commitChanges)
    : IRequestHandler<AssignEmployeeCommand, Result<EmployeeResponse>>
{
    public async ValueTask<Result<EmployeeResponse>> Handle(
        AssignEmployeeCommand request,
        CancellationToken cancellationToken)
    {
        AssignEmployeeRequest dto = request.DTO;
        string normalizedUserId = dto.UserId.Trim();

        Warehouse? warehouse = await warehouseQueryRepository.FindWarehouseById(dto.WarehouseId, cancellationToken);
        if (warehouse is null)
            return EmployeeErrors.WarehouseNotFound(dto.WarehouseId);

        if (warehouse.IsArchived())
            return EmployeeErrors.WarehouseArchived(dto.WarehouseId);

        Position? position = await positionQueryRepository.FindPositionById(dto.WarehousePositionId, cancellationToken);
        if (position is null)
            return EmployeeErrors.PositionNotFound(dto.WarehousePositionId);

        if (!position.IsActive())
            return EmployeeErrors.PositionNotActive(dto.WarehousePositionId);

        bool alreadyAssigned = await employeeQueryRepository.ExistsActiveAssignmentAsync(
            normalizedUserId,
            dto.WarehouseId,
            cancellationToken);

        if (alreadyAssigned)
            return EmployeeErrors.EmployeeAlreadyAssignedToWarehouse(normalizedUserId, dto.WarehouseId);

        Employee employee = EmployeeMapper.ToEmployee(dto, request.AssignedById);

        await employeeCommandRepository.AddAsync(employee, cancellationToken);
        await commitChanges.SaveChangesAsync(cancellationToken);

        return Result.Created(EmployeeMapper.ToEmployeeResponse(employee));
    }
}
