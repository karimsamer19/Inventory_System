using Ardalis.Result;
using Mediator;

namespace ProductModule.Application.Features.ProductFeatures.Commands.ArchiveProduct;

public record ArchiveProductCommand(int ProductId, Guid UpdatedById) : IRequest<Result>;
