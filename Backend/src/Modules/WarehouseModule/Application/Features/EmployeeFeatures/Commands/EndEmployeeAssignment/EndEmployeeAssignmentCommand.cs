using Ardalis.Result;
using Mediator;

namespace WarehouseModule.Application.Features.EmployeeFeatures.Commands.EndEmployeeAssignment;

public record EndEmployeeAssignmentCommand(Guid Id, string EndedById) : IRequest<Result>;
