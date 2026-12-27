using Ardalis.Result;
using Mediator;
using ProductModule.Application.Common.Mappings;
using ProductModule.Application.DTOs.ProductDTOs.Requests;
using ProductModule.Application.DTOs.ProductDTOs.Responses;
using ProductModule.Application.Interfaces.Persistence.Repositories.BrandRepositories;
using ProductModule.Application.Interfaces.Persistence.Repositories.CategoryRepositories;
using ProductModule.Application.Interfaces.Persistence.Repositories.ProductRepositories;
using ProductModule.Application.Interfaces.Persistence.Repositories.UnitOfMeasurementRepositories;
using ProductModule.Application.Interfaces.Persistence.UnitOfWork;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Features.ProductFeatures.Commands.CreateProduct;

public class CreateProductHandler(
    ICommitChanges commitChanges,
    IProductCommandRepository productCommandRepository,
    IProductRepository productRepository,
    ICategoryRepository categoryRepository,
    IBrandRepository brandRepository,
    IUnitOfMeasurementRepository unitOfMeasurementRepository
) : IRequestHandler<CreateProductCommand, Result<ProductResponse>>
{
    public async ValueTask<Result<ProductResponse>> Handle(
        CreateProductCommand request,
        CancellationToken cancellationToken)
    {
        CreateProductRequest dto = request.Dto;

        // Validate Category
        Category? category = await categoryRepository.FindCategoryById(dto.CategoryId, cancellationToken);
        if (category == null)
            return Result.NotFound($"Category with Id: {dto.CategoryId} is not found");

        // Validate Brand (Optional)
        Brand? brand = null;
        if (dto.BrandId.HasValue)
        {
            brand = await brandRepository.FindById(dto.BrandId.Value, cancellationToken);
            if (brand == null)
                return Result.NotFound($"Brand with Id: {dto.BrandId.Value} is not found");
        }

        // Validate Unit of Measurement
        UnitOfMeasurement? unit = await unitOfMeasurementRepository.FindByIdAsync(dto.UnitOfMeasurementId, cancellationToken);
        if (unit == null)
            return Result.NotFound($"Unit of measurement with Id: {dto.UnitOfMeasurementId} is not found");

        // Check SKU Uniqueness
        Product? existingBySku = await productRepository.FindProductBySku(dto.SKU, cancellationToken);
        if (existingBySku != null)
            return Result.Conflict($"Product with SKU '{dto.SKU}' already exists.");

        // Create Product
        Product product = ProductMapper.ToProduct(request.CreatedById, dto);

        // Add To Database
        await productCommandRepository.AddAsync(product, cancellationToken);

        // Save Changes
        await commitChanges.SaveChangesAsync(cancellationToken);

        // Create Response Dto
        ProductResponse response = new(
            product.Id,
            product.Name,
            product.SKU,
            product.Barcode,
            category.Title,
            brand?.Name,
            unit.Name,
            product.Status.ToString());

        // Return Result
        return Result.Success(response);
    }
}
