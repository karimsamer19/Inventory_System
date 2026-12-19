using Ardalis.Result;
using Mediator;
using ProductModule.Application.DTOs.CategoryDTOs.Responses;

namespace ProductModule.Application.Features.CategoryFeatures.Queries.GetCategoryByTitle;

public record GetCategoryByTitleQuery(string Title) : IRequest<Result<CategoryDetailsResponse>>;
