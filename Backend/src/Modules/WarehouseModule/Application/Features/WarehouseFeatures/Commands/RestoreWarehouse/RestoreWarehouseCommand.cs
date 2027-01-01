using Ardalis.Result;
using Mediator;

namespace WarehouseModule.Application.Features.WarehouseFeatures.Commands.RestoreWarehouse;

public record RestoreWarehouseCommand(Guid Id, string UpdatedBy) : IRequest<Result>;
