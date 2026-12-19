using Ardalis.Result;
using Mediator;
using ProductModule.Application.Common.Mappings;
using ProductModule.Application.DTOs.CategoryDTOs.Responses;
using ProductModule.Application.Interfaces.Persistence.Repositories.CategoryRepositories;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Features.CategoryFeatures.Queries.GetCategoryByTitle;

public class GetCategoryByTitleHandler(ICategoryRepository categoryRepository)
    : IRequestHandler<GetCategoryByTitleQuery, Result<CategoryDetailsResponse>>
{
    public async ValueTask<Result<CategoryDetailsResponse>> Handle(
        GetCategoryByTitleQuery request,
        CancellationToken cancellationToken)
    {
        // Find Category
        Category? category = await categoryRepository.FindCategoryByTitle(request.Title, cancellationToken);

        if (category == null)
            return Result.NotFound($"Category with Title: {request.Title} is not found.");

        // Map To Details Dto
        CategoryDetailsResponse dto = CategoryMapper.ToCategoryDetailsResponse(category);

        // Return Result
        return Result.Success(dto);
    }
}
