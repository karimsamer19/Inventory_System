using Ardalis.Result;
using Mediator;
using ProductModule.Application.Interfaces.Persistence.Repositories.ProductRepositories;
using ProductModule.Application.Interfaces.Persistence.UnitOfWork;
using ProductModule.Domain.Entities;
using ProductModule.Domain.Enums;

namespace ProductModule.Application.Features.ProductFeatures.Commands.ActivateProduct;

public class ActivateProductHandler(
    ICommitChanges commitChanges,
    IProductRepository productRepository
) : IRequestHandler<ActivateProductCommand, Result>
{
    public async ValueTask<Result> Handle(
        ActivateProductCommand request,
        CancellationToken cancellationToken)
    {
        // Find Product
        Product? product = await productRepository.FindProductByIdAsync(request.ProductId, cancellationToken);
        if (product == null)
            return Result.NotFound($"Product with Id: {request.ProductId} is not found");

        // Check if Product is already Active
        if (product.Status == ProductStatus.Active)
            return Result.Success();

        // Check if Product is Archived
        if (product.Status == ProductStatus.Archived)
            return Result.Conflict("Product is Archived", "Restore the product before activating it.");

        // Activate Product
        product.Activate(request.UpdatedById);

        // Save Changes
        await commitChanges.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
