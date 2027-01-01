using Ardalis.Result;
using Mediator;

namespace WarehouseModule.Application.Features.EmployeeFeatures.Commands.SuspendEmployee;

public record SuspendEmployeeCommand(Guid Id, string UpdatedBy) : IRequest<Result>;
