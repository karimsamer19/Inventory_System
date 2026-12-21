using Ardalis.Result;
using Mediator;
using ProductModule.Application.DTOs.BrandDTOs.Requests;
using ProductModule.Application.DTOs.BrandDTOs.Responses;

namespace ProductModule.Application.Features.BrandFeatures.Commands.CreateBrand;

public record CreateBrandCommand(string CreatedBy, CreateBrandRequest Dto) : IRequest<Result<BrandResponse>>;
