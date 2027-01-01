using Ardalis.Result;
using Mediator;

namespace WarehouseModule.Application.Features.WarehouseFeatures.Commands.ActivateWarehouse;

public record ActivateWarehouseCommand(Guid Id, string UpdatedBy) : IRequest<Result>;
