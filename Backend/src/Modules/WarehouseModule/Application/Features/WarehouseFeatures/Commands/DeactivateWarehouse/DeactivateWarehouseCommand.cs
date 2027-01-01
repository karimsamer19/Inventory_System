using Ardalis.Result;
using Mediator;

namespace WarehouseModule.Application.Features.WarehouseFeatures.Commands.DeactivateWarehouse;

public record DeactivateWarehouseCommand(Guid Id, string UpdatedBy) : IRequest<Result>;
