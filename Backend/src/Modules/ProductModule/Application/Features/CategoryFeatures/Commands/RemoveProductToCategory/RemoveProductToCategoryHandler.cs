using System;
using Ardalis.Result;
using Mediator;
using ProductModule.Application.Interfaces.Persistence.Repositories.CategoryRepositories;
using ProductModule.Application.Interfaces.Persistence.Repositories.ProductRepositories;
using ProductModule.Application.Interfaces.Persistence.UnitOfWork;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Features.CategoryFeatures.Commands.RemoveProductToCategory;

public class RemoveProductToCategoryHandler(
    ICategoryRepository categoryRepository,
    IProductRepository productRepository,
    ICommitChanges commitChanges
) : IRequestHandler<RemoveProductToCategoryCommand, Result>
{
    public async ValueTask<Result> Handle(RemoveProductToCategoryCommand request, CancellationToken cancellationToken)
    {
        // Find Product
        Product? product = await productRepository.FindProductByIdAsync(request.ProductId, cancellationToken);
        if (product == null)
            return Result.NotFound($"The Product with id: {request.ProductId} is not found");

        // Find Category
        Category? category = await categoryRepository.FindCategoryById(request.CategoryId, cancellationToken);
        if (category == null)
            return Result.NotFound($"The Category with id: {request.CategoryId} is not found");

        // Remove Product to category
        category.RemoveProduct(product, request.UpdatedBy);

        // Save Changes
        await commitChanges.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
