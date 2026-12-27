using Ardalis.Result;
using Mediator;
using ProductModule.Application.Common.Mappings;
using ProductModule.Application.DTOs.ProductDTOs.Responses;
using ProductModule.Application.Interfaces.Persistence.Repositories.ProductRepositories;
using ProductModule.Application.Interfaces.Persistence.UnitOfWork;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Features.ProductFeatures.Commands.ChangeProductSku;

public class ChangeProductSkuHandler(
    ICommitChanges commitChanges,
    IProductRepository productRepository
) : IRequestHandler<ChangeProductSkuCommand, Result<ProductResponse>>
{
    public async ValueTask<Result<ProductResponse>> Handle(
        ChangeProductSkuCommand request,
        CancellationToken cancellationToken)
    {
        // Find Product
        Product? product = await productRepository.FindProductByIdAsync(request.ProductId, cancellationToken);
        if (product == null)
            return Result.NotFound($"Product with Id: {request.ProductId} is not found");

        // Check SKU Uniqueness
        Product? existingBySku = await productRepository.FindProductBySku(request.SKU, cancellationToken);
        if (existingBySku != null && existingBySku.Id != product.Id)
            return Result.Conflict($"Product with SKU '{request.SKU}' already exists.");

        // Change SKU
        product.ChangeSku(request.SKU, request.UpdatedById);

        // Save Changes
        await commitChanges.SaveChangesAsync(cancellationToken);

        // Create Response Dto
        ProductResponse response = ProductMapper.ToProductResponse(product);

        // Return Result
        return Result.Success(response);
    }
}
