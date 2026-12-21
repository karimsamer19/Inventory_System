using Ardalis.Result;
using Mediator;
using ProductModule.Application.DTOs.ProductDTOs.Responses;

namespace ProductModule.Application.Features.ProductFeatures.Commands.ChangeProductBarcode;

public record ChangeProductBarcodeCommand(
    int ProductId,
    string? Barcode,
    string UpdatedById
) : IRequest<Result<ProductResponse>>;
