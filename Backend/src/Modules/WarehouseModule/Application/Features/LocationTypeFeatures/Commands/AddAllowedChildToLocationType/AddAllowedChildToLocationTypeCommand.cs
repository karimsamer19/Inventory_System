using System;
using Ardalis.Result;
using Mediator;

namespace WarehouseModule.Application.Features.LocationTypeFeatures.Commands.AddAllowedChildToLocationType;

public record AddAllowedChildToLocationTypeCommand(
    Guid LocationTypeId,
    Guid AllowedChildLocationTypeId,
    string UpdatedBy
) : IRequest<Result>;
