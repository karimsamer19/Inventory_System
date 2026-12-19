using Ardalis.Result;
using Mediator;
using ProductModule.Application.DTOs.ProductDTOs.Responses;

namespace ProductModule.Application.Features.ProductFeatures.Queries.GetProductByName;

public record GetProductByNameQuery(string Name) : IRequest<Result<ProductDetailsResponse>>;
