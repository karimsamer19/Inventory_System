using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.DTOs.EmployeeDTOs.Responses;

namespace WarehouseModule.Application.Features.EmployeeFeatures.Queries.GetEmployeeByUserId;

public record GetEmployeeByUserIdQuery(string UserId) : IRequest<Result<EmployeeDetailsResponse>>;
