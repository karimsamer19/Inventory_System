using Ardalis.Result;
using Mediator;
using ProductModule.Application.Common.Mappings;
using ProductModule.Application.DTOs.CategoryDTOs.Responses;
using ProductModule.Application.Interfaces.Persistence.Repositories.CategoryRepositories;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Features.CategoryFeatures.Queries.GetCategoryById;

public class GetCategoryByIdHandler(ICategoryRepository categoryRepository)
    : IRequestHandler<GetCategoryByIdQuery, Result<CategoryDetailsResponse>>
{
    public async ValueTask<Result<CategoryDetailsResponse>> Handle(
        GetCategoryByIdQuery request,
        CancellationToken cancellationToken)
    {
        Category? category = await categoryRepository.FindCategoryById(request.Id, cancellationToken);

        if (category == null)
            return Result.NotFound($"Category with Id: {request.Id} is not found.");

        return Result.Success(CategoryMapper.ToCategoryDetailsResponse(category));
    }
}
