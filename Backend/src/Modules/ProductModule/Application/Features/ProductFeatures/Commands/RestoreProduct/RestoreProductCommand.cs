using Ardalis.Result;
using Mediator;

namespace ProductModule.Application.Features.ProductFeatures.Commands.RestoreProduct;

public record RestoreProductCommand(int ProductId, Guid UpdatedById) : IRequest<Result>;
