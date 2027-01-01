using Ardalis.Result;
using Mediator;

namespace WarehouseModule.Application.Features.LocationFeatures.Commands.RestoreLocation;

public record RestoreLocationCommand(Guid Id, string UpdatedBy) : IRequest<Result>;
