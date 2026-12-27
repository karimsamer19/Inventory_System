using Ardalis.Result;
using Mediator;
using ProductModule.Application.Interfaces.Persistence.Repositories.ProductRepositories;
using ProductModule.Application.Interfaces.Persistence.UnitOfWork;
using ProductModule.Domain.Entities;
using ProductModule.Domain.Enums;

namespace ProductModule.Application.Features.ProductFeatures.Commands.DeactivateProduct;

public class DeactivateProductHandler(
    ICommitChanges commitChanges,
    IProductRepository productRepository
) : IRequestHandler<DeactivateProductCommand, Result>
{
    public async ValueTask<Result> Handle(
        DeactivateProductCommand request,
        CancellationToken cancellationToken)
    {
        // Find Product
        Product? product = await productRepository.FindProductByIdAsync(request.ProductId, cancellationToken);
        if (product == null)
            return Result.NotFound($"Product with Id: {request.ProductId} is not found");

        // Check if Product is already Inactive
        if (product.Status == ProductStatus.Inactive)
            return Result.Success();

        // Deactivate Product
        product.Deactivate(request.UpdatedById);

        // Save Changes
        await commitChanges.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
