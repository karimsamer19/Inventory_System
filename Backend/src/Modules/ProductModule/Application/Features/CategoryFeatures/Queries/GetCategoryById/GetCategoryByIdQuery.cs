using Ardalis.Result;
using Mediator;
using ProductModule.Application.DTOs.CategoryDTOs.Responses;

namespace ProductModule.Application.Features.CategoryFeatures.Queries.GetCategoryById;

public record GetCategoryByIdQuery(int Id) : IRequest<Result<CategoryDetailsResponse>>;
