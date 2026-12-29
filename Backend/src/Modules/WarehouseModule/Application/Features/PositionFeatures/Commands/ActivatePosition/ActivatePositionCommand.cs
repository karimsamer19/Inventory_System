using System;
using Ardalis.Result;
using Mediator;

namespace WarehouseModule.Application.Features.PositionFeatures.Commands.ActivatePosition;

public record ActivatePositionCommand(Guid PositionId , string UpdatedById): IRequest<Result>;
