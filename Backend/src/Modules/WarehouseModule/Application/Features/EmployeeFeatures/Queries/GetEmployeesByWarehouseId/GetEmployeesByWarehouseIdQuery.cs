using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.DTOs.EmployeeDTOs.Responses;

namespace WarehouseModule.Application.Features.EmployeeFeatures.Queries.GetEmployeesByWarehouseId;

public record GetEmployeesByWarehouseIdQuery(Guid WarehouseId) : IRequest<Result<ICollection<EmployeeResponse>>>;
