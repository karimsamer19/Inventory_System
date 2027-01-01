using Ardalis.Result;
using Mediator;

namespace WarehouseModule.Application.Features.WarehouseFeatures.Commands.ArchiveWarehouse;

public record ArchiveWarehouseCommand(Guid Id, string UpdatedBy) : IRequest<Result>;
