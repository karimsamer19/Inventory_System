using Ardalis.Result;
using Mediator;

namespace ProductModule.Application.Features.ProductFeatures.Commands.RestoreProduct;

public record RestoreProductCommand(int ProductId, string UpdatedById) : IRequest<Result>;
