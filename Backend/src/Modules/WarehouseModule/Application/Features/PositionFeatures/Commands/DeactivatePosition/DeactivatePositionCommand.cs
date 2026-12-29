using System;
using Ardalis.Result;
using Mediator;

namespace WarehouseModule.Application.Features.PositionFeatures.Commands.DeactivatePosition;

public record DeactivatePositionCommand(Guid PositionId , string UpdatedById): IRequest<Result>;