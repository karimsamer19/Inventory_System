using Ardalis.Result;
using Mediator;
using WarehouseModule.Application.DTOs.EmployeeDTOs.Requests;
using WarehouseModule.Application.DTOs.EmployeeDTOs.Responses;

namespace WarehouseModule.Application.Features.EmployeeFeatures.Commands.AssignEmployee;

public record AssignEmployeeCommand(string AssignedById, AssignEmployeeRequest DTO) : IRequest<Result<EmployeeResponse>>;
