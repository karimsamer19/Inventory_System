using Ardalis.Result;
using Mediator;
using ProductModule.Application.Common.Mappings;
using ProductModule.Application.DTOs.CategoryDTOs.Requests;
using ProductModule.Application.DTOs.CategoryDTOs.Responses;
using ProductModule.Application.Interfaces.Persistence.Repositories.CategoryRepositories;
using ProductModule.Application.Interfaces.Persistence.UnitOfWork;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Features.CategoryFeatures.Commands.UpdateCategoryInfo;

public class UpdateCategoryInfoHandler(
    ICommitChanges commitChanges,
    ICategoryRepository categoryRepository
) : IRequestHandler<UpdateCategoryInfoCommand, Result<CategoryResponse>>
{
    public async ValueTask<Result<CategoryResponse>> Handle(
        UpdateCategoryInfoCommand request,
        CancellationToken cancellationToken = default)
    {
        UpdateCategoryInfoRequest dto = request.Dto;

        // Find Category
        Category? category = await categoryRepository.FindCategoryById(request.CategoryId, cancellationToken);

        if (category == null)
            return Result.NotFound($"Category with Id: {request.CategoryId} is not found");

        // Update Info
        category.UpdateDetails(dto.Title, dto.Description, request.UpdatedById);

        // Save Changes
        await commitChanges.SaveChangesAsync(cancellationToken);

        // Generate Response Dto
        CategoryResponse responseDto = CategoryMapper.ToCategoryResponse(category);

        // Return Result
        return Result.Success(responseDto);
    }
}
