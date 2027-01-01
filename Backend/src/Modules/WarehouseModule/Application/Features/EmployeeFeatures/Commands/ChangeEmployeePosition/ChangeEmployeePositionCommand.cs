using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.DTOs.EmployeeDTOs.Responses;

namespace WarehouseModule.Application.Features.EmployeeFeatures.Commands.ChangeEmployeePosition;

public record ChangeEmployeePositionCommand(
    Guid Id,
    Guid NewWarehousePositionId,
    string UpdatedBy
) : IRequest<Result<EmployeeResponse>>;
