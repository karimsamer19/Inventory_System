using System;
using Ardalis.Result;
using Mediator;

namespace ProductModule.Application.Features.CategoryFeatures.Commands.RemoveProductToCategory;

public record RemoveProductToCategoryCommand(
    int ProductId,
    int CategoryId,
    string UpdatedBy
) : IRequest<Result>;

