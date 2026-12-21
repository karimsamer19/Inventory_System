using Ardalis.Result;
using Mediator;
using ProductModule.Application.DTOs.ProductDTOs.Requests;
using ProductModule.Application.DTOs.ProductDTOs.Responses;

namespace ProductModule.Application.Features.ProductFeatures.Commands.CreateProduct;

public record CreateProductCommand(string CreatedById, CreateProductRequest Dto) : IRequest<Result<ProductResponse>>;
