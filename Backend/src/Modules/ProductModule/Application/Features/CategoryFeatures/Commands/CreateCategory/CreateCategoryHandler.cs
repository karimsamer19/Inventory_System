using Ardalis.Result;
using Mediator;
using ProductModule.Application.Common.Mappings;
using ProductModule.Application.DTOs.CategoryDTOs.Responses;
using ProductModule.Application.Interfaces.Persistence.Repositories.CategoryRepositories;
using ProductModule.Application.Interfaces.Persistence.UnitOfWork;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Features.CategoryFeatures.Commands.CreateCategory;

public class CreateCategoryHandler(
    ICommitChanges commitChanges,
    ICategoryCommandRepository categoryCommandRepository
) : IRequestHandler<CreateCategoryCommand, Result<CategoryResponse>>
{
    public async ValueTask<Result<CategoryResponse>> Handle(
        CreateCategoryCommand request,
        CancellationToken cancellationToken)
    {
        // Create Category
        Category category = CategoryMapper.ToCategory(request.CreatedById, request.Dto);

        // Add To Database
        await categoryCommandRepository.AddAsync(category, cancellationToken);

        // Save Changes
        await commitChanges.SaveChangesAsync(cancellationToken);

        // Create Response Dto
        CategoryResponse response = CategoryMapper.ToCategoryResponse(category);

        // Return Result
        return Result.Success(response);
    }
}
