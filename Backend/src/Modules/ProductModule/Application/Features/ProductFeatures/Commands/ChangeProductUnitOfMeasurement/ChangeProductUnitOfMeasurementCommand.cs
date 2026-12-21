using Ardalis.Result;
using Mediator;

namespace ProductModule.Application.Features.ProductFeatures.Commands.ChangeProductUnitOfMeasurement;

public record ChangeProductUnitOfMeasurementCommand(
    int ProductId,
    Guid UnitOfMeasurementId,
    string UpdatedById
) : IRequest<Result>;
