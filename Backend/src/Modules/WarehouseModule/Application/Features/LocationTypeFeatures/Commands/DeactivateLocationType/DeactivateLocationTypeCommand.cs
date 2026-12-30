using Ardalis.Result;
using Mediator;

namespace WarehouseModule.Application.Features.LocationTypeFeatures.Commands.DeactivateLocationType;

public record DeactivateLocationTypeCommand(Guid LocationTypeId, string DeactivatedBy) : IRequest<Result>;