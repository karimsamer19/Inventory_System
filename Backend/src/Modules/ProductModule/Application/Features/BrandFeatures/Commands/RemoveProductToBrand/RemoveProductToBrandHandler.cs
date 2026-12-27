using System;
using Ardalis.Result;
using Mediator;
using ProductModule.Application.Interfaces.Persistence.Repositories.BrandRepositories;
using ProductModule.Application.Interfaces.Persistence.Repositories.ProductRepositories;
using ProductModule.Application.Interfaces.Persistence.UnitOfWork;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Features.BrandFeatures.Commands.RemoveProductToBrand;

public class RemoveProductToBrandHandlerr(
    IBrandRepository brandRepository,
    IProductRepository productRepository,
    ICommitChanges commitChanges
) : IRequestHandler<RemoveProductToBrandCommand, Result>
{
    public async ValueTask<Result> Handle(RemoveProductToBrandCommand request, CancellationToken cancellationToken)
    {
        // Find Product
        Product? product = await productRepository.FindProductByIdAsync(request.ProductId, cancellationToken);
        if (product == null)
            return Result.NotFound($"The Product with id: {request.ProductId} is not found");

        // Find Brand
        Brand? brand = await brandRepository.FindById(request.BrandId, cancellationToken);
        if (brand == null)
            return Result.NotFound($"The Brand with id: {request.BrandId} is not found");

        // Remove Product to Brand
        brand.RemoveProduct(product, request.UpdatedBy);

        // Save Changes
        await commitChanges.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
