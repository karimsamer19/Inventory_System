using Ardalis.Result;
using Mediator;

namespace ProductModule.Application.Features.BrandFeatures.Commands.RemoveProductToBrand;

public record RemoveProductToBrandCommand(
    int ProductId,
    Guid BrandId,
    Guid UpdatedBy
) : IRequest<Result>;