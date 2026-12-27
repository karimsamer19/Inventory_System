using Ardalis.Result;
using Mediator;
using ProductModule.Application.Interfaces.Persistence.Repositories.CategoryRepositories;
using ProductModule.Application.Interfaces.Persistence.Repositories.ProductRepositories;
using ProductModule.Application.Interfaces.Persistence.UnitOfWork;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Features.ProductFeatures.Commands.ChangeProductCategory;

public class ChangeProductCategoryHandler(
    ICommitChanges commitChanges,
    IProductRepository productRepository,
    ICategoryRepository categoryRepository
) : IRequestHandler<ChangeProductCategoryCommand, Result>
{
    public async ValueTask<Result> Handle(
        ChangeProductCategoryCommand request,
        CancellationToken cancellationToken)
    {
        // Find Product
        Product? product = await productRepository.FindProductByIdAsync(request.ProductId, cancellationToken);
        if (product == null)
            return Result.NotFound($"Product with Id: {request.ProductId} is not found");

        // Validate Target Category
        Category? category = await categoryRepository.FindCategoryById(request.CategoryId, cancellationToken);
        if (category == null)
            return Result.NotFound($"Category with Id: {request.CategoryId} is not found");

        // Change Category
        product.ChangeCategory(request.CategoryId, request.UpdatedById);

        // Save Changes
        await commitChanges.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
