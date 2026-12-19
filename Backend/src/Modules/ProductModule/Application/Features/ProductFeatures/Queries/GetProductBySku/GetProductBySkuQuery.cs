using Ardalis.Result;
using Mediator;
using ProductModule.Application.DTOs.ProductDTOs.Responses;

namespace ProductModule.Application.Features.ProductFeatures.Queries.GetProductBySku;

public record GetProductBySkuQuery(string SKU) : IRequest<Result<ProductDetailsResponse>>;
