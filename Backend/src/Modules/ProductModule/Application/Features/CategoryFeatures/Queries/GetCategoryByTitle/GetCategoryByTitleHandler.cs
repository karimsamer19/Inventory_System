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
        Category? category = await categoryRepository.FindCategoryByTitle(request.Title, cancellationToken);

        if (category == null)
            return Result.NotFound($"Category with Title: {request.Title} is not found.");

        return Result.Success(CategoryMapper.ToCategoryDetailsResponse(category));
    }
}
