using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.DTOs.EmployeeDTOs.Responses;

namespace WarehouseModule.Application.Features.EmployeeFeatures.Commands.ExtendEmployeeAssignment;

public record ExtendEmployeeAssignmentCommand(
    Guid Id,
    DateTime NewEndAt,
    string UpdatedBy
) : IRequest<Result<EmployeeResponse>>;
