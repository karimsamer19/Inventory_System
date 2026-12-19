using Ardalis.Result;
using Mediator;
using ProductModule.Application.Common.Mappings;
using ProductModule.Application.DTOs.ProductDTOs.Responses;
using ProductModule.Application.Interfaces.Persistence.Repositories.ProductRepositories;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Features.ProductFeatures.Queries.GetProductBySku;

public class GetProductBySkuHandler(IProductRepository productRepository)
    : IRequestHandler<GetProductBySkuQuery, Result<ProductDetailsResponse>>
{
    public async ValueTask<Result<ProductDetailsResponse>> Handle(
        GetProductBySkuQuery request,
        CancellationToken cancellationToken)
    {
        // Find Product
        Product? product = await productRepository.FindProductBySku(request.SKU, cancellationToken);

        if (product == null)
            return Result.NotFound($"Product with SKU: {request.SKU} is not found.");

        // Map To Details Dto
        ProductDetailsResponse dto = ProductMapper.ToProductDetailsResponse(product);

        // Return Result
        return Result.Success(dto);
    }
}
