using ProductModule.Application.DTOs.CategoryDTOs.Requests;
using ProductModule.Application.DTOs.CategoryDTOs.Responses;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Common.Mappings;

public static class CategoryMapper
{
    public static Category ToCategory(string createdById, CreateCategoryRequest dto)
    {
        return new(dto.Title, dto.Description, createdById);
    }

    public static CategoryResponse ToCategoryResponse(Category category)
    {
        return new(category.Id, category.Title, category.Description, category.Status.ToString());
    }

    public static CategoryDetailsResponse ToCategoryDetailsResponse(Category category)
    {
        return new(
            category.Id,
            category.Title,
            category.Description,
            ProductMapper.ToProductsSummaryResponse(category.Products),
            category.CreatedAt,
            category.CreatedById,
            category.UpdatedAt,
            category.UpdatedById,
            category.Status.ToString()
        );
    }

    public static ICollection<CategoryResponse> ToCategoriesResponse(ICollection<Category> categories)
    {
        return [.. categories.Select(ToCategoryResponse)];
    }
}
