using Ardalis.Result;
using Mediator;
using ProductModule.Application.DTOs.ProductDTOs.Responses;

namespace ProductModule.Application.Features.ProductFeatures.Commands.ChangeProductSku;

public record ChangeProductSkuCommand(int ProductId, string SKU, string UpdatedById) : IRequest<Result<ProductResponse>>;
