using Ardalis.Result;
using Mediator;

namespace ProductModule.Application.Features.ProductFeatures.Commands.RemoveProduct;

public record RemoveProductCommand(int ProductId) : IRequest<Result>;
