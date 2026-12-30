using Ardalis.Result;
using Mediator;
namespace WarehouseModule.Application.Features.LocationTypeFeatures.Commands.DeleteLocationType;

public record DeleteLocationTypeCommand(Guid Id) : IRequest<Result>;