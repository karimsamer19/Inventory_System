using Ardalis.Result;
using Mediator;
using ProductModule.Application.Common.Mappings;
using ProductModule.Application.DTOs.CategoryDTOs.Responses;
using ProductModule.Application.Interfaces.Persistence.Repositories.CategoryRepositories;
using ProductModule.Application.Persistence.UnitOfWork;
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
        Category category = CategoryMapper.ToCategory(request.CreatedById, request.Dto);

        await categoryCommandRepository.AddAsync(category, cancellationToken);
        await commitChanges.SaveChangesAsync(cancellationToken);

        return Result.Success(CategoryMapper.ToCategoryResponse(category));
    }
}
