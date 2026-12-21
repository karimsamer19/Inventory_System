using Ardalis.Result;
using Mediator;

namespace ProductModule.Application.Features.UnitOfMeasurementFeatures.Commands.AddProductToUnit;

public record AddProductToCommand(
    int ProductId,
    Guid UnitId,
    string UpdatedBy
) : IRequest<Result>;