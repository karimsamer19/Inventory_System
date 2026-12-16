using Ardalis.Result;
using Mediator;

namespace ProductModule.Application.Features.UnitOfMeasurementFeatures.Commands.RemoveUnit;

public record RemoveUnitOfMeasurementCommand(Guid UnitId, Guid UserId) : IRequest<Result>;