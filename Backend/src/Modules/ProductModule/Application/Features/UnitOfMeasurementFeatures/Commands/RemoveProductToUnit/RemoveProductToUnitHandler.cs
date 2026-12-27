using System;
using Ardalis.Result;
using Mediator;
using ProductModule.Application.Interfaces.Persistence.Repositories.ProductRepositories;
using ProductModule.Application.Interfaces.Persistence.Repositories.UnitOfMeasurementRepositories;
using ProductModule.Application.Interfaces.Persistence.UnitOfWork;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Features.UnitOfMeasurementFeatures.Commands.RemoveProductToUnit;

public class RemoveProductToUnitHandler(
    IUnitOfMeasurementRepository unitOfMeasurementRepository,
    IProductRepository productRepository,
    ICommitChanges commitChanges
) : IRequestHandler<RemoveProductToUnitCommand, Result>
{
    public async ValueTask<Result> Handle(RemoveProductToUnitCommand request, CancellationToken cancellationToken)
    {
        // Find Product
        Product? product = await productRepository.FindProductByIdAsync(request.ProductId, cancellationToken);
        if (product == null)
            return Result.NotFound($"The Product with id: {request.ProductId} is not found");

        // Find unit
        UnitOfMeasurement? unit = await unitOfMeasurementRepository.FindByIdAsync(request.UnitId, cancellationToken);

        if (unit == null)
            return Result.NotFound($"The Unit Of Measurement with id: {request.UnitId} is not found");

        // Remove Product to unit
        unit.RemoveProduct(product, request.UpdatedBy);

        // Save Changes
        await commitChanges.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
