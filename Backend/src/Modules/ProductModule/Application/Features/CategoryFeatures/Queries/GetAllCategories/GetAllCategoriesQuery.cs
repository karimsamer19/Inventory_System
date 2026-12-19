using Ardalis.Result;
using Mediator;
using ProductModule.Application.DTOs.CategoryDTOs.Responses;

namespace ProductModule.Application.Features.CategoryFeatures.Queries.GetAllCategories;

public record GetAllCategoriesQuery() : IRequest<Result<ICollection<CategoryResponse>>>;
