using Ardalis.Result;
using Mediator;
using ProductModule.Application.DTOs.BrandDTOs.Responses;

namespace ProductModule.Application.Features.BrandFeatures.Queries.GetBrandById;

public record GetBrandByIdQuery(Guid Id) : IRequest<Result<BrandDetailsResponse>>;