using Ardalis.Result;
using Mediator;

namespace WarehouseModule.Application.Features.EmployeeFeatures.Commands.ReactivateEmployee;

public record ReactivateEmployeeCommand(Guid Id, string UpdatedBy) : IRequest<Result>;
