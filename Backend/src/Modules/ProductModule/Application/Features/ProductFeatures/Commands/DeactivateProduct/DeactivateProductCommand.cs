using Ardalis.Result;
using Mediator;

namespace ProductModule.Application.Features.ProductFeatures.Commands.DeactivateProduct;

public record DeactivateProductCommand(int ProductId, Guid UpdatedById) : IRequest<Result>;
