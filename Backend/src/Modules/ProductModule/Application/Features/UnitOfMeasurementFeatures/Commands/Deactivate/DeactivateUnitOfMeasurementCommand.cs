using Ardalis.Result;
using Mediator;

namespace ProductModule.Application.Features.UnitOfMeasurementFeatures.Commands.Deactivate;

public record DeactivateUnitOfMeasurementCommand(Guid UnitId, string UpdatedById) : IRequest<Result>;