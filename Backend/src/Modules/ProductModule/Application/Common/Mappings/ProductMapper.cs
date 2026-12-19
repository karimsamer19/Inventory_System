using ProductModule.Application.DTOs.ProductDTOs.Requests;
using ProductModule.Application.DTOs.ProductDTOs.Responses;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Common.Mappings;

public static class ProductMapper
{
    public static Product ToProduct(Guid createdById, CreateProductRequest dto)
    {
        return new(
            dto.Name,
            dto.Description,
            dto.SKU,
            dto.Barcode,
            dto.BrandId,
            dto.CategoryId,
            createdById,
            dto.UnitOfMeasurementId
        );
    }

    public static ProductResponse ToProductResponse(Product product)
    {
        return new(
            product.Id,
            product.Name,
            product.SKU,
            product.Barcode,
            product.Category?.Title ?? string.Empty,
            product.Brand?.Name,
            product.UnitOfMeasurement?.Name ?? string.Empty,
            product.Status.ToString()
        );
    }

    public static ProductDetailsResponse ToProductDetailsResponse(Product product)
    {
        return new(
            product.Id,
            product.Name,
            product.Description,
            product.SKU,
            product.Barcode,
            product.CategoryId,
            product.Category?.Title ?? string.Empty,
            product.BrandId,
            product.Brand?.Name,
            product.UnitOfMeasurementId,
            product.UnitOfMeasurement?.Name ?? string.Empty,
            product.Status.ToString(),
            product.CreatedAt,
            product.UpdatedAt,
            product.CreatedById,
            product.CreatedById.ToString(),
            product.UpdatedById,
            product.UpdatedById?.ToString()
        );
    }

    public static ICollection<ProductResponse> ToProductsResponse(ICollection<Product> products)
    {
        return [.. products.Select(ToProductResponse)];
    }

    public static ProductSummaryResponse ToProductSummaryResponse(Product product)
    {
        return new(
            product.Id,
            product.Name,
            product.SKU,
            product.Status.ToString()
        );
    }

    public static ICollection<ProductSummaryResponse> ToProductsSummaryResponse(ICollection<Product> products)
    {
        ICollection<ProductSummaryResponse> result = [];
        foreach (Product product in products)
        {
            ProductSummaryResponse dto = ToProductSummaryResponse(product);
            result.Add(dto);
        }

        return [.. result];
    }
}
