using Ardalis.Result;
using Mediator;
using ProductModule.Application.Interfaces.Persistence.Repositories.CategoryRepositories;
using ProductModule.Application.Persistence.UnitOfWork;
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
        Category? category = await categoryRepository.FindCategoryById(request.CategoryId, cancellationToken);

        if (category == null)
            return Result.NotFound($"Category with id {request.CategoryId} is not found");

        if (category.Status == CategoryStatus.Inactive)
            return Result.Success();

        category.Deactivate(request.UpdatedById);

        await commitChanges.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
