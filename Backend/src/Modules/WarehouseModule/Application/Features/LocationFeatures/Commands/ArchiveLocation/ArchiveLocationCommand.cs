using Ardalis.Result;
using Mediator;

namespace WarehouseModule.Application.Features.LocationFeatures.Commands.ArchiveLocation;

public record ArchiveLocationCommand(Guid Id, string UpdatedBy) : IRequest<Result>;
