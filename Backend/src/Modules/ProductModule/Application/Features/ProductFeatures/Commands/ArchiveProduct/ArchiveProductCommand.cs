using Ardalis.Result;
using Mediator;

namespace ProductModule.Application.Features.ProductFeatures.Commands.ArchiveProduct;

public record ArchiveProductCommand(int ProductId, string UpdatedById) : IRequest<Result>;
