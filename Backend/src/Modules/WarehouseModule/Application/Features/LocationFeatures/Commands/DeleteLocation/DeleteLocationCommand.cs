using Ardalis.Result;
using Mediator;

namespace WarehouseModule.Application.Features.LocationFeatures.Commands.DeleteLocation;

public record DeleteLocationCommand(Guid Id) : IRequest<Result>;
