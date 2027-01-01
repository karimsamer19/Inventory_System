using Ardalis.Result;
using Mediator;

namespace WarehouseModule.Application.Features.LocationFeatures.Commands.ActivateLocation;

public record ActivateLocationCommand(Guid Id, string UpdatedBy) : IRequest<Result>;
