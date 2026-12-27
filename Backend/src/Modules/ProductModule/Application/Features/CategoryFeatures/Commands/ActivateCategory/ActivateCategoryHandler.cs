using Ardalis.Result;
using Mediator;
using ProductModule.Application.Interfaces.Persistence.Repositories.CategoryRepositories;
using ProductModule.Application.Interfaces.Persistence.UnitOfWork;
using ProductModule.Domain.Entities;
using ProductModule.Domain.Enums;

namespace ProductModule.Application.Features.CategoryFeatures.Commands.ActivateCategory;

public class ActivateCategoryHandler(
    ICommitChanges commitChanges,
    ICategoryRepository categoryRepository
) : IRequestHandler<ActivateCategoryCommand, Result>
{
    public async ValueTask<Result> Handle(
        ActivateCategoryCommand request,
        CancellationToken cancellationToken)
    {
        // Find Category
        Category? category = await categoryRepository.FindCategoryById(request.CategoryId, cancellationToken);

        if (category == null)
            return Result.NotFound($"Category with id {request.CategoryId} is not found");

        // Check if Category is Active
        if (category.Status == CategoryStatus.Active)
            return Result.Success();

        // Activate Category
        category.Activate(request.UpdatedById);

        // Save Changes
        await commitChanges.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
