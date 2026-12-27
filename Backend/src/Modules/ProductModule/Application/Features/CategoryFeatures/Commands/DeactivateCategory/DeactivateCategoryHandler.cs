using Ardalis.Result;
using Mediator;
using ProductModule.Application.Interfaces.Persistence.Repositories.CategoryRepositories;
using ProductModule.Application.Interfaces.Persistence.UnitOfWork;
using ProductModule.Domain.Entities;
using ProductModule.Domain.Enums;

namespace ProductModule.Application.Features.CategoryFeatures.Commands.DeactivateCategory;

public class DeactivateCategoryHandler(
    ICommitChanges commitChanges,
    ICategoryRepository categoryRepository
) : IRequestHandler<DeactivateCategoryCommand, Result>
{
    public async ValueTask<Result> Handle(
        DeactivateCategoryCommand request,
        CancellationToken cancellationToken)
    {
        // Find Category
        Category? category = await categoryRepository.FindCategoryById(request.CategoryId, cancellationToken);

        if (category == null)
            return Result.NotFound($"Category with id {request.CategoryId} is not found");

        // Check if Category is Inactive
        if (category.Status == CategoryStatus.Inactive)
            return Result.Success();

        // Deactivate Category
        category.Deactivate(request.UpdatedById);

        // Save Changes
        await commitChanges.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
