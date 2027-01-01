using Ardalis.Result;
using Mediator;

namespace WarehouseModule.Application.Features.EmployeeFeatures.Commands.DeleteEmployee;

public record DeleteEmployeeCommand(Guid Id) : IRequest<Result>;
