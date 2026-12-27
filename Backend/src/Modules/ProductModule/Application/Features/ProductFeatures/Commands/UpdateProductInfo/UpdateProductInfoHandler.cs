using Ardalis.Result;
using Mediator;
using ProductModule.Application.Common.Mappings;
using ProductModule.Application.DTOs.ProductDTOs.Requests;
using ProductModule.Application.DTOs.ProductDTOs.Responses;
using ProductModule.Application.Interfaces.Persistence.Repositories.ProductRepositories;
using ProductModule.Application.Interfaces.Persistence.UnitOfWork;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Features.ProductFeatures.Commands.UpdateProductInfo;

public class UpdateProductInfoHandler(
    ICommitChanges commitChanges,
    IProductRepository productRepository
) : IRequestHandler<UpdateProductInfoCommand, Result<ProductResponse>>
{
    public async ValueTask<Result<ProductResponse>> Handle(
        UpdateProductInfoCommand request,
        CancellationToken cancellationToken = default)
    {
        UpdateProductInfoRequest dto = request.Dto;

        // Find Product
        Product? product = await productRepository.FindProductByIdAsync(request.ProductId, cancellationToken);
        if (product == null)
            return Result.NotFound($"Product with Id: {request.ProductId} is not found");

        // Update Info
        product.UpdateDetails(dto.Name, dto.Description, request.UpdatedById);

        // Save Changes
        await commitChanges.SaveChangesAsync(cancellationToken);

        // Create Response Dto
        ProductResponse response = ProductMapper.ToProductResponse(product);

        // Return Result
        return Result.Success(response);
    }
}
