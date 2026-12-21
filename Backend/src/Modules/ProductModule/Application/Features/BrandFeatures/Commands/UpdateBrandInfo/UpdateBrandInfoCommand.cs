using Ardalis.Result;
using Mediator;
using ProductModule.Application.DTOs.BrandDTOs.Requests;
using ProductModule.Application.DTOs.BrandDTOs.Responses;

namespace ProductModule.Application.Features.BrandFeatures.Commands.UpdateBrandInfo;

public record UpdateBrandInfoCommand(
    string UpdatedBy,
    Guid BrandId,
    UpdateBrandInfoRequest Dto) : IRequest<Result<BrandResponse>>;