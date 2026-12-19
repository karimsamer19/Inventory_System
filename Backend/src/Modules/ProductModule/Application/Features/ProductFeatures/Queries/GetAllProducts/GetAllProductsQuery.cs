using Ardalis.Result;
using Mediator;
using ProductModule.Application.DTOs.ProductDTOs.Responses;

namespace ProductModule.Application.Features.ProductFeatures.Queries.GetAllProducts;

public record GetAllProductsQuery() : IRequest<Result<ICollection<ProductResponse>>>;
