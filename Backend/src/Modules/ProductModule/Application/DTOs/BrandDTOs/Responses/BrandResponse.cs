namespace ProductModule.Application.DTOs.BrandDTOs.Responses;

public record BrandResponse(Guid Id, string Name, string? Description, string Status);