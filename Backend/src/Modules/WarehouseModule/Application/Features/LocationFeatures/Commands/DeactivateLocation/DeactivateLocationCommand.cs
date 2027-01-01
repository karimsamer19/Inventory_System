using Ardalis.Result;
using Mediator;

namespace WarehouseModule.Application.Features.LocationFeatures.Commands.DeactivateLocation;

public record DeactivateLocationCommand(Guid Id, string UpdatedBy) : IRequest<Result>;
