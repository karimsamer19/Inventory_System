using Ardalis.Result;
using Mediator;

namespace WarehouseModule.Application.Features.PositionFeatures.Commands.UpdatePositionName;

public record UpdatePositionNameCommand(Guid PositionId, string UpdatedById, string Name) : IRequest<Result>;
