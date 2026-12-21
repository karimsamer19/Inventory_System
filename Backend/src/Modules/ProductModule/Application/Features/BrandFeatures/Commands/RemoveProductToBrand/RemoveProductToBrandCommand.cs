using Ardalis.Result;
using Mediator;

namespace ProductModule.Application.Features.BrandFeatures.Commands.RemoveProductToBrand;

public record RemoveProductToBrandCommand(
    int ProductId,
    Guid BrandId,
    string UpdatedBy
) : IRequest<Result>;