using Ardalis.Result;
using Mediator;
using ProductModule.Application.Interfaces.Persistence.Repositories.ProductRepositories;
using ProductModule.Application.Interfaces.Persistence.UnitOfWork;
using ProductModule.Domain.Entities;
using ProductModule.Domain.Enums;

namespace ProductModule.Application.Features.ProductFeatures.Commands.RemoveProduct;

public class RemoveProductHandler(
    IProductRepository productRepository,
    IProductCommandRepository productCommandRepository,
    ICommitChanges commitChanges
) : IRequestHandler<RemoveProductCommand, Result>
{
    public async ValueTask<Result> Handle(
        RemoveProductCommand request,
        CancellationToken cancellationToken)
    {
        // Find Product
        Product? product = await productRepository.FindProductByIdAsync(request.ProductId, cancellationToken);
        if (product == null)
            return Result.NotFound($"Product with Id: {request.ProductId} is not found");

        // Check if Product is Active
        if (product.Status == ProductStatus.Active)
            return Result.Conflict("Product is Active", "You cannot remove active product");

        // Remove From Database
        productCommandRepository.Remove(product);

        // Save Changes
        await commitChanges.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
