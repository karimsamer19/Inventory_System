using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.DTOs.EmployeeDTOs.Responses;

namespace WarehouseModule.Application.Features.EmployeeFeatures.Queries.GetEmployeesByPositionId;

public record GetEmployeesByPositionIdQuery(Guid PositionId) : IRequest<Result<ICollection<EmployeeResponse>>>;
