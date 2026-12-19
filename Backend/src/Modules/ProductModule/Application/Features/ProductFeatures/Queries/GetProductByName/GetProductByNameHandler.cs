using Ardalis.Result;
using Mediator;
using ProductModule.Application.Common.Mappings;
using ProductModule.Application.DTOs.ProductDTOs.Responses;
using ProductModule.Application.Interfaces.Persistence.Repositories.ProductRepositories;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Features.ProductFeatures.Queries.GetProductByName;

public class GetProductByNameHandler(IProductRepository productRepository)
    : IRequestHandler<GetProductByNameQuery, Result<ProductDetailsResponse>>
{
    public async ValueTask<Result<ProductDetailsResponse>> Handle(
        GetProductByNameQuery request,
        CancellationToken cancellationToken)
    {
        // Find Product
        Product? product = await productRepository.FindProductByNameAsync(request.Name, cancellationToken);

        if (product == null)
            return Result.NotFound($"Product with Name: {request.Name} is not found.");

        // Map To Details Dto
        ProductDetailsResponse dto = ProductMapper.ToProductDetailsResponse(product);

        // Return Result
        return Result.Success(dto);
    }
}
