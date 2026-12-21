using Ardalis.Result;
using Mediator;
namespace ProductModule.Application.Features.UnitOfMeasurementFeatures.Commands.Activate;

public record ActivateUnitOfMeasurmentCommand(Guid UnitId, string UpdatedById) : IRequest<Result>;
