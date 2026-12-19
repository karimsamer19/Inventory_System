using Ardalis.Result;
using Mediator;
using ProductModule.Application.DTOs.ProductDTOs.Responses;

namespace ProductModule.Application.Features.ProductFeatures.Queries.GetProductById;

public record GetProductByIdQuery(int Id) : IRequest<Result<ProductDetailsResponse>>;
