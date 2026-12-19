namespace ProductModule.Application.DTOs.BrandDTOs.Requests;

public record CreateBrandRequest(
    string Name, string? Description, string? LogoUrl
);
