using Ardalis.Result;
using Mediator;
using ProductModule.Application.DTOs.ProductDTOs.Requests;
using ProductModule.Application.DTOs.ProductDTOs.Responses;

namespace ProductModule.Application.Features.ProductFeatures.Commands.UpdateProductInfo;

public record UpdateProductInfoCommand(
    int ProductId,
    string UpdatedById,
    UpdateProductInfoRequest Dto
) : IRequest<Result<ProductResponse>>;
