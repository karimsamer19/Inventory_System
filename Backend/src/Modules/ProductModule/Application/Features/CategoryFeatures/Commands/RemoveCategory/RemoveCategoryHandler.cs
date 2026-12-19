using Ardalis.Result;
using Mediator;
using ProductModule.Application.Interfaces.Persistence.Repositories.CategoryRepositories;
using ProductModule.Application.Persistence.UnitOfWork;
using ProductModule.Domain.Entities;
using ProductModule.Domain.Enums;

namespace ProductModule.Application.Features.CategoryFeatures.Commands.RemoveCategory;

public class RemoveCategoryHandler(
    ICategoryRepository categoryRepository,
    ICategoryCommandRepository categoryCommandRepository,
    ICommitChanges commitChanges
) : IRequestHandler<RemoveCategoryCommand, Result>
{
    public async ValueTask<Result> Handle(
        RemoveCategoryCommand request,
        CancellationToken cancellationToken)
    {
        Category? category = await categoryRepository.FindCategoryById(request.CategoryId, cancellationToken);

        if (category == null)
            return Result.NotFound($"Category with id {request.CategoryId} is not found");

        if (category.Status == CategoryStatus.Active)
            return Result.Conflict("Category is Active", "You cannot remove active category");

        categoryCommandRepository.Remove(category);

        await commitChanges.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
