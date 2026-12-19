using Ardalis.Result;
using Mediator;
using ProductModule.Application.DTOs.BrandDTOs.Responses;

namespace ProductModule.Application.Features.BrandFeatures.Queries.GetBrandByName;

public record GetBrandByNameQuery(string Name) : IRequest<Result<BrandDetailsResponse>>;