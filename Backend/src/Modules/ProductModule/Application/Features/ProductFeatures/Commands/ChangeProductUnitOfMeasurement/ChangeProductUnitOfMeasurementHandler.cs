using Ardalis.Result;
using Mediator;
using ProductModule.Application.Interfaces.Persistence.Repositories.ProductRepositories;
using ProductModule.Application.Interfaces.Persistence.Repositories.UnitOfMeasurementRepositories;
using ProductModule.Application.Interfaces.Persistence.UnitOfWork;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Features.ProductFeatures.Commands.ChangeProductUnitOfMeasurement;

public class ChangeProductUnitOfMeasurementHandler(
    ICommitChanges commitChanges,
    IProductRepository productRepository,
    IUnitOfMeasurementRepository unitOfMeasurementRepository
) : IRequestHandler<ChangeProductUnitOfMeasurementCommand, Result>
{
    public async ValueTask<Result> Handle(
        ChangeProductUnitOfMeasurementCommand request,
        CancellationToken cancellationToken)
    {
        // Find Product
        Product? product = await productRepository.FindProductByIdAsync(request.ProductId, cancellationToken);
        if (product == null)
            return Result.NotFound($"Product with Id: {request.ProductId} is not found");

        // Validate Target Unit of Measurement
        UnitOfMeasurement? unit = await unitOfMeasurementRepository.FindByIdAsync(request.UnitOfMeasurementId, cancellationToken);
        if (unit == null)
            return Result.NotFound($"Unit of measurement with Id: {request.UnitOfMeasurementId} is not found");

        // Change Unit of Measurement
        product.ChangeUnitOfMeasurement(request.UnitOfMeasurementId, request.UpdatedById);

        // Save Changes
        await commitChanges.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
