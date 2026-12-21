using System;
using ProductModule.Application.DTOs.BrandDTOs.Requests;
using ProductModule.Application.DTOs.BrandDTOs.Responses;
using ProductModule.Domain.Entities;

namespace ProductModule.Application.Common.Mappings;

public static class BrandMapper
{
    public static Brand ToBrand(string createdBy, CreateBrandRequest dto)
    {
        return new(dto.Name, dto.Description, dto.LogoUrl, createdBy);
    }
    public static BrandResponse ToBrandResponse(Brand brand)
    {
        return new(brand.Id, brand.Name, brand.Description, brand.Status.ToString());
    }
    public static BrandDetailsResponse ToBrandDetailsResponse(Brand brand)
    {
        return new(
            brand.Id,
            brand.Name,
            brand.Description,
            brand.LogoUrl,
            ProductMapper.ToProductsSummaryResponse(brand.Products),
            brand.CreatedAt,
            brand.CreatedBy,
            brand.CreatedAt,
            brand.CreatedBy,
            brand.Status.ToString()
        );
    }

    public static ICollection<BrandResponse> ToBrandsResponse(ICollection<Brand> brands)
    {
        ICollection<BrandResponse> result = [];
        foreach (Brand brand in brands)
        {
            BrandResponse dto = ToBrandResponse(brand);
            result.Add(dto);
        }

        return [.. result];
    }
}
