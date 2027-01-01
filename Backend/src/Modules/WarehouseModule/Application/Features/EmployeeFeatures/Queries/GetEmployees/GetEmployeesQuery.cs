using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.DTOs.EmployeeDTOs.Responses;

namespace WarehouseModule.Application.Features.EmployeeFeatures.Queries.GetEmployees;

public record GetEmployeesQuery() : IRequest<Result<ICollection<EmployeeResponse>>>;
