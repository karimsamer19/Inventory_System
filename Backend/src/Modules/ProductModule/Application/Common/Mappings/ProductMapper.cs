using ProductModule.Application.DTOs.ProductDTOs.Responses;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Common.Mappings;

public static class ProductMapper
{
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
