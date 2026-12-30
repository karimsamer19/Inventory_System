using Ardalis.Result;
using Mediator;

namespace WarehouseModule.Application.Features.LocationTypeFeatures.Commands.ArchiveLocationType;

public record ArchiveLocationTypeCommand(Guid LocationTypeId, string ArchivedBy) : IRequest<Result>;