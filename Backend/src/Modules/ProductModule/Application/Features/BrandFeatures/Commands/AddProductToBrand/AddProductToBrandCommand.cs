using System;
using Ardalis.Result;
using Mediator;

namespace ProductModule.Application.Features.BrandFeatures.Commands.AddProductToBrand;

public record AddProductToBrandCommand(
    int ProductId,
    Guid BrandId,
    Guid UpdatedBy
) : IRequest<Result>;
