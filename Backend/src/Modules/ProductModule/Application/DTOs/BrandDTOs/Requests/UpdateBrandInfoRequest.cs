namespace ProductModule.Application.DTOs.BrandDTOs.Requests;

public record UpdateBrandInfoRequest(string Name, string? Description, string? LogoUrl);
