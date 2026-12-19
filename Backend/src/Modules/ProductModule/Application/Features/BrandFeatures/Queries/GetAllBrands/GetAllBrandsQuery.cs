using Ardalis.Result;
using Mediator;
using ProductModule.Application.DTOs.BrandDTOs.Responses;

namespace ProductModule.Application.Features.BrandFeatures.Queries.GetAllBrands;

public record GetAllBrandsQuery() : IRequest<Result<ICollection<BrandResponse>>>;
