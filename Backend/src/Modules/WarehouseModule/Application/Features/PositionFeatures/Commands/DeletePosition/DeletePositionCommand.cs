using Ardalis.Result;
using Mediator;

namespace WarehouseModule.Application.Features.PositionFeatures.Commands.DeletePosition;

public record DeletePositionCommand(Guid PositionId) : IRequest<Result>;
