using Ardalis.Result;
using Mediator;
using ProductModule.Application.Interfaces.Persistence.Repositories.BrandRepositories;
using ProductModule.Application.Interfaces.Persistence.Repositories.ProductRepositories;
using ProductModule.Application.Interfaces.Persistence.UnitOfWork;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Features.ProductFeatures.Commands.ChangeProductBrand;

public class ChangeProductBrandHandler(
    ICommitChanges commitChanges,
    IProductRepository productRepository,
    IBrandRepository brandRepository
) : IRequestHandler<ChangeProductBrandCommand, Result>
{
    public async ValueTask<Result> Handle(
        ChangeProductBrandCommand request,
        CancellationToken cancellationToken)
    {
        // Find Product
        Product? product = await productRepository.FindProductByIdAsync(request.ProductId, cancellationToken);
        if (product == null)
            return Result.NotFound($"Product with Id: {request.ProductId} is not found");

        // Validate Target Brand (Optional)
        if (request.BrandId.HasValue)
        {
            Brand? brand = await brandRepository.FindById(request.BrandId.Value, cancellationToken);
            if (brand == null)
                return Result.NotFound($"Brand with Id: {request.BrandId.Value} is not found");
        }

        // Change Brand
        product.ChangeBrand(request.BrandId, request.UpdatedById);

        // Save Changes
        await commitChanges.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
