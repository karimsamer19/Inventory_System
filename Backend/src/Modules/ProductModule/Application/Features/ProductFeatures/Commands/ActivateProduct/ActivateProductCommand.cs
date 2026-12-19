using Ardalis.Result;
using Mediator;

namespace ProductModule.Application.Features.ProductFeatures.Commands.ActivateProduct;

public record ActivateProductCommand(int ProductId, Guid UpdatedById) : IRequest<Result>;
