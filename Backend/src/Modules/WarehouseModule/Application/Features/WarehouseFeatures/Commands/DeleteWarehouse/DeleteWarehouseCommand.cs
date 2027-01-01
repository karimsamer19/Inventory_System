using Ardalis.Result;
using Mediator;

namespace WarehouseModule.Application.Features.WarehouseFeatures.Commands.DeleteWarehouse;

public record DeleteWarehouseCommand(Guid Id) : IRequest<Result>;
