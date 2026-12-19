using Ardalis.Result;
using Mediator;
using ProductModule.Application.Common.Mappings;
using ProductModule.Application.DTOs.ProductDTOs.Responses;
using ProductModule.Application.Interfaces.Persistence.Repositories.ProductRepositories;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Features.ProductFeatures.Queries.GetAllProducts;

public class GetAllProductsHandler(IProductRepository productRepository)
    : IRequestHandler<GetAllProductsQuery, Result<ICollection<ProductResponse>>>
{
    public async ValueTask<Result<ICollection<ProductResponse>>> Handle(
        GetAllProductsQuery request,
        CancellationToken cancellationToken)
    {
        // Fetch All Products
        ICollection<Product> products = await productRepository.ProductsAsync(cancellationToken);

        // Map To Response Dtos
        ICollection<ProductResponse> dtos = ProductMapper.ToProductsResponse(products);

        // Return Result
        return Result.Success(dtos);
    }
}
