using Ardalis.Result;
using Mediator;
using ProductModule.Application.DTOs.CategoryDTOs.Requests;
using ProductModule.Application.DTOs.CategoryDTOs.Responses;

namespace ProductModule.Application.Features.CategoryFeatures.Commands.UpdateCategoryInfo;

public record UpdateCategoryInfoCommand(
    int CategoryId,
    string UpdatedById,
    UpdateCategoryInfoRequest Dto
) : IRequest<Result<CategoryResponse>>;
