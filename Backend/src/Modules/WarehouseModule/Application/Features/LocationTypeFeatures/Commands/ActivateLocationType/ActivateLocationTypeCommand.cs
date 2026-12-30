using Ardalis.Result;
using Mediator;

namespace WarehouseModule.Application.Features.LocationTypeFeatures.Commands.ActivateLocationType;

public record ActivateLocationTypeCommand(Guid LocationTypeId, string ActivatedBy) : IRequest<Result>;
