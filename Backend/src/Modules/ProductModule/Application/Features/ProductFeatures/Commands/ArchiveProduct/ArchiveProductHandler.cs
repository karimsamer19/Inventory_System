using Ardalis.Result;
using Mediator;
using ProductModule.Application.Interfaces.Persistence.Repositories.ProductRepositories;
using ProductModule.Application.Interfaces.Persistence.UnitOfWork;
using ProductModule.Domain.Entities;
using ProductModule.Domain.Enums;

namespace ProductModule.Application.Features.ProductFeatures.Commands.ArchiveProduct;

public class ArchiveProductHandler(
    ICommitChanges commitChanges,
    IProductRepository productRepository
) : IRequestHandler<ArchiveProductCommand, Result>
{
    public async ValueTask<Result> Handle(
        ArchiveProductCommand request,
        CancellationToken cancellationToken)
    {
        // Find Product
        Product? product = await productRepository.FindProductByIdAsync(request.ProductId, cancellationToken);
        if (product == null)
            return Result.NotFound($"Product with Id: {request.ProductId} is not found");

        // Check if Product is already Archived
        if (product.Status == ProductStatus.Archived)
            return Result.Success();

        // Check if Product is Active
        if (product.Status == ProductStatus.Active)
            return Result.Conflict("Product is Active", "Deactivate the product before archiving it.");

        // Archive Product
        product.Archive(request.UpdatedById);

        // Save Changes
        await commitChanges.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
