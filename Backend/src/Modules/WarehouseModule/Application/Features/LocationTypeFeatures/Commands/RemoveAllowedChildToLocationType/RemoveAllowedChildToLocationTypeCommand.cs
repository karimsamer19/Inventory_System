using System;
using Ardalis.Result;
using Mediator;

namespace WarehouseModule.Application.Features.LocationTypeFeatures.Commands.RemoveAllowedChildToLocationType;

public record RemoveAllowedChildToLocationTypeCommand(
    Guid LocationTypeId,
    Guid AllowedChildLocationTypeId,
    string UpdatedBy
) : IRequest<Result>;
