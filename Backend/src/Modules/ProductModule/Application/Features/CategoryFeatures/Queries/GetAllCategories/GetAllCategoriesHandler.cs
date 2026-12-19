using Ardalis.Result;
using Mediator;
using ProductModule.Application.Common.Mappings;
using ProductModule.Application.DTOs.CategoryDTOs.Responses;
using ProductModule.Application.Interfaces.Persistence.Repositories.CategoryRepositories;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Features.CategoryFeatures.Queries.GetAllCategories;

public class GetAllCategoriesHandler(ICategoryRepository categoryRepository)
    : IRequestHandler<GetAllCategoriesQuery, Result<ICollection<CategoryResponse>>>
{
    public async ValueTask<Result<ICollection<CategoryResponse>>> Handle(
        GetAllCategoriesQuery request,
        CancellationToken cancellationToken)
    {
        // Fetch All Categories
        ICollection<Category> categories = await categoryRepository.CategoriesAsync(cancellationToken);

        // Map To Response Dtos
        ICollection<CategoryResponse> dtos = CategoryMapper.ToCategoriesResponse(categories);

        // Return Result
        return Result.Success(dtos);
    }
}
