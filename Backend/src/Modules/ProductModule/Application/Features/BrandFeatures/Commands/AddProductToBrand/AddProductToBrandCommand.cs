using System;
using Ardalis.Result;
using Mediator;

namespace ProductModule.Application.Features.BrandFeatures.Commands.AddProductToBrand;

public record AddProductToBrandCommand(
    int ProductId,
    Guid BrandId,
    string UpdatedBy
) : IRequest<Result>;
